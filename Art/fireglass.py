"""Hand-shaped segmented guardian of the old glassworks. Y up, nose along +Z."""
from forge import *

# One mineral palette carries through the creature, the pipes and the clasp.
ONYX='171936'
HAZE='363855'
INKBLUE='24254a'
PURPLE='54385b'
MAGMA='fd642b'
LAVA='c9341e'
SUN='ffd871'
HEAT='ffedba'
GLAZE='117c87'
SEA='22b2ad'
AZURE='56e5d1'
AQUA='cefff4'
CHALK='dfad7a'
CINNABAR='a62f28'


def gem(b,p,dx,dy,dz,color,edge=BRASS):
    p=V(p)
    corners=(p+Y*dy,p+X*dx,p-Y*dy,p-X*dx)
    b.prism(corners,Z*dz*.43,edge)
    b.solid([p+(q-p)*.846+Z*(dz*.447) for q in corners]+[p+Z*dz],
            [(i,4,(i+1)%4) for i in range(4)],color)


def snout(m):
    # A low, broad snout. The bright line at the lip remains visible when
    # looking down the sight from the far side of the court.
    b=m.part('Head',(0,1.04,.66))
    b.pipe([(0,1.087,.54),(0,1.193,.937),(0,1.248,1.25),(0,1.204,1.594),
            (0,1.109,1.83),(0,1.084,1.92)],
           [(.479,.394),(.816,.465),(.889,.45),(.755,.347),(.482,.222),(.263,.16)],
           [ONYX,INKBLUE,HAZE,INKBLUE,ONYX],16,ref=X)
    b.pipe([(0,.963,.717),(0,.959,1.195),(0,.963,1.58),(0,.962,1.847),(0,.982,1.93)],
           [(.51,.119),(.789,.11),(.659,.098),(.384,.092),(.213,.074)],LAVA,14,ref=X)
    b.pipe([(0,.986,.654),(0,.979,1.235),(0,.993,1.688),(0,1.016,1.92)],
        [(.497,.106),(.753,.066),(.539,.062),(.127,.042)],HEAT,10,ref=X)
    b.loft((0,1.561,1.095),[(0,.47,.398),(.092,.405,.343),(.128,.16,.17,.0,.08)],BRASS,8)
    b.loft((0,1.644,1.093),[(0,.3,.296),(.089,.138,.192),(.115,.073,.102)],
           [SEA,GLAZE,AZURE,AQUA],8)
    for k,s in ((-1,'L'),(1,'R')):
        brow=(.545*k,1.384,1.521)
        b.oval(brow,(.273,.218,.221),INKBLUE,13,6)
        b.oval((.579*k,1.365,1.589),(.214,.173,.169),COPPER,13,6)
        pupil=V((.583*k,1.396,1.596))
        eye=m.part('Eye'+s,pupil)
        eye.oval(pupil,(.186,.15,.167),SUN,13,6)
        eye.oval(pupil+V((.064*k,.012,.124)),(.11,.116,.063),MAGMA,11,5)
        eye.oval(pupil+V((.073*k,.007,.176)),(.036,.103,.024),ONYX,9,5)
        eye.oval(pupil+V((.109*k,.066,.19)),(.024,.024,.021),AQUA,7,3)
        b.pipe([(.28*k,1.42,1.687),(.419*k,1.536,1.553),(.703*k,1.591,1.333),
                (.834*k,1.548,1.058),(.934*k,1.408,.773)],
                [.036,.079,.12,.135,.008],BRASS,6)
        b.pipe([(.349*k,1.385,1.619),(.523*k,1.492,1.433),(.834*k,1.546,1.17),(.985*k,1.43,.702)],
              [.044,.114,.123,.012],[SEA,GLAZE,AZURE],6)
        b.oval((.221*k,1.269,1.824),(.076,.031,.042),ONYX,7)
        for j in range(3):
            off=V((k*(.148+.158*j),1.585-.042*j,1.432-.026*j))
            b.oval(off,(.049,.029,.032),BRASS,8,4)
        for j in range(4):
            q=V((k*(.109+.113*j),1.073+.057*j,1.925-.063*j))
            b.oval(q,(.041,.033,.02),MAGMA,7,3)
        b.pipe([(.142*k,1.246,1.866),(.236*k,1.31,1.769),(.34*k,1.286,1.742)],[.01,.023,.01],BRASS,5)
        b.pipe([(.216*k,1.026,1.911),(.542*k,1.031,1.798),(.8*k,1.054,1.501),
                (.899*k,1.098,1.19),(.806*k,1.168,.912)],[.019,.043,.039,.034,.028],SUN,5)
        for j in range(4):
            q=V(((.845-.048*j)*k,1.18,.896+.213*j))
            r=.083-.014*j
            b.oval(q,(r,r*.75,r*.79),MAGMA,6,3)
        fin=m.part('Fan'+s,(.684*k,1.252,1.02))
        for i in range(4):
            hinge=V((.688*k,1.014+.127*i,1.186-.104*i))
            edge=V((k*(1.363-.058*i),.798+.337*i,.532-.137*i))
            ridge=(hinge+edge)*.5+V((k*.114,.092,.032))
            fin.pipe([hinge,ridge,edge],[.076,(.14,.073),.006],[CINNABAR,MAGMA,LAVA],7,ref=Y)
            fin.pipe([hinge+Y*.036,ridge+Y*.128,edge],[.027,.031,.004],SUN,5)
            if i>0:
                fin.prism([prior,hinge,ridge,edge],Z*.026,CINNABAR)
            prior=edge
    jaw=m.part('Jaw',(0,.929,.718))
    jaw.pipe([(0,.889,.61),(0,.763,1.127),(0,.796,1.54),(0,.858,1.846)],
           [(.476,.39),(.721,.212),(.643,.17),(.28,.071)],[INKBLUE,PURPLE,ONYX],14,ref=X)
    jaw.pipe([(0,.925,.821),(0,.944,1.295),(0,.964,1.609),(0,.974,1.866)],
           [(.578,.066),(.712,.052),(.511,.041),(.18,.021)],MAGMA,12,ref=X)
    for k in (-1,1):
        for i in range(5):
            phi=.27*i+.19
            x=.713*k*sin(phi)
            z=1.179+.656*cos(phi)
            jaw.pipe([(x,.882,z),(x*.95,.967+(i%2)*.072,z-.044)],[.068,.006],HEAT,6)
        jaw.pipe([(.164*k,.862,1.786),(.46*k,.708,1.576),(.696*k,.727,1.227),(.553*k,.6,.837)],
                 [.037,.061,.071,.016],BRASS,6)


