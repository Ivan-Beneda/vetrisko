"""Water and air. Two mechanisms for the afterword, each with a working pivot."""
from forge import *

def waterworks():
    # The origin sits on the last piece of dry ground, looking inland.
    m=Model('Waterworks')
    b=m.part('Frame')
    axle=V((0,1.35,-5.43))
    drum=m.part('Drum',axle)
    for x in (-3.64,3.64):
        for z in (-4.65,-6.9):
            b.pipe([(x,-4.32,z),(x,-.4,z),(x,.59,z)],[.33,.25,.19],WOOD,8)
            b.pipe([(x,.395,z),(x,.523,z)],.226,BRASS,8)
        b.block((x,-.26,-5.74),(.27,.34,4.52),CHESTNUT)
        for i in range(10):
            b.block((x,-.069,-3.78-i*.398),(.91,.18,.382),OAK if i%2 else WOOD)
        b.beam((x,0,-4.75),(x,2.1,-6.87),.14,WOOD)
        b.beam((x,0,-6.87),(x,2.1,-4.75),.14,WOOD)
        b.block((x,2.12,-5.81),(.27,.23,2.79),OAK)
        b.pipe([(x,2.12,-6.85),(x,3.13,-6.85),(x,3.42,-6.85)],[.186,.153,.022],COPPER,7)
        b.pipe([(x,2.21,-6.85),(x,2.91,-6.85)],.165,MINT,8)
    for i in range(4):
        b.block((0,-.116,-2.61-i*.347),(8.27,.237,.329),[OAK,'935638','975336','884630'][i])
    for h in (.06,2.084):
        b.block((0,h,-6.87),(7.63,.285,.34),WOOD)
        b.block((0,h+.164,-6.87),(7.9,.062,.36),OAK)
    for x in (-3.64,3.64,-.436,.436):
        b.block((x,.882,-6.87),(.21,2.8,.29),OAK)
    b.beam((-3.72,.1,-6.87),(0,1.35,-6.87),.201,WOOD)
    b.beam((3.72,.1,-6.87),(0,1.35,-6.87),.201,WOOD)
    b.pipe([axle-Z*1.73,axle+Z*1.19],[.224,.218],IRON,10)
    # Twin bronze rims, fourteen paddles and a radial cutout at the central hub.
    for side in (-1,1):
        centre=axle+Z*side*.552
        for radius,depth,ink in ((2.435,.107,LEATHER),(2.572,.092,BRASS),(.827,.067,COPPER)):
            drum.ring(centre,Z,radius,depth,ink,28)
        for i in range(7):
            a=TAU*i/7
            ray=V((sin(a),cos(a),0))
            drum.beam(centre+ray*.121,centre+ray*2.519,.144,OAK)
            drum.pipe([centre+ray*2.44-Z*.133,centre+ray*2.44+Z*.133],.081,GOLD,7)
        drum.pipe([centre-Z*.14,centre+Z*.137],[.45,.451],COPPER,14)
    for i in range(14):
        a=TAU*(i+.48)/14
        tip=V((sin(a),cos(a),0));side=V((cos(a),-sin(a),0))
        centre=axle+tip*2.617
        p=centre-tip*.297-side*.088
        q=centre+tip*.128+side*.014
        drum.prism([p-Z*.674,p+Z*.674,q+Z*.674,q-Z*.674],side*.067,OAK if i%2 else 'b75a36')
        drum.beam(q-Z*.694,q+Z*.694,.06,BRASS)
    drum.pipe([axle+Z*.664,axle+Z*.884,axle+Z*1.117],[.424,.359,.147],BRASS,14)
    drum.pipe([axle+Z*.901,axle+Z*1.151],[.264,.129],GLASS,9)
    # Three glazed gauges with a brass scale. Their water levels are animated in Unity.
    for i,(x,cap) in enumerate(((-1.32,8),(0,5),(1.32,3))):
        y=.26+.15*cap
        b.pipe([(x,0,-2.51),(x,.256,-2.51)],[.493,.385],IRON,10)
        b.block((x,(.23+y)/2,-2.67),(.774,y-.196,.256),NAVY)
        for s in (-1,1):
            b.beam((x+s*.418,.157,-2.431),(x+s*.418,y,-2.431),.061,BRASS)
        for n in range(1,cap+1):
            b.block((x-.3,n*.15+.227,-2.351),(.26 if n==4 else .163,.019,.032),CREAM)
        b.block((x,y,-2.51),(.977,.13,.47),COPPER)
        b.block((x,y+.074,-2.51),(.91,.043,.483),GOLD)
        b.pipe([(x,.13,-2.753),(x,.212,-3.146),(x,.224,-3.82)],.074,BRASS,8)
        liquid=m.part('Water'+str(i),(x,.241,-2.435))
        liquid.block((x,.241+cap*.075,-2.435),(.676,cap*.15,.123),GLASS)
        liquid.block((x,.241+cap*.15,-2.432),(.682,.032,.136),MINT)
    return m

