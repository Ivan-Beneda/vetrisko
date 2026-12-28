"""Regenerate the selected Vetrisko FBX assets in an isolated Blender process."""
import argparse
import sys
import os
from pathlib import Path
art=Path(__file__).resolve().parent
sys.path.insert(0,str(art))
sys.dont_write_bytecode=True
from forge import *
from cast import actor, weapon, WARDROBE

def selected(group):
    if group in ('signal','all'):
        from relay import waterworks, watchbell
        yield waterworks()
        yield watchbell()
        if group=='signal':
            yield actor('Pavol')
    if group in ('cast','all'):
        for name in WARDROBE:
            yield actor(name)
        for name in ('Blade','Spear','Bow','Dawn','StormBow'):
            yield weapon(name)
    if group in ('fauna','all'):
        from fauna import bestiary
        yield from bestiary()
    if group in ('vale','all'):
        from vale import landscape
        yield from landscape()
    if group in ('hamlet','all'):
        from hamlet import windlife
        yield from windlife()

if __name__=='__main__':
    args=argparse.ArgumentParser()
    args.add_argument('--group',choices=('cast','fauna','vale','hamlet','signal','all'),default='all')
    args.add_argument('--output',type=Path,default=art.parent/'Assets'/'Vetrisko'/'Resources'/'Sculpture')
    opts=args.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    for model in selected(opts.group):
        model.export(opts.output)
