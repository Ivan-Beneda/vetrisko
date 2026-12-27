"""Mechanical wildlife, companions and farm animals."""
from forge import *

def animal(name):
    m=Model(name)
    boss=name=='Hart'
    metal=boss or name=='Hound'
    goat=name=='Goat'
    fox=name=='Fox'
    coat=BRASS if boss else SLATE if metal else 'ece0bd' if goat else 'd4622e'
    body=CHESTNUT if boss else INK if metal else 'ceb381' if goat else 'ac3d25'
    feet=DEEP if metal else '382531'
    face=CREAM if not metal else GOLD if boss else EDGE
    lit='ffb32f' if boss else EMBER
    eyes=HOT if metal else BLACK
    trunk=m.part('Chest',(0,.8,0))
    trunk.pipe([(0,.795,-.597),(0,.79,-.385),(0,.782,-.195),(0,.84,.105),
                (0,.86,.337),(0,.886,.502)],[.117,(.22,.252),(.203,.229),(.263,.302),(.255,.334),(.159,.212)],body,9)
    trunk.oval((0,.737,.3),(.237,.274,.197),coat if metal else face,9)
    neck=.49 if boss else .26 if goat else .12
    trunk.pipe([(0,.816,.362),(0,.987+neck*.51,.512),(0,1.08+neck,.593)],
               [(.273,.25),(.24,.233),(.148,.164)],coat,9)
    trunk.oval((0,.847,-.418),(.26,.26,.23),coat,10)
    if metal:
        for i in range(5):
            z=-.265+i*.128
            r=.22+i*.021
            trunk.pipe([(0,.837,z),(0,.836,z+.072),(0,.836,z+.104)],
                       [(r,r*.964),(r+.02,r),(r-.018,r*.96)],coat,9)
            trunk.pipe([(0,.84,z+.078),(0,.84,z+.096)],r+.009,GOLD if boss else EDGE,9)
        for i in range(5):
            z=-.095+.121*i
            trunk.pipe([(0,1.025,z),(0,1.164+neck*i*.16,z-.046),
                        (0,1.226+neck*i*.237+i*.022,z-.167)],[.074,.089,.009],GOLD if boss else COPPER,5)
        for s in (-1,1):
            trunk.pipe([(s*.222,.858,.292),(s*.307,.858,.292)],.186,INK,10)
            trunk.ring((s*.301,.858,.292),X,.148,.029,BRASS,10)
            trunk.pipe([(s*.306,.858,.292),(s*.333,.858,.292)],.089,lit,8)
            trunk.pipe([(s*.332,.858,.292),(s*.345,.858,.292)],.047,HOT,6)
    else:
        trunk.pipe([(0,.955+neck*.65,.504),(0,1.039+neck*.65,.538)],[.232,.208],RED if goat else SAGE,10)
        trunk.oval((0,.924+neck*.65,.72),(.061,.069,.056),BRASS,6,3)
    head=m.part('Head',(0,1.04+neck,.572))
    head.oval((0,1.084+neck,.684),(.222,.222,.229),coat,9,5)
    head.pipe([(0,1.063+neck,.659),(0,1.026+neck,.81),(0,.973+neck,1.01)],
              [(.185,.162),(.151,.123),(.097,.066)],face,8)
    head.oval((0,.988+neck,1.014),(.099,.059,.074),feet,7,3)
    if goat:
        head.pipe([(0,.937+neck,.884),(0,.827+neck,.893),(0,.758+neck,.882)],[.056,.044,.008],IVORY,7)
    for s in (-1,1):
        head.oval((s*.126,1.098+neck,.833),(.054,.044,.05),INK if metal else face,7,3)
        head.oval((s*.131,1.099+neck,.858),(.042,.027,.043),eyes,7,3)
        head.oval((s*.125,1.109+neck,.89),(.016,.017,.014),lit if metal else IVORY,5,3)
        head.pipe([(s*.076,1.134+neck,.858),(s*.145,1.178+neck,.817),(s*.205,1.155+neck,.7)],
                  [.024,.052,.025],BRASS if metal else coat,5)
        high=1.36 if boss else 1.234 if goat else 1.487
        width=.34 if boss or goat else .23
        head.pipe([(s*.12,1.18+neck,.63),(s*.192,1.23+neck,.638),(s*width,high+neck,.556)],
                    [.08,(.107,.077),.004],coat,5)
        if not goat and not boss:
            head.prism([(s*.099,1.229+neck,.716),(s*.232,1.24+neck,.697),
                        (s*.225,1.451+neck,.586)],(0,0,.009),lit if metal else 'e99279')
        if boss or goat:
            if boss:
                path=[(.133,1.189,.651),(.245,1.445,.543),(.496,1.681,.387),(.692,1.937,.34),(.813,2.218,.401)]
                horn=lambda points,r: head.pipe([(s*x,y+neck,z) for x,y,z in points],r,[BRASS,GOLD,BRASS,COPPER,BRASS],7)
                horn(path,[.082,.071,.061,.041,.002])
                horn([path[1],(.31,1.616,.727),(.285,1.784,.885)],[.044,.032,.002])
                horn([path[2],(.441,1.942,.481),(.32,2.145,.534)],[.052,.044,.002])
                horn([path[2],(.738,1.76,.585),(.964,1.949,.712)],[.042,.035,.002])
                horn([path[3],(.605,2.138,.231),(.581,2.3,.166)],[.04,.025,.002])
                head.ring((s*.493,1.648+neck,.394),Z,.105,.014,GOLD,12)
                head.oval((s*.494,1.51+neck,.394),(.031,.063,.029),MINT,6,3)
            else:
                head.pipe([(s*.099,1.219+neck,.624),(s*.128,1.418+neck,.513),
                           (s*.119,1.477+neck,.379),(s*.085,1.393+neck,.3)],[.061,.052,.03,.004],CHESTNUT,7)
    tail=m.part('Tail',(0,.893,-.517))
    if goat or boss:
        tail.pipe([(0,.873,-.489),(0,.891,-.657),(0,.958,-.745)],[.079,.088,.012],face,7)
    else:
        tail.pipe([(0,.885,-.478),(0,.835,-.688),(0,.631,-.924),(0,.581,-1.146)],
              [.095,.106,.161,.141],coat,8)
        tail.pipe([(0,.581,-1.146),(0,.644,-1.314),(0,.738,-1.484)],[.141,.089,.005],
                  BRASS if metal else CREAM,7)
        if metal:
            for i in range(4):
                z=-.68-i*.12
                tail.pipe([(0,.957-.075*i,z),(0,1.02-.074*i,z-.169)],[.078,.005],BRASS,5)
    for s,side in ((-1,'L'),(1,'R')):
        for d,pair in ((1,'Fore'),(-1,'Back')):
            hip=V((s*.155,.821,d*.369))
            knee=V((s*.16,.41,d*.327))
            ankle=V((s*.166,.159,d*.435))
            top=m.part(pair+side,hip)
            top.pipe([hip,hip+V((s*.026,-.197,-d*.13)),knee],[.122,.132,.068],coat,7)
            bot=m.part(pair+'Foot'+side,knee)
            bot.pipe([knee,ankle],[.066,.045],feet if metal else body,7)
            if metal:
                bot.oval(knee,(.092,.089,.078),BRASS,7,3)
                bot.pipe([ankle+Y*.111,ankle],[.063,.085],coat,7)
            bot.loft(ankle, [(-.156,.084,.144,0,.046),(-.097,.094,.127,0,.037),
                     (-.04,.075,.09),(.021,.052,.055)],feet,7)
            if metal:
                for i in (-1,0,1): bot.pipe([ankle+V((i*.04,-.071,.102)),
                           ankle+V((i*.05,-.13,.221))],[.038,.006],BRASS,5)
    return m

