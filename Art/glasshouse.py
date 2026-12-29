"""An original valley glasshouse. Every profile is drawn in local metres."""
from forge import *
from fireglass import ONYX, INKBLUE, HAZE, MAGMA, LAVA, SUN, HEAT, GLAZE, SEA, AZURE, AQUA, CINNABAR, gem

BAKED='ad6750'
RUIN='623b45'
CLAY='c0805b'
LIMESTONE='d8aa7b'
MORTAR='534354'
PEACOCK='1a515c'
VERDIGRIS='2d7770'
BRICK='a04d38'
PLUM='50324b'
OCHRE='bd6d34'
COLD='364b65'
WINE='792e3f'
WHEAT='e4b578'


def rosette(b,p,r,ink=BRASS):
    p=V(p)
    for k in range(8):
        a=k*TAU/8
        u=V((sin(a),cos(a),0))*r
        v=V((cos(a),-sin(a),0))*r
        b.prism([p+u*.125,p+u*.46+v*.143,p+u*(.99 if k%2==0 else .81),p+u*.46-v*.143],
            Z*r*.09,ink if k%2==0 else COPPER)
    b.oval(p+Z*r*.12,(.155*r,.155*r,.087*r),SUN,9,3)


def oven(b,p,w,h,stone,fuel):
    # Stepped hood, fan of individually cut brick voussoirs and an open hearth.
    p=V(p)
    def point(a,r): return p+V((sin(a)*r*w,h-w+cos(a)*r*w,.058))
    b.block(p+Y*((h-w)/2),(w*2.08,h-w,.13),ONYX)
    for i in range(-5,5):
        a=i*pi/10
        end=a+pi/10
        b.prism([point(a,.011),point(end,.011),point(end,1.08),point(a,1.08)],Z*.087,INKBLUE)
        b.prism([point(a+.023,1),point(end-.023,1),point(end-.023,1.32),point(a+.023,1.32)],
                Z*(.265 if i not in (0,-1) else .337),stone if i%2 else LIMESTONE)
    for s in (-1,1):
        for j in range(4):
            step=(h-w)/4
            b.block(p+V((s*1.157*w,step*(.5+j),.18)),(.299*w,step*.92,.268),stone if j%2 else LIMESTONE)
    b.block(p+Y*.14+Z*.107,(w*2.9,.28,.609),MORTAR)
    for i in range(-3,4):
        x=i*w*.251
        t=h*(.34+.42*abs(sin(i*1.908)))*(1-.168*abs(i))
        b.pipe([p+V((x,.249,.142)),p+V((x-.071,t*.609,.136)),p+V((x+.056,t,.145))],
            [w*.165,w*.097,.009],fuel if i%2 else MAGMA,5)
        b.pipe([p+V((x,.237,.32)),p+V((x,.279+t*.87,.32))],.044,ONYX,5)
    b.block(p+Y*(h*.39)+Z*.316,(w*2.26,.084,.085),COPPER)


def stack(b,p,r,h):
    p=V(p)
    b.loft(p,[(-2,1.89*r,1.87*r),(2.28,1.79*r,1.72*r),(h*.4,1.346*r,1.291*r),
              (h*.62,r,r),(h*.967,.769*r,.769*r),(h,.936*r,.935*r)],
              [RUIN,BAKED,BRICK,BRICK],12)
    for t in range(20):
        y=h*(.28+.034*t)
        radius=r*(1.592-.88*y/h)
        if t in (2,7,9,15,16,19):
            b.pipe([p+Y*y,p+Y*(y+.17)],radius*1.1,COPPER if t%2 else PEACOCK,12)
        for k in range(3):
            phi=k*1.46-.86+t*1.97
            a=V((sin(phi),0,cos(phi)))
            b.block(p+a*radius+Y*(y+.08),(r*.34,.18,r*.16),CLAY if k==1 else RUIN,phi)
    b.loft(p,[(h-.195,r*.932,r*.932),(h,r*1.076,r*1.076),
              (h+.29,r*1.086,r*1.086),(h+.5,r*.92,r*.92)],
            [COPPER,BRASS,PEACOCK],14)
    b.pipe([p+Y*(h+.481),p+Y*(h+.513)],.788*r,ONYX,14)


