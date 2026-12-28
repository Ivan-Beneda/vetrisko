"""Architecture and props of the wind valley. The road approaches each door from +Z."""
from forge import *
from joinery import joinery, millwalk

LIME='e9c791'
PLASTER='ffe6b7'
STONE='727384'
PEBBLE='adb0a5'
ROOF='344f69'
TILE='963e30'
SOIL='573438'
CLOTH='c64031'
DARK='392534'

def window(b,x,y,z,w=1):
    b.block((x,y,z),(1.05*w,1.26,.105),DARK)
    b.block((x,y,z+.065),(.85*w,1.09,.088),'ffb858')
    b.block((x,y,z+.148),(.077,1.148,.067),WOOD)
    b.block((x,y+.137,z+.148),(.88*w,.067,.067),WOOD)
    b.block((x,y-.644,z+.144),(1.23*w,.117,.4),OAK)
    for s in (-1,1):
        for j in range(3):
            b.block((x+s*(.547+.084*j)*w,y,z+.078),(.078*w,1.146,.116),SAGE)
        for h in (-.43,.43):
            b.block((x+s*.627*w,y+h,z+.144),(.264*w,.06,.062),DEEP)

def door(b,x,z):
    b.block((x,1.158,z),(1.549,2.38,.22),DARK)
    for j in range(7):
        b.block((x-.552+j*.184,1.113,z+.124),(.169,2.146,.084),OAK)
    for y in (.51,1.787): b.block((x,y,z+.184),(1.317,.123,.064),WOOD)
    for y in (.529,1.796):
        for sx in (-.506,.506): b.oval((x+sx,y,z+.214),(.036,.036,.034),BRASS,5,3)
    b.oval((x+.396,1.165,z+.279),(.092,.092,.087),BRASS,6,3)
    b.block((x,.074,z+.328),(2.066,.15,.65),PEBBLE)
    b.block((x,2.391,z+.074),(1.78,.178,.376),WOOD)

def house(name):
    m=Model(name)
    b=m.part('Frame')
    shop=name=='Shop'
    home=name=='House'
    w,d,h=(2.84,2.28,3.98) if home else (2.37,1.946,2.911) if shop else (2.55,2.05,3.22)
    ridge=h+2.18
    coat=PLASTER if home else LIME if shop else 'df955b'
    roof=TILE if home else ROOF if shop else '35595e'
    b.block((0,-.224,0),(w*2+.24,1.535,d*2+.24),STONE)
    b.block((0,h*.5,0),(w*2,h,d*2),coat)
    b.prism([(-w,h,-d),(w,h,-d),(0,ridge,-d)],(0,0,d*2),coat)
    for s in (-1,1):
        for t in (-1,1):
            b.block((s*w,h*.5,t*d),(.245,h+.055,.228),WOOD)
            b.beam((s*(w-.892),h,t*(d+.044)),(s*w,h-.96,t*(d+.044)),.146,WOOD)
            b.block((s*1.058,h*.5,t*d),(.135,h,.139),WOOD)
            b.beam((s*(w+.359),h-.344,t*(d+.486)),(0,ridge+.078,t*(d+.486)),.163,OAK)
        b.block((0,h-.097,s*d),(2*w+.098,.195,.214),WOOD)
        b.block((0,.591,s*d),(2*w+.154,.11,.182),OAK)
        b.block((0,h+.904,s*d),(.144,2.071,.177),CHESTNUT)
        b.block((s*w,h*.5,0),(.227,h,.181),WOOD)
        b.block((s*w,h-.091,0),(.267,.188,d*2+.093),WOOD)
        b.block((s*(w+.03),1.58,.722),(.087,1.429,1.372),DARK)
        b.block((s*(w+.076),1.58,.722),(.074,1.25,1.212),LIGHT)
        b.block((s*(w+.129),1.58,.722),(.077,1.279,.127),WOOD)
        b.block((s*(w+.132),1.58,.722),(.077,.127,1.242),WOOD)
        e=w+.403
        z=d+.444
        b.prism([(0,ridge,-z),(s*e,h-.344,-z),(s*e,h-.344,z),(0,ridge,z)],(0,.204,0),roof)
        for j in range(7):
            t=(j+.038)/7
            y=(ridge+.213)*(1-t)+(h-.124)*t
            b.block((s*e*t,y,0),(.107,.102,z*2+.043),'ac5237' if home else '3b6170')
        b.block((s*e,h-.224,0),(.173,.238,z*2+.313),WOOD)
        if not shop: window(b,s*(w+1.052)*.5,1.696,d+.049,.946 if home else .85)
    b.block((0,ridge+.163,0),(.256,.221,d*2+1.42),WOOD)
    b.block((w*.574,h+.778,-d*.322),(.607,3.14,.696),STONE)
    b.block((w*.574,h+2.358,-d*.322),(.744,.249,.833),PEBBLE)
    b.block((w*.574,h+2.506,-d*.322),(.494,.149,.573),INK)
    joinery(b,name,w,d,h)
    if home:
        b.pipe([(0,h+.869,d),(0,h+.869,d+.118)],.399,DARK,10)
        b.pipe([(0,h+.869,d+.115),(0,h+.869,d+.134)],.306,LIGHT,10)
        for t in (-1,1):
            b.beam((-.22,h+.869+t*.221,d+.151),(.22,h+.869-t*.221,d+.151),.038,OAK)
    if shop:
        b.block((0,1.61,d+.012),(3.636,1.658,.128),CHESTNUT)
        b.block((0,.78,d+.41),(4.333,.198,.91),OAK)
        for i in range(-4,5):
            color='fff3c9' if i%2 else CLOTH
            x=i*.49
            b.prism([(x-.244,2.734,d),(x+.244,2.734,d),(x+.244,2.374,d+1.5),(x-.244,2.374,d+1.5)],
                    (0,.049,0),color)
            b.prism([(x-.243,2.387,d+1.498),(x+.243,2.387,d+1.498),(x,2.088,d+1.498)],(0,0,.056),color)
            b.oval((x,1,d+.426),(.173,.156,.186),[RED,GOLD,SAGE][i%3],7,4)
        for s in (-1,1): b.block((2.112*s,1.19,d+1.419),(.12,2.39,.12),WOOD)
    else:
        door(b,0,d+.076)
    return m