def body(m):
    b=m.part('Chest',(0,.771,0))
    spine=[(-1.697,.68,.283,.317),(-1.384,.754,.599,.477),(-1.15,.783,.782,.582),
        (-.563,.81,.875,.643),(-.093,.846,.915,.703),(.273,.872,.905,.68),
        (.702,.933,.768,.594),(.974,1,.46,.452)]
    b.pipe([(0,y,z) for z,y,_,_ in spine],[(rx,ry) for _,_,rx,ry in spine],
        [HAZE,INKBLUE,ONYX,PURPLE,ONYX],16,ref=X)
    for i in range(5):
        z=-1.24+.402*i
        b.pipe([(0,.719,z),(0,.719,z+.18),(0,.719,z+.326)],
            [(.62,.44),(.772,.603),(.668,.517)],COPPER,12,ref=X)
    for k in (-1,1):
        b.pipe([(.3*k,.748,-1.62),(.782*k,.88,-1.041),(.904*k,.846,-.36),(.946*k,.896,.116),
                (.822*k,.939,.46),(.65*k,1,.814)],[.06,.08,.105,.112,.094,.044],LAVA,8,ref=Y)
        for j in range(8):
            z=-1.15+.246*j
            b.oval((k*(.942-.168*z*z),.846+.08*z,z),(.066,.06,.076),SUN,6,3)
    # Each petal pivots around a bronze socket, opening the glowing inner
    # vein on the corresponding section of the spine.
    for i,z in enumerate([.445,-.138,-.725]):
        y=1.02-.071*i
        radius=1-.056*i
        inner=m.part('Vein'+str(i),(0,y,z))
        inner.loft((0,y,z),[(0,.56,.27),(.462,.467,.24),(.611,.284,.225),(.803,.001,.001)],
            [MAGMA,SUN,LAVA,MAGMA],10)
        for side,s in ((-1,'L'),(1,'R')):
            hinge=V((side*radius*.93,y,z))
            rib=m.part('Rib'+str(i)+s,hinge)
            outer=V((side*radius*.97,y+.233,z-.055))
            shoulder=V((side*radius*.709,y+.705,z-.125))
            crown=V((side*.198,y+.827,z-.13))
            tip=V((side*.039,y+1.092,z-.25))
            rib.pipe([hinge-Y*.126,outer,shoulder,crown,tip],
                [(.216,.113),(.346,.157),(.322,.11),(.257,.143),.012],
                [INKBLUE,GLAZE,SEA,GLAZE,HAZE],9,ref=Z)
            for d in (-1,1):
                rib.pipe([hinge+Z*(d*.179),outer+Z*(d*.305),shoulder+Z*(d*.292),
                    crown+Z*(d*.194),tip],[.047,.057,.044,.035,.01],BRASS if d>0 else COPPER,6)
            rib.pipe([outer+X*.114*side,shoulder+Y*.079+X*.028*side,crown+Y*.115,tip],
                [.023,.048,.036,.006],AZURE,6)
            facet=shoulder+Y*.098+X*.019*side
            rib.oval(facet,(.162,.094,.164),COPPER,8,3)
            rib.oval(facet+Y*.034+X*.02*side,(.127,.086,.129),SUN,8,4)
            rib.oval(facet+Y*.074+X*.043*side,(.082,.071,.092),HEAT,8,4)
            rib.pipe([outer+X*.13*side+Z*.137,shoulder+Y*.092+X*.047*side+Z*.137,
                      crown+Y*.086+Z*.083],[.023,.033,.018],AZURE,6)
            for n in range(4):
                stud=outer.lerp(shoulder,.05+.227*n)+X*.127*side-Z*.146+Y*.046
                rib.oval(stud,(.038,.036,.038),GOLD,6,3)
            b.pipe([hinge+X*.149*side,hinge-X*.075*side],[.169,.197],COPPER,8,pi/8,ref=Y)
            b.oval(hinge+X*.156*side,(.052,.101,.101),BRASS,8)


