"""Masonry, handrails and shingle courses for the valley craft buildings."""
from forge import *

def joinery(b,name,w,d,h):
    ram=Random(71231+len(name))
    dark='462929'
    stones=('796d6a','7e7673','786a5c','a59883','7e7569')
    home=name=='House'
    shop=name=='Shop'
    lacquer='964030' if home else '49766e' if shop else '2b635e'
    paint=CREAM if home else 'ffd78b'
    tile=('ac4935','97412b','b25938','a5442c') if home else (
        ('416977','345866','466671','325067') if shop else ('32505d','2b5b63','336572','446c72'))
    # Sloped shingle courses project beyond the old roof battens.
    for s in (-1,1):
        for i in range(7):
            segments=8 if i%2 else 9
            a=i/7
            t=(i+1.068)/7
            u=(w+.403)*s
            for j in range(segments):
                z0=(d+.444)*(2*j/segments-1)+.01
                z1=(d+.444)*(2*(j+1)/segments-1)-.01
                def at(r,z):
                    return (r*u,h+2.18-2.524*r+.223,z)
                b.prism([at(a,z0),at(a,z1),at(t,z1),at(t,z0)],(0,.045,0),ram.choice(tile))
        # Carved eaves and a scalloped green frieze on the side walls.
        for j in range(8):
            z=-d+.211+j*(2*d-.436)/7
            x=s*(w+.136)
            b.beam((x,h-.227,z),(x+s*.239,h-.268,z),.063,WOOD)
            b.beam((x,h-.479,z),(x+s*.216,h-.228,z),.061,OAK)
            b.prism([(x,h-.292,z-.136),(x,h-.292,z+.136),(x,h-.476,z)],(s*.042,0,0),lacquer)
            b.oval((x+s*.048,h-.357,z),(.011,.026,.026),paint,5,3)
        # Rough courses under the plaster.
        for j in range(3):
            y=.421-.21*j
            for k in range(8):
                t=-.87+k*.25
                span=ram.uniform(.889,.982)
                b.block((s*(w+.126),y,t*d),(.063,.194,d*.25*span),ram.choice(stones))
                if not shop and (abs(t*w)<.72 and s>0):continue
                b.block((t*w,y,s*(d+.126)),(w*.25*span,.194,.063),ram.choice(stones))
        # The gable, side shutter, sill and a window box of geraniums.
        for j in range(5):
            x=s*(.267+j*.394)
            top=h+2.08-abs(x)/(w+.403)*2.535
            for side in (-1,1):
                if side==1 and home and j==0:continue
                b.block((x,(h+top)*.5,side*(d+.053)),(.037,max(.04,top-h),.046),OAK)
        for t in (-1,1):
            b.beam((s*(w-.679),h-.148,t*(d+.119)),(s*w,h-.999,t*(d+.119)),.069,dark)
            b.beam((s*(w-.465),.611,t*(d+.108)),(s*w,1.08,t*(d+.108)),.06,dark)
        b.block((s*(w+.113),1.58,-.147),(.099,1.397,.278),lacquer)
        b.block((s*(w+.113),1.58,1.592),(.099,1.397,.278),lacquer)
        for j in range(3):
            for z in (-.148,1.59):
                b.block((s*(w+.176),1.125+j*.436,z),(.041,.065,.277),OAK)
        b.block((s*(w+.207),.905,.722),(.386,.182,1.645),WOOD)
        b.block((s*(w+.207),.987,.722),(.419,.057,1.715),OAK)
        for j in range(9):
            z=.051+.164*j
            x=s*(w+ram.uniform(.156,.328))
            a=ram.uniform(.105,.286)
            b.pipe([(x,.948,z),(x+s*.096,.952+a,z)],.017,'475b28',4)
            b.oval((x,.997,z),(.113,.11,.119),'51703b',5,3)
            b.oval((x+s*.087,.954+a,z),(.084,.083,.086),ram.choice((CREAM,'ca3726','cb5534')),6,3)
        # An oak brace across the blank section of the far wall, painted shutters.
        b.beam((s*(w+.064),.583,-d+.186),(s*(w+.071),h-.276,-.184),.085,WOOD)
        b.beam((s*(w+.064),.583,-.184),(s*(w+.071),h-.276,-d+.186),.074,WOOD)
        # Dark ridge finials and copper caps.
        b.block((0,h+2.366,s*(d+.629)),(.148,.489,.144),OAK)
        b.loft((0,h+2.583,s*(d+.629)),[(-.013,.111,.111),(.062,.134,.134),(.279,.021,.022)],COPPER,6)
    # Chimney repair and two short flues.
    for i in range(7):
        y=h+.669+i*.233
        for s in (-1,1):
            b.block((w*.574+s*.31,y,-d*.322),(.072,.203,.69),ram.choice(stones))
            b.block((w*.574,y,-d*.322+s*.353),(.57,.203,.083),ram.choice(stones))
    for k in (-1,1):
        o=(w*.574,h+2.422,-d*.322+k*.169)
        b.loft(o,[(0,.158,.158),(.34,.101,.101),(.426,.138,.138)],'823b2d',8)
        b.loft(o,[(.414,.102,.102),(.436,.105,.105)],INK,8)
    if not shop:
        # A sun rose above the door, an iron lamp and a little firewood.
        b.block((0,2.629,d+.067),(1.691,.312,.097),lacquer)
        for q in range(-3,4):
            x=q*.229
            b.prism([(x-.096,2.628,d+.132),(x,2.723,d+.132),
                     (x+.096,2.628,d+.132),(x,2.529,d+.132)],(0,0,.033),paint)
        b.pipe([(1.073,2.446,d+.091),(1.073,2.446,d+.467),(1.073,2.251,d+.467)],.032,INK)
        b.loft((1.073,2.161,d+.467),[(-.16,.104,.104),(.11,.119,.119)],HOT,6)
        for y in [2.002,2.269]:
            b.loft((1.073,y,d+.467),[(0,.162,.162),(.092,.082,.082)],INK,6)
        for i in range(3):
            for k in range(5-i):
                x=-.66+i*.158+k*.326
                y=.144+.236*i
                b.pipe([(x,y,-d+.12),(x,y,-d-.411)],.148,WOOD,7,ref=Y)
                b.pipe([(x,y,-d-.412),(x,y,-d-.44)],.108,'d69a58',7,ref=Y)

def millwalk(b):
    for i in range(14):
        a,beta=(i+.5)*TAU/14,(i+1.5)*TAU/14
        r=V((sin(a),0,cos(a)))
        d=V((sin(beta),0,cos(beta)))
        # Walkway breaks where the axle and canvas move.
        if r.z>.6 or d.z>.6:continue
        b.prism([r*2.35+Y*6.37,d*2.35+Y*6.37,d*3.32+Y*6.37,r*3.32+Y*6.37],(0,.117,0),WOOD)
        b.beam(r*3.184+Y*6.467,r*3.184+Y*7.394,.074,OAK)
        b.beam(r*3.23+Y*6.378,r*2.534+Y*5.572,.099,LEATHER)
        for y in (6.774,7.284):
            b.beam(r*3.184+Y*y,d*3.184+Y*y,.071,OAK)
        for j in range(4):
            off=r.lerp(d,(j+.5)/4)*3.161+Y*6.492
            b.beam(off,off+Y*.788,.029,BRASS)