def watchbell():
    m=Model('WatchBell')
    b=m.part('Frame')
    c=m.part('Bell',(0,4.528,0))
    for s in (-1,1):
        x=s*2.568
        for i,ink in enumerate((SLATE,EDGE,IRON)):
            b.block((x,-.117+i*.279,0),(1.088-i*.125,.265,1.315-i*.158),ink)
        b.block((x,2.655,0),(.39,4.578,.563),WOOD)
        for z in (-.287,.287):
            b.block((x,2.429,z),(.14,3.96,.046),OAK)
        for y in (.644,.93,3.37,4.479):
            b.block((x,y,0),(.457,.119,.623),BRASS)
        b.beam((x,3.35,0),(s*1.372,4.625,0),.147,OAK)
        b.beam((x,.815,.18),(x,2.276,.24),.036,BRASS)
        # Hanging flag with a single white route symbol.
        for z,ink in ((.172,RED),(-.172,RED)):
            a=V((x+s*.28,4.593,z));d=V((x+s*.971,4.593,z))
            b.prism([a,d,d-Y*1.93,(a+d)*.5-Y*1.68,a-Y*1.93],Z*.015,ink)
            zf=z+(.022 if z>0 else -.009)
            b.ring((x+s*.631,3.859,zf),Z,.194,.034,CREAM,8)
            b.beam((x+s*.628,3.903,zf),(x+s*.628,3.134,zf),.038,CREAM)
        for x0 in (2.53,3.48):
            b.beam((s*x0,4.719,-.612),(s*x0,5.386,0),.127,OAK)
            b.beam((s*x0,4.719,.612),(s*x0,5.386,0),.127,OAK)
    b.block((0,4.706,0),(7.633,.28,.724),WOOD)
    b.block((0,4.883,0),(7.765,.093,.735),BRASS)
    for z in (-1,1):
        for i in range(21):
            x=-3.52+i*.352
            a=V((x,5.581,0));d=V((x,4.677,z*.875))
            b.prism([a-X*.174,a+X*.174,d+X*.174,d-X*.174],-Y*.137,['245962','296a69','347e78'][i%3])
        b.block((0,4.618,z*.863),(7.787,.11,.115),COPPER)
    b.pipe([(-4,5.612,0),(4,5.612,0)],.123,BRASS,8)
    for sign in (-1,1):
        b.pipe([(sign*3.67,5.52,0),(sign*3.67,5.975,0),(sign*3.67,6.195,0)],[.149,.119,.006],BRASS,6)
    b.ring((0,5.785,0),Z,.465,.064,GOLD,18)
    b.oval((0,5.814,0),(.182,.196,.123),GLASS)
    c.pipe([(0,4.57,0),(0,4.125,0)],.156,IRON,9)
    c.loft((0,3.535,0),[(-.817,1.183,1.183),(-.749,1.24,1.24),(-.615,1.071,1.071),
        (-.563,1.006,1.006),(-.128,.806,.806),(.372,.744,.744),(.62,.54,.54),(.762,.21,.21)],'b86c39',20)
    for h,r,th in ((2.781,1.23,.047),(2.929,1.082,.054),(3.451,.823,.029),(3.586,.803,.037),(3.984,.681,.052)):
        c.ring((0,h,0),Y,r,th,GOLD,20)
    for i in range(10):
        a=i*TAU/10
        off=V((sin(a),0,cos(a)))
        c.pipe([Y*3.061+off*.997,Y*3.212+off*.936,Y*3.349+off*.873],[.012,.094,.017],GOLD,5)
    c.oval((0,2.598,0),(.239,.26,.239),IRON)
    return m