def house():
    # The tall chimneys are built into the cliff beyond the playable paving.
    m=Model('Glasshouse')
    b=m.part('Frame')
    b.block((0,1.248,-.097),(26.87,10.05,3.126),MORTAR)
    b.block((0,5.528,.842),(15.8,5.08,1.577),RUIN)
    stack(b,(-4.913,0,-.196),1.236,14.26)
    stack(b,(5.461,0,-.742),1.519,17.392)
    stack(b,(11.43,0,-.467),1.014,10.058)
    stack(b,(-10.584,0,-.949),.89,11.798)
    rand=Random(5501)
    for j in range(8):
        x=-13.21
        while x<13.2:
            length=min(13.45-x,rand.uniform(1.165,2.14))
            b.block((x+length*.5,.34+.672*j,1.45),(length-.061,.607,.409),
                    rand.choice((BAKED,RUIN,BRICK,CLAY,RUIN)))
            x+=length
    for level,size,tone in ((.132,.33,INKBLUE),(5.482,.24,LIMESTONE),(6.121,.46,PEACOCK)):
        b.block((0,level,1.54),(27.317,size,.881),tone)
    for k in range(-6,7):
        x=k*2.12
        if abs(k)%2==1:
            oven(b,(x,.54,1.742),1.06,3.137,LIMESTONE,HEAT)
        else:
            b.block((x,2.867,1.881),(.42,4.582,.539),WINE)
            b.block((x,5.661,2.16),(.652,1.734,.743),OAK)
            b.block((x,3.894,1.872),(.584,.38,.772),BRASS)
            gem(b,(x,3.225,2.165),.201,.382,.161,[SEA,GLAZE,AZURE,AQUA])
            for s in (-1,1):
                b.beam((x,4.225,2.013),(x+s*1.294,5.909,2.126),.167,WOOD)
    # Tilted roof with individual copper laps above the working doors.
    for i in range(33):
        x=-13.43+i*.812
        panel=[(x,7.136,.632),(x+.787,7.136,.632),(x+.787,5.74,2.794),(x,5.74,2.794)]
        b.prism(panel,Y*.171,[VERDIGRIS,PEACOCK,GLAZE][i%3])
        b.pipe([(x,7.238,.623),(x,5.867,2.79)],.055,BRASS if i%4==0 else COPPER,6)
    b.block((0,5.773,2.799),(27.67,.106,.161),COPPER)
    # Gable with radial crown glass and a dark hollow around its outer ring.
    b.prism([(-4.485,5.961,1.814),(0,11.794,1.814),(4.485,5.961,1.814)],Z*.57,PLUM)
    for k in (-1,1):
        b.pipe([(k*4.111,6.434,2.596),(0,11.894,2.596)],[.237,.177],WOOD,6)
        b.pipe([(k*4.36,6.449,2.599),(0,12.129,2.599)],[.113,.092],BRASS,6)
        b.beam((k*1.988,6.221,2.37),(k*1.988,8.859,2.37),.132,OAK)
        b.pipe([(k*1.98,7.14,2.382),(k*1.98,10.171,2.382)],[.1,.08],BRASS,7)
        b.loft((k*1.98,10.17,2.379),[(0,.11,.11),(.246,.231,.231),(.818,.017,.017)],GLAZE,7)
    oculus=V((0,8.348,2.409))
    b.pipe([oculus-Z*.16,oculus+Z*.15],1.471,ONYX,24)
    for radius,thick,c in ((1.588,.108,COPPER),(1.376,.042,SUN),(.49,.068,BRASS)):
        b.ring(oculus+Z*.22,Z,radius,thick,c,22)
    rosette(b,oculus+Z*.178,1.292)
    gem(b,oculus+Z*.321,.37,.391,.261,[GLAZE,AZURE,AQUA,SEA])
    # Upright braces and one field ladder, offset so the two stacks differ.
    for x in (-12.49,8.562):
        for k in (-1,1): b.pipe([(x+.36*k,.092,2.938),(x+.36*k,7.276,2.938)],.064,WOOD,6)
        for j in range(16):b.beam((x-.39,.503+.412*j,2.935),(x+.39,.503+.412*j,2.935),.053,OAK)
    for k in (-1,1):
        for j in range(3):
            a=V(((3.06+j*.586)*k,4.726+.48*j,2.681))
            b.pipe([a,a+Y*1.538,a+Y*1.975+X*(k*.461),a+Y*1.975+X*(k*2.3),a+Y*2.31+X*(k*2.67)],
                   [.126,.172,.143,.163,.117],COPPER,9)
            b.pipe([a+Y*1.191,a+Y*1.415],.192,BRASS,8)
    return m


