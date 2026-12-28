"""Publish the frames and stereo mix recorded by the Windows player.
No renderer, AI frames or substitute sound. Requires Python 3, NumPy and FFmpeg.
Example: python Checks/Footage.py path/to/Proof-id path/to/new/output
"""
import argparse
import csv
import itertools
from pathlib import Path
import subprocess as sp
import numpy as np

def stamp(frame):
    ms = round(1000 * frame / 30)
    minutes, rem = divmod(ms, 60_000)
    return f"00:{minutes:02}:{rem // 1000:02}.{rem % 1000:03}"

# First clip in each cue, two subtitle tracks.
words = {
    "cover": ("Vetrisko · Kam sa stratil vietor", "Vetrisko · Where the wind went"),
    "valley": ("V Háji sa zastavil mlyn.", "The mill in the Grove has stopped."),
    "mila": ("Mila posiela Adu po nový hriadeľ.",
             "Mila sends Ada to find the new spindle."),
    "duel": ("Pri prvej truhlici číha železný pes.",
             "An iron hound lurks near the first chest."),
    "mill": ("Keď sa lopatky otočia na sever, otvor mapu.",
             "Point the vanes north, then check the map."),
    "quarry": ("V lome bojuj s moľami a strážcami.",
               "Fight moths and sentries in the quarry."),
    "flock": ("Odveď stratenú kozu z plesa domov do Hája.",
              "Lead the lost goat home from the lake to the Grove."),
    "forest": ("Zisti, kde sa stratila Lea.",
               "Find out where Lea went missing."),
    "bells": ("Rozohraj zvonkohru a skontroluj výbavu.",
              "Play the chimes and check your gear."),
    "crossing": ("Tri pečate otvoria cestu cez most.",
                 "Three seals open the way across the bridge."),
    "antlers": ("Uskoč pred nájazdom mosadzného jeleňa.",
                "Dodge the brass hart’s charge."),
    "wheel": ("Pri plese sa točí vodné koleso.",
              "A waterwheel turns at the lake."),
    "vessels": ("Rozdeľ vodu na dve rovnaké časti.",
                "Divide the water into two equal parts."),
    "watch": ("Nájdi zvon na hrebeni.", "Find the bell on the ridge."),
    "resonance": ("Udrž sa na oboch platniach a odraz strážcov.",
                  "Hold each plate and fend off the sentries."),
}

def subtitles(order, length, folder):
    keys = list(words)
    assert list(order) == keys
    for i, lang in enumerate(("sk", "en")):
        track = ["WEBVTT", ""]
        for j, k in enumerate(keys):
            stop = order[keys[j+1]] if j+1 < len(keys) else length
            assert stop - order[k] >= 60
            track.extend([stamp(order[k]) + " --> " + stamp(stop - 1), words[k][i], ""])
        with (folder / f"vetrisko.{lang}.vtt").open("x", encoding="utf-8", newline="\n") as f:
            f.write("\n".join(track) + "\n")

def cut(source, dest, ffmpeg, compact=None):
    with (source / "edit.csv").open("r", encoding="utf-8-sig") as file:
        entries = list(csv.DictReader(file))
    raw = np.fromfile(source / "stereo-48000.s16", "<i2").reshape(-1, 2)
    order = {}
    blocks = []
    total = 0
    for name, group in itertools.groupby(entries, key=lambda x: x["clip"]):
        strip = list(group)
        frame = int(strip[0]["frame"])
        if name in words:
            order[name] = total
        for offset, e in enumerate(strip):
            if int(e["frame"]) != frame + offset or int(e["index"]) != total + offset:
                raise ValueError(f"{name}: discontinuous frames")
            assert (source / f"{total + offset:05}.jpg").is_file()
        start = int(strip[0]["sample"])
        count = len(strip)*1600
        block = raw[start:start+count].astype("float64") / 32768
        assert len(block) == count and np.max(np.abs(block)) > .002
        # A short gain envelope at hard cuts avoids clicks. The original stereo field stays intact.
        gain = min(3.0, .93/np.max(np.abs(block)), .068/np.mean(block**2)**.5)
        block *= gain
        fade = 720 if name != "resonance" else 12400
        block[:720] *= np.linspace(0, 1, 720)[:,None]
        block[-fade:] *= np.linspace(1, 0, fade)[:,None]
        blocks.append(block)
        total += len(strip)
    pcm = np.concatenate(blocks)
    print(total, "frames", round(total/30, 4), "seconds", order)
    assert len(pcm) == 1600 * total and np.max(np.abs(pcm)) < 1
    dest.mkdir(parents=True, exist_ok=True)
    subtitles(order,total,dest)
    frames = [str(ffmpeg), "-n","-nostdin","-hide_banner","-loglevel","error","-framerate","30","-i",str(source / "%05d.jpg")]
    mp4 = ["-map_metadata","-1","-c:v","libx264","-preset","slow","-threads","5","-pix_fmt","yuv420p","-g","60","-movflags","+faststart"]
    path = dest / "vetrisko.mp4"
    sound = ["-f","s16le","-ar","48000","-ac","2","-i","pipe:0"]
    payload = (pcm*32767).astype("<i2").tobytes()
    width = compact or 1440
    size = ["-vf",f"scale={width}:{width*9//16}:flags=lanczos:in_range=pc:out_range=tv"]
    if compact:
        # Keep the second-pass stats in the private capture folder, outside the web files.
        log = source / f"two-pass-{width}"
        if list(source.glob(log.name+"*")):
            raise FileExistsError("Use a fresh capture or another width for this render.")
        codec = mp4 + ["-b:v","626k","-maxrate","1380k","-bufsize","2890k","-passlogfile",str(log)]
        sp.run(frames + size + codec + ["-an","-pass","1","-f","null","-"], check=True)
        sp.run(frames + sound + size + codec + ["-c:a","aac","-b:a","88k","-pass","2",str(path)],
               check=True, input=payload)
        assert 4_000_000 <= path.stat().st_size <= 4_600_000
        print(path.name,path.stat().st_size)
        return
    sp.run(frames + sound + size + ["-crf","22","-c:a","aac","-b:a","144k"] + mp4 + [str(path)],
           check=True, input=payload)
    assert path.stat().st_size < 24*1024**2
    print(path.name,path.stat().st_size)
    # A single contiguous journey with the goat. No time compression.
    start = order["flock"]
    assert order["forest"] - start >= 150
    path = dest / "vetrisko-loop.mp4"
    sp.run(frames[:-2]+["-start_number",str(start)] + frames[-2:] +
           ["-an","-frames:v","150","-vf","scale=960:540:flags=lanczos:in_range=pc:out_range=tv","-crf","23"] +
           mp4 + [str(path)],check=True)
    print(path.name,path.stat().st_size)

if __name__=="__main__":
    p=argparse.ArgumentParser()
    p.add_argument("source",type=Path)
    p.add_argument("destination",type=Path)
    p.add_argument("--ffmpeg",default="ffmpeg")
    p.add_argument("--compact",type=int,choices=(960,1024),help="Separate two-pass version for the web")
    flags=p.parse_args()
    cut(flags.source, flags.destination, flags.ffmpeg, flags.compact)
