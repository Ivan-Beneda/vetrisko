"""Make seamless score loops from a local stereo PCM mix. The game already includes the Ogg files."""
import argparse
from pathlib import Path
import subprocess
import wave
import numpy as np

def prepare(source,dest,tool):
    for piece,overlap in [('the-stag',1.50),('the-ridge',3.20),('the-grove',3.20),('free-wind',0)]:
        with wave.open(str(source/(piece+'.wav')),'rb') as src:
            rate=src.getframerate()
            assert src.getnchannels()==2 and src.getsampwidth()==2
            data=np.frombuffer(src.readframes(src.getnframes()),dtype='<i2').reshape(-1,2).astype(np.float32)/32768
        if overlap:
            n=int(rate*overlap)
            u=np.linspace(0,np.pi/2,n,dtype=np.float32)[:,None]
            cross=data[-n:]*np.cos(u)+data[:n]*np.sin(u)
            data=np.vstack((data[n:-n],cross))
            # Put the codec boundary on a quiet zero crossing in both channels.
            span=data[rate//8:rate*3]
            slope=np.abs(np.diff(span,axis=0)).sum(axis=1)
            energy=np.abs(span[:-1]).sum(axis=1)+np.abs(span[1:]).sum(axis=1)
            cut=rate//8+int(np.argmin(energy+slope))+1
            data=np.roll(data,-cut,axis=0)
        else:
            data=data[:rate*31].copy()
            data[-rate*3:]*=np.linspace(1,0,rate*3,dtype=np.float32)[:,None]
        # Leave headroom for the crossfading game mixer and short effects.
        rms=float(np.sqrt((data**2).mean()))
        gain=min(.739/max(.0001,float(np.max(abs(data)))),.112/max(.0001,rms))
        data*=gain
        assert np.all(np.isfinite(data)) and .006<rms<.8
        stereo=(data*32767).astype('<i2').tobytes()
        file=dest/(piece+'.ogg')
        subprocess.run([tool,'-n','-v','error','-f','s16le','-ar',str(rate),'-ac','2','-i','pipe:0',
                        '-map_metadata','-1','-ar','44100','-c:a','libvorbis','-q:a','5',str(file)],input=stereo,check=True)
        decoded=subprocess.run([tool,'-v','error','-i',str(file),'-ac','2','-ar','44100','-f','s16le','pipe:1'],
                               check=True,stdout=subprocess.PIPE).stdout
        frames=np.frombuffer(decoded,dtype='<i2').reshape(-1,2).astype(np.float32)/32768
        assert abs(len(frames)/44100-len(data)/rate)<.056
        edge=float(abs(frames[0]-frames[-1]).max())
        peak=float(np.max(abs(frames)))
        assert peak<.988 and (not overlap or edge<.1), (piece,peak,edge)
        print(piece,round(len(frames)/44100,3),file.stat().st_size,"peak",round(peak,3),"join",round(edge,4))

if __name__=='__main__':
    args=argparse.ArgumentParser()
    args.add_argument('source',type=Path)
    args.add_argument('dest',type=Path)
    args.add_argument('--ffmpeg',default="ffmpeg")
    opts=args.parse_args()
    opts.dest.mkdir(exist_ok=True,parents=True)
    prepare(opts.source,opts.dest,opts.ffmpeg)