def windmill():
    m=Model('Mill')
    b=m.part('Frame')
    b.loft((0,0,0),[(-1,3.41,3.41),(.838,3.41,3.41),(.994,3.295,3.295)],STONE,14,pi/14)
    b.loft((0,0,0),[(.962,3.269,3.269),(6.356,2.344,2.344),(8.319,2.357,2.357)],PLASTER,14,pi/14)
    for i in range(14):
        yaw=i*TAU/14+pi/14
        r=V((sin(yaw),0,cos(yaw)))
        b.beam(r*3.271+Y*.954,r*2.351+Y*6.429,.088,OAK)
        b.beam(r*2.351+Y*6.429,r*2.389+Y*8.351,.09,LEATHER)
        if i%2==1:
            b.block(r*2.455+Y*5.451,(.702,1.253,.183),DARK,yaw)
            b.block(r*2.557+Y*5.451,(.485,1.073,.117),LIGHT,yaw)
    for y,r,t,c in [(2.873,3.11,.16,OAK),(6.217,2.842,.233,WOOD),(7.996,2.476,.255,OAK),
                    (8.245,2.941,.256,WOOD)]:
        b.loft((0,y,0),[(0,r,r),(t,r,r)],c,14,pi/14)
    b.loft((0,8.448,0),[(0,3.18,3.18),(1.289,2.163,2.163),
                         (2.393,.682,.682),(2.956,.056,.056)],[TILE,'a74b37','bb6041'],14)
    b.pipe([(0,11.331,0),(0,12.493,0)],.088,BRASS)
    b.prism([(0,12.413,0),(1.886,12.408,.076),(1.124,12.056,.035),(1.757,11.752,.071),(0,11.77,0)],(0,0,.086),RED)
    door(b,0,3.224)
    b.pipe([(0,7.296,1.92),(0,7.296,3.682)],.36,WOOD,12)
    millwalk(b)
    sail=m.part('Axle',(0,7.296,3.516))
    p=sail.center
    sail.pipe([p-Z*.21,p+Z*.348],.497,INK,12)
    sail.pipe([p+Z*.337,p+Z*.518],.341,BRASS,10)
    for i in range(4):
        t=i*pi/2
        a=X*cos(t)+Y*sin(t)
        d=X*(-sin(t))+Y*cos(t)
        sail.pipe([p+a*.34,p+a*6.274],[.163,.098],OAK,8)
        f=p+Z*.02
        sail.prism([f+a*1.75,f+a*6.1,f+a*6.1+d*1.189,f+a*1.895+d*.735],(0,0,.047),CREAM)
        sail.prism([f+a*5.553+Z*.047,f+a*6.084+Z*.047,f+a*6.084+Z*.047+d*1.181,
                         f+a*5.553+Z*.047+d*1.135],(0,0,.026),RED)
        sail.beam(f+a*1.796+d*.739,f+a*6.12+d*1.191,.066,WOOD)
        for j in range(7):
            length=1.838+j*.708
            sail.beam(p+a*length+Z*.124,p+a*length+Z*.124+d*(.811+.077*j),.054,WOOD)
    return m

