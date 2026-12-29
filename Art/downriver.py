"""Lantern memories. Working cart, repairs in tin, tea and a pair of oil lamps.
Every object is exported at its actual scale in metres. The wheel bearings,
bail and handles are also the anchors used in the runtime animation.
"""
from glasshouse import *
from hamlet import wheel, LARCH


def tin(b,origin,size):
    p=V(origin)
    b.loft(p,[(h*size,r*size,r*size) for h,r in
        ((0,.144),(.029,.157),(.327,.166),(.406,.143),(.47,.092),(.533,.089),(.543,.115))],EDGE,14)
    for y,r,tint in ((.025,.156,STEEL),(.061,.154,STEEL),(.293,.169,STEEL),
                     (.382,.156,COLD),(.468,.097,IRON),(.535,.11,STEEL)):
        b.ring(p+Y*y*size,Y,r*size,.009*size,tint,14)
    b.loft(p+Y*.545*size,[(0,.116*size,.116*size),(.039*size,.041*size,.041*size)],STEEL,14)
    b.oval(p+Y*.586*size,(.029*size,.025*size,.029*size),WOOD,7,3)
    for k in (-1,1):
        b.pipe([p+V((k*x*size,y*size,0)) for x,y in
             ((.144,.398),(.206,.412),(.223,.387),(.224,.326),(.171,.308))],.011*size,COLD,6)
    b.pipe([p+V((r*.84,y,.58*r))*size for r,y in
           ((.161,.078),(.165,.226),(.169,.281))],[.001,.008,.003],IVORY,5)


def glasscart():
    m=Model('TinCart')
    b=m.part('Frame')
    for s,key in ((-1,'Left'),(1,'Right')):
        axle=(s*.815,.552,0)
        hub=m.part('Axle'+key,axle)
        wheel(hub,*axle,.503)
        for i in range(12):
            axis=V((0,cos(i*TAU/12),sin(i*TAU/12)))
            hub.oval(V(axle)+X*.069*s+axis*.452,(.018,.021,.021),BRASS,6,3)
        color=PEACOCK if s<0 else VERDIGRIS
        b.pipe([(s*.47,.696,-1.11),(s*.39,.65,.82),(s*.323,.644,2.38)],
            [.085,.067,.053],WOOD,7)
        b.pipe([(s*.328,.645,2.283),(s*.316,.644,2.612)],.059,LEATHER,7)
        for z in (-.96,-.327,.327,.96):
            b.beam((s*.621,.674,z),(s*.714,1.396,z),.053,WOOD,5)
            b.beam((s*.694,1.284,z),(s*.714,1.396,z),.061,OAK,5)
        for i in range(3):
            b.block((s*(.621+.027*i),.899+.164*i,0),(.066,.145,2.13),[OAK,color,WOOD][i])
        b.block((s*.693,1.327,0),(.081,.042,2.166),BRASS)
        for i in range(4):
            q=V((s*.681,1.064,-.74+.491*i))
            b.prism([q+Y*.058,q-Z*.148,q-Y*.058,q+Z*.148],s*.016*X,WHEAT)
            b.oval(q+X*s*.018,(.008,.032,.032),color,6,3)
    b.pipe([(-.949,.551,0),(.949,.551,0)],.073,IRON,9)
    for i in range(7):
        b.block((i*.177-.531,.775,0),(.168,.104,2.064),OAK)
        b.block((i*.177-.531,.993,-.99),(.166,.414,.073),LARCH if i%2 else WOOD)
    b.block((0,1.199,-1.011),(1.323,.059,.073),WINE)
    for z in (-.74,-.302):
        for x in (-.369,0,.369):
            tin(b,(x,.837,z),.78+.22*sin(z*31+x*13)**2)
    b.block((-.261,.994,.507),(.571,.338,.812),WINE)
    for x in (-.453,-.086):
        b.block((x,1,.507),(.062,.35,.817),OCHRE)
    for i in range(3):
        b.ring((-.26,1.171+.033*i,.506),Y,.209,.017,LIMESTONE,16)
    return m