def airborne(name):
    moth=name=='Moth'
    m=Model(name)
    main='5e355b' if moth else '7a4939'
    light='f5ae45' if moth else 'dbc393'
    mid=m.part('Chest')
    mid.pipe([(0,0,-.466),(0,.025,-.213),(0,0,.011),(0,.025,.199)],
             [.027,.103,.154,.082],main,8)
    mid.oval((0,.067,.182),(.151,.153,.144),BRASS if moth else CREAM,9)
    if moth:
        for z,r in [(-.34,.067),(-.26,.092),(-.17,.131),(-.079,.143)]:
            mid.pipe([(0,.022,z),(0,.024,z+.027)],r,BRASS,9)
    else:
        mid.pipe([(0,.066,.247),(0,.034,.351),(0,-.012,.355)],[.059,.028,.004],BRASS,6)
    for s,side in ((-1,'L'),(1,'R')):
        mid.oval((s*.08,.077,.29),(.053,.046,.039),EMBER if moth else INK,7,4)
        mid.oval((s*.078,.087,.313),(.023,.017,.021),HOT,6,3)
        wing=m.part('Wing'+side,(s*.075,.043,.018))
        if moth:
            mid.pipe([(s*.071,.173,.221),(s*.134,.308,.304),(s*.217,.37,.308)],
                  [.022,.015,.008],INK,5)
            mid.oval((s*.217,.37,.308),(.03,.033,.036),HOT,5,3)
            for d in (1,-1):
                scale=1 if d==1 else .737
                pts=[(.071,.064,.03),(.394,.126,.395),(.917,.174,.519),(.851,.159,.219),(.681,.136,-.045),(.302,.091,-.046)]
                verts=[V((s*x*scale,y,d*z-.16*(d<0))) for x,y,z in pts]
                wing.prism(verts,(0,.02,0),'723957' if d==1 else '402b5a')
                for t in (1,2,3,4,5): wing.pipe([verts[0]+Y*.024,verts[t]+Y*.019],[.019,.008],BRASS,5)
                for i,a in enumerate(verts): wing.pipe([a,verts[(i+1)%6]],.021,DEEP,6)
                p=(verts[0]+verts[3])*.5+Y*.034
                wing.pipe([p-Y*.075,p+Y*.025],.095,EMBER,7)
                wing.pipe([p-Y*.083,p+Y*.034],.05,HOT,7)
        else:
            wing.pipe([(s*.065,.036,.034),(s*.359,.057,.086),(s*.72,.143,-.05)],
                        [.087,(.099,.059),.015],main,7)
            for j in range(7):
                x=.135+j*.084
                wing.pipe([(s*x,.046+j*.011,.085),(s*(x+.066),.024+j*.012,-.103),
                       (s*(x+.2),.052+j*.013,-.367+j*.022)],
                       [.053,(.066,.034),.011],light if j<4 else CHESTNUT,6,ref=X)
            mid.pipe([(s*.04,.036,-.205),(s*.133,.082,-.528)],[.091,.055],main,6)
    return m