def mirror():
    m=Model('GlassPane')
    b=m.part('Frame')
    for i in range(3):
        width=2.46-.207*i
        b.block((0,i*.257,.04),(width,.281,1.302-.247*i),[MORTAR,LIMESTONE,COPPER][i])
    b.block((0,.711,.074),(1.588,.524,.761),PEACOCK)
    center=V((0,2.424,0))
    for k in (-1,1):
        x=k*.936
        points=[(x,.694,0),(x,2.88,0),(x*.813,3.426,0),(0,4.218,0)]
        b.pipe(points,[.113,.074,.084,.111],COPPER,8)
        b.pipe([(x*1.233,.316,-.089),(x*1.227,2.96,-.089),(x,3.568,-.089),(0,4.487,-.089)],
               [.106,.085,.081,.217],PEACOCK,8)
        for j in range(6):
            y=.776+j*.364
            b.pipe([(x,y,0),(x,y+.102,0)],.15,BRASS if j in (0,5) else GLAZE,9)
        b.pipe([(x*.957,.953,.067),(x*.956,1.827,.051),(k*.633,2.412,0)],[.089,.153,.127],BRASS,7)
        b.pipe([(x,.925,0),(0,1.61,0)],.068,COPPER,7)
        gem(b,(k*.551,1.159,.162),.121,.24,.084,[SUN,LAVA,MAGMA,SUN])
    b.pipe([(0,3.86,0),(0,4.817,0)],[.161,.043],BRASS,9)
    b.oval((0,4.168,0),(.291,.229,.264),PEACOCK,9)
    gem(b,(0,4.445,.267),.19,.379,.116,[AZURE,SEA,GLAZE,AQUA])
    b.pipe([(0,.457,0),(0,1.912,0)],[.154,.218],PEACOCK,10)
    b.ring(center,Z,.97,.075,COPPER,24)
    b.ring(center,Z,.881,.03,SUN,24)
    for j in range(16):
        a=TAU*j/16
        p=center+V((sin(a),cos(a),0))*.946
        b.pipe([p+Z*.081,p+Z*.159],.047 if j%2 else .072,GOLD,6)
    dial=m.part('Dial',center)
    dial.ring(center+Z*.078,Z,.804,.062,BRASS,16)
    for i in range(8):
        a=TAU*i/8
        glint=V((sin(a),cos(a),0))
        v=center+glint*.801+Z*.248
        side=V((cos(a),-sin(a),0))
        dial.prism([v-side*.096,v+glint*.194,v+side*.096,v-glint*.266],Z*.043,
            SUN if i%2==0 else COPPER)
    lens=m.part('Lens',center)
    lens.pipe([center-Z*.116,center,center+Z*.152,center+Z*.232],[.4,.781,.664,.312],
        [PEACOCK,SEA,GLAZE,AZURE],12,ref=X)
    gem(lens,center+Z*.24,.497,.554,.207,[GLAZE,AQUA,SEA,AZURE])
    return m


def pump():
    m=Model('FireHandle')
    b=m.part('Frame')
    b.loft((0,0,0),[(-.21,.55,.55),(.229,.517,.518),(.461,.334,.331),(.568,.29,.298)],MORTAR,8)
    b.pipe([(0,.438,0),(0,1.118,0)],.227,PEACOCK,8)
    for y in (.344,.471,.887,1.103):
        radius=.436-.204*(y-.309)
        b.pipe([(0,y,0),(0,y+.116,0)],radius,COPPER,9)
    for s in (-1,1): b.beam((s*.176,.824,0),(s*.232,1.286,0),.068,BRASS)
    stem=m.part('Lever',(0,1.214,0))
    stem.pipe([(-.32,1.217,0),(.32,1.217,0)],.089,COPPER,8)
    stem.pipe([(0,1.216,0),(0,1.513,.339)],[.084,.055],ONYX,8)
    stem.pipe([(-.271,1.513,.341),(.271,1.513,.341)],.084,WOOD,10)
    gem(b,(0,.676,.253),.157,.205,.117,[AZURE,SEA,GLAZE,AQUA])
    return m


def brooch():
    m=Model('Brooch')
    b=m.part('Frame')
    b.oval((0,0,0),(.133,.151,.044),ONYX,10)
    b.ring((0,0,.026),Z,.107,.015,BRASS,16)
    gem(b,(0,0,.047),.086,.109,.045,[AZURE,AQUA,GLAZE,SEA])
    for s in (-1,1):
        b.pipe([(0,-.071,.015),(s*.146,-.04,.012),(s*.191,.019,.016)],[.02,.022,.004],SUN,5)
        b.oval((s*.107,.033,.038),(.018,.021,.022),HEAT,6,3)
    b.pipe([(0,-.11,.025),(0,-.172,.028)],[.024,.012],BRASS,5)
    b.oval((0,-.187,.026),(.024,.041,.035),AZURE,7,3)
    return m