def tower():
    m=Model('Tower')
    b=m.part('Frame')
    b.loft((0,0,0),[(-2,6.51,6.51),(1.88,6.44,6.44),(3.68,5.25,5.25),
                    (12,4.87,4.87),(15,3.91,3.91),(17,4.44,4.44)],SLATE,12,pi/12)
    for y,r,c in ((1.38,6.66,STONE),(3.38,5.886,BRASS),(8.9,5.318,EDGE),(13.461,5.18,BRASS),
                  (15.98,5.112,INK),(16.65,5.323,BRASS)):
        b.loft((0,y,0),[(0,r,r),(.418,r,r)],c,12,pi/12)
    for i in range(12):
        t=i*TAU/12+pi/12
        r=X*sin(t)+Z*cos(t)
        b.pipe([r*6.552-Y,r*5.387+Y*3.67,r*4.881+Y*11.936,r*4.173+Y*15.598],
               [.328,.315,.38,.212],COPPER,8)
        b.block(r*4.95+Y*7.04,(.411,2.474,.445),MINT,t)
        b.pipe([r*4.653+Y*16.507,r*4.535+Y*19.56,r*3.232+Y*21.62,r*3.381+Y*24.652],
               [.452,.366,.197,.025],BRASS,7)
        b.oval(r*3.224+Y*21.59,(.248,.248,.251),MINT,6,4)
    for s in (-1,1):
        b.block((s*1.676,2.667,6.056),(.411,5.592,.88),OAK)
        b.beam((s*1.669,5.391,6.056),(0,6.851,6.056),.369,BRASS)
    b.block((0,2.671,6.242),(3.024,5.462,.413),INK)
    for j in range(4):
        b.block((0,.162+j*.297,7.25-j*.28),(4.14,.322,1.581),EDGE)
    heart=m.part('Crown',(0,19.73,0))
    heart.ring(heart.center,Z,3.204,.233,BRASS,18)
    heart.ring(heart.center,X,2.416,.164,COPPER,18)
    heart.loft(heart.center,[(-2.427,.024,.024),(-.369,1.195,1.195),(.388,1.195,1.195),(2.427,.024,.024)],
                [MINT,'3da8b7',GLASS],7)
    for i in range(8):
        r=X*sin(i*pi/4)+Y*cos(i*pi/4)
        heart.oval(heart.center+r*3.207,(.311,.313,.352),MINT,6,3)
    return m

def bridge():
    m=Model('Bridge')
    b=m.part('Frame')
    for s in (-1,1):
        b.block((s*4.551,-.572,0),(.755,.82,17.92),WOOD)
        b.block((s*4.917,1.22,0),(.191,.18,17.124),OAK)
        b.block((s*4.917,.694,0),(.128,.148,17.124),LEATHER)
        for j in range(9):
            b.block((s*4.926,.492,-8.351+j*2.086),(.316,2.173,.294),WOOD)
            b.block((s*4.926,1.497,-8.351+j*2.086),(.341,.121,.317),BRASS)
        for j in range(4):
            b.beam((s*4.564,-.799,-8.26+j*4.144),(s*4.564,-2.564,-6.174+j*4.144),.198,WOOD)
            b.beam((s*4.564,-2.564,-6.174+j*4.144),(s*4.564,-.799,-4.119+j*4.144),.198,WOOD)
    for i in range(35):
        b.block((0,-.127,-8.399+i*.494),(9.923,.247,.484),['966245','ad7849','955638'][i%3])
    return m