def lampion():
    m=Model('OilLamp')
    b=m.part('Frame')
    # The origin sits in the middle of the carrying loop.
    b.ring((0,-.071,0),Z,.073,.0095,BRASS,19)
    b.pipe([(-.041,-.012,0),(0,0,0),(.041,-.012,0)],.014,LEATHER,8)
    b.loft((0,-.161,0),[(-.052,.128,.128),(-.035,.119,.119),
        (-.01,.058,.058),(.03,.036,.036)],PEACOCK,10,pi/10)
    for y in (-.409,-.208):
        b.pipe([(0,y,0),(0,y+.021,0)],.116,BRASS,10,pi/10)
    b.loft((0,-.428,0),[(-.012,.107,.107),(.001,.12,.12),(.049,.084,.084)],CHESTNUT,10,pi/10)
    for i in range(5):
        d=V((sin(TAU*i/5),0,cos(TAU*i/5)))
        b.pipe([d*.105+Y*y for y in (-.411,-.201)],.0085,COPPER,5)
        b.oval(d*.109-Y*.396,(.01,.01,.01),GOLD,5,3)
    g=m.part('Glass',(0,-.303,0))
    g.loft((0,-.303,0),[(-.093,.052,.052),(-.054,.085,.085),
            (.036,.08,.08),(.092,.04,.04)],'ffd190',12)
    return m


def mug(name,china,band,mended=False):
    m=Model(name)
    b=m.part('Frame')
    b.loft((0,0,0),[(0,.059,.059),(.014,.064,.064),(.033,.077,.077),
        (.116,.087,.087),(.139,.083,.083)],china,18)
    b.pipe([(0,.14,0),(0,.141,0)],.077,CHESTNUT,18)
    b.ring((0,.139,0),Y,.083,.006,band,18)
    for y,r in ((.029,.076),(.037,.079),(.105,.087)):
        b.ring((0,y,0),Y,r,.0031,band,18)
    b.pipe([(.076,.109,0),(.122,.12,0),(.147,.098,0),(.139,.064,0),(.122,.046,0),(.076,.044,0)],
        [.013,.012,.014,.013,.012,.011],band,7)
    for i in range(11):
        u=TAU*i/11
        p=V((sin(u)*.084,.07,cos(u)*.084))
        b.oval(p,(.007,.014,.007),band,6,3)
    if mended:
        b.pipe([(.019,.14,.084),(0,.109,.089),(.007,.088,.088),(-.018,.051,.081),(-.014,.033,.077)],
            .0034,WINE,5)
        for y in (.072,.124):
            b.beam((-.019,y,.089),(.016,y+.005,.086),.0037,BRASS,5)
    return m


def paddle():
    m=Model('Paddle')
    b=m.part('Frame')
    b.pipe([(0,-1.448,0),(0,.438,0)],[.035,.024],OAK,10)
    b.pipe([(-.088,.431,0),(.088,.431,0)],.033,WOOD,10)
    for y in (-.097,.297):
        b.pipe([(0,y,0),(0,y+.069,0)],.029,LEATHER,9)
    b.loft((0,-1.362,0),[(-.513,.071,.032),(-.449,.116,.032),(-.097,.088,.034),(.179,.033,.037)],PEACOCK,10)
    b.loft((0,-1.813,0),[(0,.119,.034),(.041,.114,.034)],WHEAT,10)
    b.pipe([(0,-1.748,.034),(0,-1.367,.035),(0,-1.204,.033)],[.003,.016,.009],OAK,7)
    return m


def letters():
    yield glasscart()
    yield lampion()
    yield mug("WhiteTea",CREAM,PEACOCK)
    yield mug("BlueTea",VERDIGRIS,BRASS,True)
    yield paddle()