def lamp():
    m=Model('Lantern')
    b=m.part('Frame')
    b.loft((0,0,0),[(-.41,.4,.4),(.36,.491,.491),(.764,.282,.289)],MORTAR,8)
    b.pipe([(0,.445,0),(0,3.892,0)],[.189,.109],WOOD,8)
    for y in (.72,1.389,2.911,3.64):
        b.pipe([(0,y,0),(0,y+.162,0)],.221-y*.018,BRASS,8)
    b.pipe([(0,2.99,0),(0,3.587,.442),(0,3.671,.785)],.067,PEACOCK,8)
    b.beam((0,3.82,-.392),(0,3.82,1.09),.095,WOOD)
    b.pipe([(0,3.822,.801),(0,3.579,.801)],.057,BRASS,6)
    b.loft((0,3.579,.801),[(-.314,.487,.487),(-.236,.473,.477),(0,.121,.121)],PEACOCK,8,pi/8)
    for y in (2.503,3.24):
        b.pipe([(0,y,.801),(0,y+.082,.801)],.39,BRASS,8,pi/8)
    for j in range(4):
        x,z=cos(.25*pi+j*pi/2)*.347,.801+sin(.25*pi+j*pi/2)*.347
        b.pipe([(x,2.57,z),(x,3.23,z)],.036,COPPER,5)
    b.loft((0,2.536,.801),[(-.406,.013,.013),(-.117,.337,.337),(0,.352,.352)],VERDIGRIS,8)
    pane=m.part('Wick',(0,2.894,.801))
    pane.oval((0,2.894,.801),(.291,.397,.291),[AZURE,SEA,GLAZE],10,5)
    return m


def flacon(b,p,r,h,colour):
    b.loft(p,[(0,.87*r,r),(.12*h,r,r),(.56*h,r,r),(.71*h,.641*r,.63*r),
              (.78*h,.35*r,.35*r),(.94*h,.334*r,.334*r),(.972*h,.483*r,.483*r),
              (h,.49*r,.49*r)],colour,10)
    b.pipe([V(p)+Y*h*.57,V(p)+Y*h*.66],r*1.012,SUN,10)
    b.pipe([V(p)+Y*h,V(p)+Y*h*1.125],r*.29,COPPER,8)


def market():
    m=Model('BlueStall')
    b=m.part('Frame')
    for s in (-1,1):
        for d in (-1,1):
            b.block((1.523*s,.55,.461*d),(.119,1.18,.117),WOOD)
        b.block((1.621*s,1.516,-.577),(.172,3.11,.164),WOOD)
        b.beam((1.623*s,1.972,-.55),(1.623*s,2.567,.787),.097,OAK)
        b.beam((1.622*s,3.069,-.62),(1.622*s,2.552,.93),.079,WOOD)
        b.pipe([(1.621*s,3,-.578),(1.621*s,3.383,-.578)],[.112,.022],BRASS,8)
        b.beam((s*1.416,.231,-.56),(s*.383,1.097,-.579),.101,WOOD)
    for i in range(4):
        b.block((0,1.141,-.496+i*.329),(3.36,.137,.327),WOOD if i%2 else OAK)
    for i in range(14):
        x=-1.569+i*.24
        b.block((x,.643,.558),(.224,.901,.104),PLUM if i%2 else RUIN)
    b.block((0,.565,.598),(3.453,.184,.076),OAK)
    b.block((0,3.048,-.577),(3.653,.13,.111),WOOD)
    for i in range(12):
        x=(i-6)*.305
        dye=VERDIGRIS if i%2 else PEACOCK
        b.prism([(x,3.134,-.657),(x+.306,3.134,-.657),(x+.306,2.628,.955),(x,2.628,.955)],Y*.028,dye)
        b.prism([(x,2.627,.947),(x+.31,2.627,.945),(x+.153,2.365,.958)],Z*.022,dye)
        b.block((x+.152,2.567,.966),(.305,.033,.024),GOLD)
    for i in range(6):
        x=-1.354+i*.52
        p=(x,1.217,-.163)
        flacon(b,p,.141+.026*sin(i),.651+.095*cos(i*2),[SEA,GLAZE,AZURE][i%3])
        flacon(b,(x+.137,1.213,.26),.103,.348+.036*sin(i),[GLAZE,MAGMA,SEA][i%3])
    b.pipe([(-1.593,2.96,-.41),(1.591,2.96,-.41)],.038,BRASS,5)
    for i in range(7):
        x=(i-3)*.398
        y=2.118+.127*cos(i*1.63)
        b.pipe([(x,2.94,-.383),(x,y+.069,-.383)],.014,BRASS,5)
        gem(b,(x,y,-.352),.137,.232,.098,[SEA,GLAZE,AZURE,AQUA])
    return m


