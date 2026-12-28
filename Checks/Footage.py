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

# In, duration in actual frames. Keep the order of the recorded journey.
edit = [
    ("cover", 0, 46),
    ("valley", 5, 62),
    ("mila", 6, 64),
    ("quarry", 7, 70),
    ("flock", 16, 68),
    ("crossing", 1, 63),
    ("antlers", 5, 86),
    ("wheel", 9, 39),
    ("vessels", 12, 66),
    ("resonance", 7, 69),
    ("flight-plan", 4, 67),
    ("launch", 6, 112),
    ("course-5", 7, 158),
    ("glide-home", 2, 83),
    ("miller-map", 2, 67),
    ("medallion", 3, 69),
]

words = {
    "cover": ("Vetrisko · Mapa návratu", "Vetrisko · A map home"),
    "mila": ("Mila posiela Adu po hriadeľ do mlyna.", "Mila needs a new spindle for the mill."),
    "quarry": ("V lome číhajú železné psy.", "Iron hounds guard the quarry."),
    "flock": ("Doveď kozu späť do Hája.", "Lead the goat back to the Grove."),
    "crossing": ("Tri pečate otvoria most.", "Three seals open the bridge."),
    "antlers": ("Uskoč pred mosadzným jeleňom.", "Dodge the brass hart’s charge."),
    "wheel": ("Pri plese rozdeľ vodu na dve časti.", "Split the water at the lakeside sluice."),
    "resonance": ("Rozozvuč obe platne na hrebeni.", "Sound both plates on the ridge."),
    "flight-plan": ("Voľba vo veži určí prvú trasu.", "The tower choice sets your first route."),
    "launch": ("Zvoľ dráhu k ďalšej značke.", "Choose a lane to reach the next mark."),
    "course-5": ("Poryv na posledných 12 m pridá pečiatku.",
                 "Use Gust in the last 12 m to earn a stamp."),
    "glide-home": ("Krídlo pristane pri mlyne.", "The wing lands by the mill."),
    "miller-map": ("Doruč Mile mapu oboch brehov.", "Give Mila the map of both banks."),
    "medallion": ("Medailón po poryve obnoví úskok.", "With the locket, Gust readies a dodge."),
}

def subtitles(order, length, folder, title, labels):
    keys = list(labels)
    assert list(order) == keys and order[keys[0]] == 0
    for i, lang in enumerate(("sk", "en")):
        track = ["WEBVTT", ""]
        for j, k in enumerate(keys):
            stop = order[keys[j+1]] if j+1 < len(keys) else length
            assert stop - order[k] >= 60
            track.extend([stamp(order[k]) + " --> " + stamp(stop - 1), labels[k][i], ""])
        with (folder / f"{title}.{lang}.vtt").open("x", encoding="utf-8", newline="\n") as f:
            f.write("\n".join(track) + "\n")

