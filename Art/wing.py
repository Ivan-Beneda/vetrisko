"""Mila's survey wing and the three banners of the crossing."""
from forge import *

LACQUER='b32225'
CANVAS='ffd99a'
CHAR='342433'
JADE='1a7174'
CLOTH='e85f24'
SEA='11435b'

def glider():
    m=Model('Survey')
    b=m.part('Keel')
    b.pipe([(0,2.127,-.996),(0,2.246,.58),(0,2.167,1.34)],
           [.042,.09,.028],WOOD,8,ref=Y)
    b.pipe([(-.568,1.587,.225),(.568,1.587,.225)],.032,BRASS,8)
    for s in (-1,1):
        b.pipe([(s*.254,1.588,.224),(s*.435,1.588,.224)],.041,LEATHER,8)
        b.pipe([(s*.477,1.59,.224),(s*.063,2.259,.363)],.024,COPPER,7)
        b.pipe([(s*.177,.956,-.133),(s*.22,1.172,-.307),(s*.084,2.181,-.147)],
               [.022,.018,.018],OAK,5)
        b.pipe([(s*.188,1.317,-.176),(s*.072,2.178,-.713)],.013,BRASS,5)
        b.pipe([(s*.76,2.251,.784),(s*.109,2.758,.113),(s*1.776,2.443,-.656)],
               .011,CREAM,5)
    b.pipe([(0,2.134,.136),(0,2.758,.126)],.032,BRASS,6)
    b.oval((0,2.749,.119),(.073,.104,.073),GOLD,7,4)
    b.oval((0,2.167,1.31),(.122,.091,.146),COPPER,7,3)
    b.pipe([(0,2.145,-.977),(0,2.209,-1.827)],.031,BRASS,6)
    for s in (-1,1):
        b.prism([(0,2.193,-1.07),(s*.363,2.177,-1.848),
                 (s*.079,2.195,-1.68),(0,2.205,-1.746)],(0,.026,0),SEA)
    # A pair of independently flexible battens, segmented canvas, double
    # vermilion stripe and stitched compass diamonds facing the chase camera.
    for s,side in ((-1,'L'),(1,'R')):
        w=m.part('Wing'+side,(s*.016,2.215,.12))
        def at(x,t,rise=0):
            nose=1.293-1.865*x-.231*x*x
            tail=-.837-.597*x-.341*x*x
            y=2.153+x*.21+.133*sin(t*pi)+.052*sin(x*pi)+.113*(1-t)
            return V((s*x*2.424,y+rise,nose*(1-t)+tail*t))
        cells=(0,.104,.238,.443,.674,.752,.856,.957,1)
        ink=(LACQUER,CLOTH,CANVAS,CANVAS,LACQUER,GOLD,JADE,SEA)
        for k in range(len(ink)):
            lo,hi=cells[k],cells[k+1]
            for j in range(5):
                a=j/5
                d=(j+1)/5
                dye=SEA if j==0 else LACQUER if j==4 and k<4 else ink[k]
                w.prism([at(lo,a),at(hi,a),at(hi,d),at(lo,d)],(0,.017,0),dye)
            w.pipe([at(hi,j/5,.019) for j in range(6)],.012 if k<6 else .019,
                   OAK if k in (0,3,7) else BRASS,5,ref=X)
        for t in (0,1):
            w.pipe([at(x,t,.014) for x in cells],.028 if t==0 else .024,
                   WOOD if t==0 else LEATHER,7,ref=Y)
        for band,dye,dx,dy in [(0,SEA,.166,.218),(1,GOLD,.094,.146),(2,LACQUER,.045,.112)]:
            center=.507
            height=.057+band*.013
            pts=[at(.454-dx,center,height),at(.454,center-dy,height),
                 at(.454+dx,center,height),at(.454,center+dy,height)]
            w.prism(pts,(0,.008,0),dye)
        for k in range(8):
            x=.122+k*.069
            w.pipe([at(x,.76,.045),at(x+.029,.709,.054)],.01,IVORY,5)
        w.pipe([at(.959,.99),(s*2.342,2.339,-1.746)],.027,GOLD,6)
        streamer=m.part('Ribbon'+side,(s*2.372,2.371,-1.663))
        for j in range(2):
            x=.054*(1-2*j)
            y=-.049*j
            z=1+j*.21
            streamer.pipe([streamer.center,streamer.center+V((x,y,-.354)),
                          streamer.center+V((x*2,y+.053,-.836*z)),
                          streamer.center+V((x*2.4,y-.031,-1.272*z))],
                          [(.023,.014),(.051,.017),(.036,.012),(.007,.005)],
                          GOLD if j else LACQUER,4,ref=X)
    return m