def ferry():
    m=Model('Skiff')
    b=m.part('Frame')
    # Planked ferry with a flat floor and a forked loop to tie up both ends.
    for d in (-1,1):
        stations=[(-3.17,.063,.563),(-2.39,.719,.177),(-1.239,.918,.013),
            (1.408,.99,.043),(2.49,.71,.241),(3.283,.072,.6)]
        for (z,w,y),(z2,w2,y2) in zip(stations,stations[1:]):
            for i in range(4):
                def spot(ofs,t):
                    zn,wn,yn=(z,w,y) if ofs==0 else (z2,w2,y2)
                    return V((wn*d*(.646+t*.103),yn-.257+t*.237,zn))
                b.prism([spot(0,i),spot(1,i),spot(1,i+.994),spot(0,i+.994)],X*.092*d,
                    (RUIN,OAK,WOOD,PEACOCK)[i])
            a,c=spot(0,4),spot(1,4)
            b.pipe([a,c],.067,SUN,6)
            b.pipe([a,a-Y*.69-X*.14*d],.072,WOOD,5)
        q=V((0,1.033,3.192*d))
        b.pipe([q-Y*.794,q+.187*Y,q+Y*.321-Z*.098*d],[.109,.133,.037],WOOD,8)
        b.ring(q+Y*.121+Z*.137*d,X,.105,.034,BRASS,9)
    b.block((0,-.116,0),(1.327,.153,4.632),WOOD)
    b.block((0,-.038,0),(1.125,.049,4.981),OAK)
    for z in (-1.677,.142,1.795): b.block((0,.532,z),(1.684,.105,.353),OAK)
    for i in range(5):b.ring((-.297,.618+.039*i,.148),Y,.178,.025,LIMESTONE,12)
    b.pipe([(.311,.58,-2.613),(.972,.83,.608),(.828,.617,2.717)],.043,WOOD,8)
    b.block((.861,.643,2.635),(.241,.067,1.052),PEACOCK,-.068)
    b.pipe([(0,.512,-1.691),(0,1.816,-1.691)],[.078,.049],WOOD,8)
    b.pipe([(0,1.731,-1.696),(0,1.946,-1.691)],.066,GOLD,8)
    for i in range(3):
        b.prism([(0,1.744-i*.161,-1.689),(0,1.588-i*.161,-1.689),
                 (0,1.629-i*.14,-2.738),(0,1.841-i*.14,-2.713)],X*.03,
            PEACOCK if i!=1 else SUN)
    return m


def loft():
    # Ada's observation balcony sits just behind her in the title view.
    m=Model('Loft')
    b=m.part('Frame')
    for k in range(-8,9):
        x=k*.47
        b.block((x,-.153,.014),(.456,.172,2.192),OAK if k%3 else WOOD)
        b.pipe([(x,.067,.864),(x,.936,.864)],
            [.068+.01*(k%2),.052],WOOD,8)
        b.pipe([(x,.718,.864),(x,.842,.864)],.078,COPPER,8)
        if k%2==0:
            b.pipe([(x,.881,.866),(x,1.06,.866),(x,1.171,.866)],
                   [.095,.128,.081],WOOD,8)
            b.oval((x,1.186,.866),(.087,.071,.089),BRASS,8,4)
    for y,w,c in ((.108,.198,WOOD),(.163,.029,SUN),(.916,.128,WOOD),(.983,.044,WHEAT)):
        b.block((0,y,.86),(7.779,w,w+.115),c)
    for j in range(-7,8):
        x=j*.47-.235
        b.pipe([(x-.235,.75,.874),(x+.235,.181,.874)],.044,COPPER,6)
        b.pipe([(x+.235,.75,.874),(x-.235,.181,.874)],.044,WOOD,6)
    return m


def works():
    yield house()
    yield mirror()
    yield pump()
    yield brooch()
    yield lamp()
    yield market()
    yield ferry()
    yield loft()