def cut(source, dest, ffmpeg, compact=None):
    with (source / "edit.csv").open("r", encoding="utf-8-sig") as file:
        entries = list(csv.DictReader(file))
    raw = np.fromfile(source / "stereo-48000.s16", "<i2").reshape(-1, 2)
    clips = {}
    for name, group in itertools.groupby(entries, key=lambda x: x["clip"]):
        strip = list(group)
        frame = int(strip[0]["frame"])
        assert name not in clips
        clips[name] = strip
        for offset, e in enumerate(strip):
            index = int(e["index"])
            if int(e["frame"]) != frame + offset or entries[index] is not e:
                raise ValueError(f"{name}: discontinuous frames")
            assert (source / f"{index:05}.jpg").is_file()
    arrival = list(clips) == ["mill-approach"]
    plan = [("mill-approach", 0, len(entries))] if arrival else edit
    order, blocks, ranges = {}, [], []
    total = 0
    for name, skip, count in plan:
        strip = clips[name][skip:skip+count]
        assert len(strip) == count
        begin, end = int(strip[0]["index"]), int(strip[-1]["index"])
        assert not ranges or ranges[-1][1] < begin
        ranges.append((begin, end))
        if name in words:
            order[name] = total
        start = int(strip[0]["sample"])
        block = raw[start:start+1600*count].astype("float64") / 32768
        assert len(block) == count*1600 and np.max(np.abs(block)) > .002
        # Gain and short fades hide clicks at cuts and preserve the stereo field.
        gain = min(3.0, .86/np.max(np.abs(block)), .068/np.mean(block**2)**.5)
        block *= gain
        fade = 12400 if name == plan[-1][0] else 720
        block[:720] *= np.linspace(0, 1, 720)[:,None]
        block[-fade:] *= np.linspace(1, 0, fade)[:,None]
        blocks.append(block)
        total += count
    pcm = np.concatenate(blocks)
    print(total, "frames", round(total/30, 4), "seconds", order)
    assert len(pcm) == 1600 * total and np.max(np.abs(pcm)) < 1
    dest.mkdir(parents=True, exist_ok=True)
    title = "vetrisko-landing" if arrival else "vetrisko"
    if arrival:
        # The whole approach uses one uncut sequence. The last 63 frames show the landing page.
        labels = {
            "approach": ("Múčna cesta · Na západ od Hája", "Flour road · West of the Grove"),
            "mill": ("Posledná značka je nad mlynom.", "The last mark is above the mill."),
            "land": ("Krídlo dosadne na veternú ružicu.", "The wing lands on the wind rose."),
        }
        order = {"approach": 0, "mill": (total-126)//2, "land": total-126}
        subtitles(order, total, dest, title, labels)
    else:
        subtitles(order, total, dest, title, words)
    frames = [str(ffmpeg), "-n","-nostdin","-hide_banner","-loglevel","error","-framerate","30","-i",str(source / "%05d.jpg")]
    mp4 = ["-map_metadata","-1","-c:v","libx264","-preset","slow","-threads","5","-pix_fmt","yuv420p","-g","60","-movflags","+faststart"]
    path = dest / (title + ".mp4")
    sound = ["-f","s16le","-ar","48000","-ac","2","-i","pipe:0"]
    payload = (pcm*32767).astype("<i2").tobytes()
    width = compact or (1600 if arrival else 1440)
    selection = "+".join(f"between(n,{first},{last})" for first,last in ranges)
    scan = f"select='{selection}',setpts=N/(30*TB),"
    size = ["-vf", scan + f"scale={width}:{width*9//16}:flags=lanczos:in_range=pc:out_range=tv"]
    if compact:
        # Keep pass statistics with the raw capture. Keep about 4.3 MB for the whole clip.
        log = source / f"two-pass-{width}-{dest.name}"
        if list(source.glob(log.name+"*")):
            raise FileExistsError("Choose a new destination for this render.")
        rate = round(4_300_000 * 8 * 30 / total / 1000 - 92)
        codec = mp4 + ["-b:v",f"{rate}k","-maxrate",f"{rate*2}k","-bufsize",f"{rate*4}k","-passlogfile",str(log)]
        sp.run(frames + size + codec + ["-an","-pass","1","-f","null","-"], check=True)
        sp.run(frames + sound + size + codec + ["-c:a","aac","-b:a","88k","-pass","2",str(path)],
               check=True, input=payload)
        print(path.name,path.stat().st_size)
        assert 4_000_000 <= path.stat().st_size <= 4_600_000
        return
    quality = ["-crf","21"] if arrival else ["-crf","22","-maxrate","4480k","-bufsize","5850k"]
    sp.run(frames + sound + size + quality + ["-c:a","aac","-b:a","144k"] + mp4 + [str(path)],
           check=True, input=payload)
    print(path.name,path.stat().st_size)
    assert path.stat().st_size < 24*1024**2
    if arrival:
        return
    # Five uninterrupted seconds over the Grove, no speed change, no audio.
    flight = clips["course-5"]
    assert len(flight) >= 160
    start = int(flight[10]["index"])
    path = dest / "vetrisko-loop.mp4"
    sp.run(frames[:-2]+["-start_number",str(start)] + frames[-2:] +
           ["-an","-frames:v","150","-vf","scale=960:540:flags=lanczos:in_range=pc:out_range=tv","-crf","26"] +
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