def tail(m):
    # The final paddles flatten vertically as a newt’s rudder does.
    for i in range(5):
        z=-1.31-.581*i
        y=.692-.088*i
        b=m.part('Tail'+str(i),(0,y,z))
        r=.416-.071*i
        b.pipe([(0,y,z+.08),(0,y-.027,z-.169),(0,y-.081,z-.442),(0,y-.09,z-.733)],
            [(r,r*.94),(r*1.12,r*.922),(r*.75,r*.85),(r*.71,r*.68)],
            [ONYX,PURPLE,HAZE,INKBLUE],10,ref=X)
        b.pipe([(0,y-.014,z-.112),(0,y-.033,z-.208)],[(r*1.148,r),(r*1.17,r)],BRASS,10,ref=X)
        for k in (-1,1):
            b.pipe([(k*.84*r,y,z+.016),(k*1.1*r,y-.062,z-.26),(k*.669*r,y-.08,z-.671)],
                   [.041,.052,.025],MAGMA,6)
        spine=.281+.064*i
        peak=V((0,y+spine+r*.64,z-.424))
        end=-.738 if i<4 else -1.305
        flag=[V((-.038,y+r*.52,z+.069)),V((-.038,y+.127+r*.51,z-.16)),
              peak-X*.038,V((-.038,y+.618*spine,z+end)),V((-.038,y+.027,z-.713))]
        b.prism(flag,X*.076,[GLAZE,SEA,INKBLUE])
        for k in (-1,1):
            b.pipe([p+X*(.038*k+.038) for p in flag[:4]],[.018,.029,.043,.012],AZURE,5)
            b.pipe([(k*.041,y+r*.54,z-.212),peak+X*.04*k-Y*.097,(k*.04,y+.502*spine,z+end)],
                   [.016,.025,.006],SUN,5)
        if i==4:
            b.pipe([(0,y,z-.3),(0,.32,z-.8),(0,.592,z-1.355)],
              [(.094,.192),(.079,.207),.013],[LAVA,MAGMA,SUN],8,ref=X)
            b.pipe([peak,(0,.624,z-.86),(0,.592,z-1.355)],[.045,.073,.01],SUN,5)


def limbs(m):
    for k,s in ((-1,'L'),(1,'R')):
        for front,label in ((True,'Fore'),(False,'Back')):
            d=1 if front else -1
            base=V((k*.578,.762,.504 if front else -1.037))
            elbow=base+V((k*.602,-.213,-.291*d))
            knuckle=elbow+V((k*.104,-.434,.473*d))
            b=m.part(label+s,base)
            b.pipe([base-X*(k*.196),base,elbow,knuckle],[.184,.294,.209,.123],
                   [ONYX,PURPLE,INKBLUE],10)
            b.pipe([elbow.lerp(knuckle,.599),elbow.lerp(knuckle,.77)],[.173,.175],BRASS,8)
            b.oval(elbow,(.221,.218,.19),GLAZE,9,4)
            b.oval(elbow+X*.182*k,(.065,.104,.11),SUN,7,3)
            b=m.part(label+'Foot'+s,knuckle)
            b.oval(knuckle,(.213,.106,.23),INKBLUE,9,4)
            n=4 if front else 5
            for i in range(n):
                turn=(i-(n-1)*.5)*.51+(.03 if front else .47)
                to=V((sin(turn)*k,0,cos(turn)))
                toe=knuckle+to*(.414+.13*cos(turn))-Y*.068
                b.pipe([knuckle+to*.123,knuckle.lerp(toe,.648)+Y*.046,toe],[.073,.056,.031],HAZE,6)
                b.oval(toe,(.06,.041,.073),BRASS,7,3)
                if i:
                    b.prism([knuckle,knuckle.lerp(old,.78),knuckle.lerp(toe,.78)],Y*.028,GLAZE)
                old=toe


def guardian():
    m=Model('Newt')
    body(m)
    snout(m)
    limbs(m)
    tail(m)
    return m