def knot():
    m=Model('AirKnot')
    b=m.part('Frame')
    # The lower arc is open. The spools are large enough to read from the pass.
    def pos(t,r=1):
        return V((sin(t)*5.23*r,cos(t)*4.12*r,0))
    for j in range(-9,9):
        a=j*pi/14
        c=(j+1)*pi/14
        hue=GOLD if j in (-1,0) else CANVAS if j%2==0 else LACQUER
        b.pipe([pos(a),pos(c)],.135,hue,8,ref=Z)
        b.pipe([pos(a,1.074),pos(c,1.074)],.043,JADE,6,ref=Z)
        b.pipe([pos(a,.976),pos(a,1.085)],.056,BRASS,6,ref=Z)
        if j%2==0:
            b.prism([pos(a,1.081),pos(c,1.081),pos((a+c)*.5,1.23)],(0,0,.074),hue)
    for s in (-1,1):
        a=pos(s*9*pi/14)
        b.pipe([a,a-Y*.684],.077,BRASS)
        b.loft(a,[(-1.145,.348,.348),(-1.017,.288,.288),(-.742,.23,.23),(-.533,.039,.039)],BRASS,8)
        b.oval(a-Y*1.232,(.121,.122,.121),CREAM,7,3)
        f=m.part('Tail'+('R' if s>0 else 'L'),pos(s*pi/2))
        for j in range(2):
            start=f.center+X*(.158*s*j)
            f.pipe([start,start+V((s*.44,-.516,1)),start+V((s*.425,-.43-j*.42,2.17)),
                     start+V((s*.73,-1.17-j*.38,3.54))],
                   [(.061,.154),(.062,.131),(.037,.129),(.016,.017)],CREAM if j else LACQUER,5,ref=X)
    disk=V((0,4.217,-.196))
    b.pipe([disk-Z*.087,disk+Z*.087],.536,SEA,12)
    b.ring(disk-Z*.096,Z,.53,.056,GOLD,16)
    b.prism([disk+V((-.318,.028,-.136)),disk+V((0,.429,-.136)),
             disk+V((.318,.028,-.136)),disk+V((0,-.416,-.136))],(0,0,-.044),GOLD)
    return m

def mast():
    m=Model('AirPost')
    b=m.part('Frame')
    b.loft((0,0,0),[(-.41,.551,.551),(.129,.437,.437),(.316,.354,.354)],SLATE,8)
    b.pipe([(0,.185,0),(0,3.571,0)],[.174,.084],WOOD,8)
    for y in (.478,1.78,2.227,3.22):
        b.pipe([(0,y,0),(0,y+.142,0)],.163 if y<2 else .136,BRASS,8)
    b.oval((0,3.577,0),(.173,.193,.173),GOLD,8,4)
    b.pipe([(-1.067,2.296,0),(1.067,2.296,0)],.077,OAK,7)
    for s in (-1,1):
        b.pipe([(s*.057,1.824,0),(s*.733,2.255,0)],.051,LEATHER,6)
        b.pipe([(s*.873,2.29,0),(s*.873,1.896,0)],.017,BRASS,5)
        b.loft((s*.873,1.688,0),[(0,.149,.149),(.104,.091,.091),(.216,.04,.04)],BRASS,8)
    for s in (-1,1):
        p=V((0,2.398,.062))
        b.prism([p,p+V((s*.847,.436,0)),p+V((s*.462,0,0)),
                 p+V((s*.324,.037,0)),p+V((s*.136,-.135,0))],(0,0,.082),GOLD)
    wind=m.part('Stream',(0,3.271,0))
    q=wind.center
    for j in range(5):
        h=.182-j*.018
        a=q+V((.22+j*.241,-.056*j,0))
        c=a+V((.242,-.056,0))
        wind.pipe([a,c],[h,h-.018],LACQUER if j%2==0 else CREAM,9,ref=Y)
    wind.pipe([q,q+X*.296],.024,BRASS)
    return m

def errands():
    m=Model('Charter')
    b=m.part('Frame')
    # The charter is fixed to the back axle of the village cart.
    for s in (-1,1):
        b.pipe([(s*.667,.85,-.978),(s*.694,3.151,-.966)],.056,WOOD,6)
        b.oval((s*.69,3.183,-.966),(.11,.132,.11),BRASS,7,3)
    b.pipe([(-.837,3.037,-.966),(.837,3.037,-.966)],.059,OAK,7)
    for k,key in enumerate(('Hearth','March','Free')):
        part=m.part(key)
        color=(JADE,LACQUER,SEA)[k]
        part.block((0,2.52,-.96),(1.239,.937,.057),color)
        for s in (-1,1):
            part.block((s*.55,2.52,-.96),(.032,.93,.068),BRASS)
            part.prism([(s*.622,2.06,-.992),(s*.31,1.772,-.992),
                        (0,2.06,-.992)],(0,0,.057),color)
            part.pipe([(s*.401,2.93,-.963),(s*.401,3.08,-.963)],.046,LEATHER)
            # Wheat for the first route, flame for the second, twin arches for the last.
            z=-.96+s*.05
            if k==0:
                part.pipe([(0,2.169,z),(0,2.812,z)],.013,BRASS,5)
                for side in (-1,1):
                    for j in range(3):
                        x=side*.178
                        y=2.254+j*.156
                        part.prism([(0,y,z),(x*.763,y+.071,z),(x,y+.19,z),(x*.36,y+.143,z)],
                                   (0,0,s*.021),CANVAS)
            elif k==1:
                part.prism([(-.277,2.382,z),(-.113,2.532,z),(-.094,2.867,z),(.207,2.564,z),
                            (.281,2.388,z),(.092,2.214,z),(-.112,2.214,z)],(0,0,s*.023),GOLD)
                part.prism([(-.084,2.321,z+s*.032),(.058,2.594,z+s*.032),
                            (.116,2.261,z+s*.032)],(0,0,s*.023),LACQUER)
            else:
                for side in (-1,1):
                    x=.177*side
                    part.pipe([(x-.174,2.322,z),(x-.174,2.51,z),(x,2.641,z),
                               (x+.174,2.51,z),(x+.174,2.322,z)],.038,CANVAS,5,ref=Z)
                part.pipe([(-.418,2.274,z),(.418,2.274,z)],.024,GLASS)
    return m

def airborne():
    yield glider()
    yield knot()
    yield mast()
    yield errands()