def marker(name):
    m=Model(name)
    b=m.part('Stone')
    if name=='Waystone':
        b.loft((0,0,0),[(-.453,.757,.757),(.165,.747,.747),(.266,.577,.577)],SLATE,8)
        b.loft((0,.236,0),[(0,.396,.396),(1.139,.28,.28),(1.414,.102,.103)],EDGE,6)
        for i in range(4):
            r=V((sin(i*pi/2),0,cos(i*pi/2)))
            b.pipe([r*.451+Y*.15,r*.236+Y*1.267],[.125,.065],BRASS,5)
        top=m.part('Gem',(0,1.754,0))
        top.ring(top.center,Z,.534,.043,BRASS)
        top.loft(top.center,[(-.437,.012,.012),(-.032,.225,.225),(.046,.22,.22),(.435,.012,.012)],MINT,5)
    elif name=='Column':
        b.loft((0,0,0),[(-1,1.45,1.45),(.238,1.43,1.43),(.831,.997,.997),
            (3.57,.82,.82),(4.36,1.133,1.133),(4.774,1.134,1.134)],SLATE,7)
        for h,r in ((.233,1.454),(.9,1.11),(3.77,1.091),(4.711,1.213)):
            b.loft((0,h,0),[(0,r,r),(.186,r,r)],BRASS,7)
        b.loft((0,4.885,0),[(0,1.112,1.112),(1.228,.003,.003)],ROOF,7)
    elif name=='Coffer':
        b.block((0,.352,0),(1.141,.694,.812),OAK)
        b.block((0,.699,0),(1.168,.086,.838),WOOD)
        b.pipe([(-.577,.706,0),(.577,.706,0)],[(.414,.34)]*2,WOOD,8,ref=Z)
        for s in (-1,1):
            b.block((s*.398,.337,0),(.101,.708,.85),BRASS)
            b.pipe([(s*.398-.055,.706,0),(s*.398+.055,.706,0)],[(.439,.368)]*2,BRASS,8,ref=Z)
        b.block((0,.616,.435),(.189,.239,.062),GOLD)
        b.oval((0,.645,.477),(.036,.049,.021),INK,6,3)
    elif name=='Letter':
        b.block((0,.649,0),(.117,1.542,.112),WOOD)
        b.block((0,1.28,0),(.921,.64,.121),OAK)
        b.block((0,1.278,.071),(.666,.453,.062),CREAM)
        for s in (-1,1): b.beam((s*.31,1.497,.114),(0,1.249,.114),.015,OAK)
        b.oval((0,1.256,.112),(.079,.081,.025),RED,7,3)
    elif name=='Vane':
        b.block((0,.726,0),(1.096,1.524,.547),WOOD)
        b.block((0,1.427,0),(1.262,.236,.672),OAK)
        b.ring((0,1.755,0),Z,.618,.074,BRASS)
        for j in range(3):
            t=j*TAU/3
            b.pipe([(0,1.755,0),(.414*sin(t),1.755+.414*cos(t),0)],[.081,.183],MINT,6)
    return m

def chimes():
    m=Model('Bells')
    b=m.part('Frame')
    for s in (-1,1):
        b.block((s*2.717,1.749,0),(.345,4.576,.366),WOOD)
        b.beam((s*2.715,2.518,0),(s*1.544,3.723,0),.166,OAK)
        b.block((s*2.717,3.849,0),(.455,.447,.521),BRASS)
    b.block((0,3.678,0),(6.427,.287,.396),OAK)
    for i in range(4):
        p=(i-1.5)*1.184
        bell=m.part('Bell'+str(i),(p,3.512,0))
        bell.pipe([(p,3.58,0),(p,2.81,0)],.056,LEATHER)
        bell.loft((p,2.11+i*.131,0),[(-.419,.533,.533),(-.281,.407,.407),
             (.408,.251,.251),(.498,.14,.14)],[BRASS,'cd8048',GOLD],9)
        bell.oval((p,1.665+i*.131,0),(.155,.155,.155),INK,6,4)
    return m

def landscape():
    for name in ('House','Hut','Shop'): yield house(name)
    yield windmill()
    yield tower()
    yield bridge()
    for name in ('Waystone','Column','Coffer','Letter','Vane'): yield marker(name)
    yield chimes()