def warden():
    m=Model('Warden')
    body=m.part('Chest',(0,1.021,0))
    body.loft((0,0,0),[(.85,.373,.291),(1.084,.405,.301),(1.215,.31,.227),
                        (1.582,.554,.402),(1.731,.473,.353),(1.806,.293,.276)],SLATE,9)
    for y,r,t in [(1.018,.42,.328),(1.12,.418,.319),(1.661,.55,.412)]:
        body.loft((0,y,0),[(0,r,t),(.05,r,t)],BRASS,9)
    head=m.part('Head',(0,1.68,0))
    head.loft((0,1.785,.083),[(-.107,.225,.21),(.192,.253,.215),(.28,.136,.152)],INK,9)
    head.loft((0,1.916,.072),[(0,.303,.293),(.088,.26,.251),(.198,.138,.152),(.226,.081,.083)],BRASS,9)
    head.block((0,1.847,.29),(.36,.055,.118),EMBER)
    head.block((0,1.849,.353),(.126,.032,.019),HOT)
    wheel=m.part('Wheel',(0,1.416,.339))
    wheel.pipe([(0,1.416,.334),(0,1.416,.41)],.196,INK,12)
    wheel.ring((0,1.416,.413),Z,.163,.028,COPPER,12)
    wheel.pipe([(0,1.416,.409),(0,1.416,.446)],.121,EMBER,8)
    wheel.pipe([(0,1.416,.445),(0,1.416,.458)],.063,HOT,7)
    for i in range(12):
        d=V((cos(i*TAU/12),sin(i*TAU/12),0))
        wheel.beam(wheel.center+Z*.064+d*.147,wheel.center+Z*.064+d*.216,.036,GOLD)
    for s,side in [(-1,'L'),(1,'R')]:
        arm=m.part('Arm'+side,(s*.436,1.563,0))
        arm.pipe([(s*.444,1.601,0),(s*.594,1.231,-.045),(s*.68,.847,.113)],[.171,.115,.128],INK)
        arm.oval((s*.526,1.604,0),(.241,.208,.271),BRASS,8)
        arm.oval((s*.598,1.188,-.037),(.168,.153,.16),COPPER)
        arm.loft((s*.68,.801,.114),[(-.126,.165,.197),(.245,.211,.22),(.324,.153,.159)],SLATE,8)
        arm.loft((s*.68,.79,.114),[(.067,.215,.233),(.124,.221,.24)],EDGE,8)
        if s==1:
            arm.pipe([(.696,.755,-.433),(.696,.755,1.002)],.048,OAK)
            arm.pipe([(.696,.445,.903),(.696,1.065,.903)],.224,INK,8)
            for h in (.433,.976):
                arm.pipe([(.696,h,.903),(.696,h+.099,.903)],.255,BRASS,8)
        leg=m.part('Leg'+side,(s*.227,.924,0))
        leg.pipe([(s*.218,.946,0),(s*.261,.523,.036),(s*.282,.204,-.061)],[.201,.109,.141],INK,8)
        leg.oval((s*.261,.516,.061),(.156,.151,.164),BRASS)
        leg.loft((s*.286,0,0),[(.005,.217,.289,0,.044),(.193,.227,.268,0,.04),
          (.292,.15,.166,0,-.047)],SLATE,8)
    return m

def bestiary():
    for name in ('Hound','Hart','Goat','Fox'): yield animal(name)
    for name in ('Moth','Kestrel'): yield airborne(name)
    yield warden()
