"""Small linked pivots for the living carved portraits. Units are metres."""
from forge import *

IRIS={
    'Ada':'216666','Mila':'578034','Juro':'8a5334','Tea':'54859b','Vilo':'425c4d',
    'Bela':'795432','Tono':'a46723','Iva':'317569','Lea':'236981','Niko':'4486a3',
    'Tana':'604530','Oto':'48646c','Pavol':'22686c'
}

def expression(model,head,name,style,skin,hair):
    wool=style in ('kerchief','bonnet','surveyor')
    mature=style in ('beard','grey','surveyor','bonnet','bun')
    beard=style in ('beard','grey','surveyor')
    cheerful=name in ('Mila','Iva','Lea','Tono','Niko','Vilo','Pavol')
    height=1.503 if wool else 1.509
    eyebrow=1.535 if wool else 1.546
    brows=model.part('Brows',(0,eyebrow,.182))
    eyes=model.part('Eyes',(0,height,.18))
    gaze=model.part('Look',(0,height,.196))
    # Angular bridge, rounded tip and tiny nostrils, including on the bearded profiles.
    base=.024 if mature else .019
    head.loft((0,1.473,.185),[(-.013,base*.71,.018),(.002,base*1.12,.025),
              (.019,base,.021),(.046,base*.55,.009,0,-.013)],skin,8,pi/8)
    for s in (-1,1):
        head.oval((s*.014,1.465,.192),(.006,.003,.006),'95482e',5,3)
        head.oval((s*.17,1.502,.014),(.029,.047,.03),skin,7,4)
        head.oval((s*.182,1.506,.036),(.015,.028,.012),'b95d42',6,3)
        # A warm cheek plane follows the bevel at the temple.
        cheek='b75c43' if name in ('Tana','Vilo','Juro','Tono') else 'db7958'
        def plane(x,y):
            t=(y-1.457)/.065
            u=x/(.169+.015*t)
            z=cos(pi/12)+(u-sin(pi/12))*(cos(pi/4)-cos(pi/12))/(sin(pi/4)-sin(pi/12))
            return (s*x,y,.0168+(.162+.012*t)*z)
        side=[plane(.096+s*.021*cos(i*pi/4),1.468+.008*sin(i*pi/4)) for i in range(8)]
        head.solid(side,[tuple(range(8))],cheek,0)
        if mature:
            head.pipe([plane(.096,1.48),plane(.109,1.48),plane(.118,1.483)],[.001,.002,.001],'99533d',5)
        x=s*.069
        narrow=name in ('Juro','Oto','Tana','Vilo')
        ry=.021 if narrow else .024
        # The whites and their ink rims are a hinged pair. Sliding the pupils
        # never translates the outline of the eyes along with the gaze.
        eyes.oval((x,height,.174),(.034,ry+.002,.014),'613537',10,5)
        eyes.oval((x,height-.001,.178),(.031,ry,.014),IVORY,10,5)
        eyes.pipe([(s*.037,height+.003,.188),(s*.052,height+ry*.75,.188),
                   (s*.076,height+ry,.179),(s*.094,height+ry*.64,.171),
                   (s*.112,height+.012,.158)],[.0015,.004,.006,.005,.002],INK,5)
        if name in ('Ada','Iva','Lea','Mila','Tana','Tea'):
            eyes.pipe([(s*.091,height+.014,.173),(s*.105,height+.017,.166),
                       (s*.119,height+.027,.154)],[.006,.004,.001],INK,4)
        ix=s*.064
        gaze.oval((ix,height,.189),(.020,ry*.944,.008),BLACK,9,4)
        gaze.oval((ix,height-.002,.193),(.017,ry*.817,.006),IRIS[name],10,4)
        gaze.oval((ix,height+.003,.197),(.012,ry*.636,.005),'162132',9,4)
        gaze.oval((ix-.006,height+.009,.201),(.006,.006,.004),IVORY,6,3)
        gaze.oval((ix+.008,height-.009,.2),(.003,.003,.003),LIGHT,5,3)
        brow='604340' if style in ('bun','grey') else hair
        thick=.011 if narrow or beard else .008
        slant=-.007 if name in ('Tana','Iva','Ada','Juro') else .004 if mature else .001
        brows.pipe([(s*.029,eyebrow+slant,.189),(s*.063,eyebrow+.007,.182),
                    (s*.09,eyebrow+.004,.173),(s*.117,eyebrow-.003,.153)],
                   [thick*.69,thick,thick*.69,.002],brow,6)
        if name=='Ada' or style=='bun':
            head.oval((s*.183,1.454,.031),(.013,.026,.014),GOLD,5,3)
        if style=='bun': head.ring((s*.072,height,.197),Z,.048,.005,BRASS,14)
    if style=='bun':head.beam((-.025,height+.006,.203),(.025,height+.006,.203),.006,BRASS)

    # A shallow jaw motion can open this curved line into a spoken syllable.
    zz=.202 if beard else .166
    yy=1.404 if beard else 1.421
    mouth=model.part('Mouth',(0,yy,zz))
    r=.041 if cheerful else .033
    lift=.009 if cheerful else -.002 if name in ('Tana','Oto') else .004
    mouth.pipe([(-r,yy+lift,zz-.007),(-r*.64,yy+.001,zz-.003),
                (0,yy-.003,zz),(r*.57,yy,zz-.003),(r,yy+lift+.002,zz-.007)],
               [.002,.005,.007,.005,.0015],'542d2c',7)
    if not beard:
        mouth.pipe([(-.021,yy-.007,.163),(0,yy-.011,.165),(.023,yy-.006,.163)],
                   [.001,.004,.001],'b75d47',5)
    if cheerful:
        mouth.oval((0,yy,zz+.006),(.017,.002,.0015),CREAM,7,3)
