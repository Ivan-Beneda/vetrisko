"""Regenerate the selected Vetrisko FBX assets in an isolated Blender process."""
import argparse
import sys
import os
from pathlib import Path
art=Path(__file__).resolve().parent
sys.path.insert(0,str(art))
sys.dont_write_bytecode=True
from forge import *
from cast import weapon
from spine import CAST as WARDROBE, person as actor

def selected(group):
    if group in ('guardian','all'):
        from fireglass import guardian
        yield guardian()
    if group in ('letters','all'):
        from downriver import letters
        yield from letters()
    if group in ('glass','all'):
        from glasshouse import works
        yield from works()
    if group in ('wing','all'):
        from wing import airborne
        yield from airborne()
    if group in ('signal','all'):
        from relay import waterworks, watchbell
        yield waterworks()
        yield watchbell()
        if group=='signal':
            yield actor('Pavol')
    if group=='village':
        from vale import house, windmill
        for name in ('Shop','House','Hut'):
            yield house(name)
        yield windmill()
        yield actor('Juro')
    if group=='actors':
        for name in WARDROBE:
            yield actor(name)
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
        # The lamp chapter gives every lake skiff the same planked hull.
        # Do not let the earlier background model replace it in an all build.
        for model in windlife():
            if model.key!='Skiff':
                yield model
            elif group=='hamlet':
                from glasshouse import ferry
                yield ferry()

if __name__=='__main__':
    args=argparse.ArgumentParser()
    args.add_argument('--group',choices=('guardian','glass','letters','cast','wing','village','actors','fauna','vale','hamlet','signal','all'),default='all')
    args.add_argument('--output',type=Path,default=art.parent/'Assets'/'Vetrisko'/'Resources'/'Sculpture')
    opts=args.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    for model in selected(opts.group):
        key=model.name if hasattr(model,'name') else model.key
        target=opts.output/(key+'.fbx')
        if target.exists():raise FileExistsError(target)
        model.export(opts.output)
