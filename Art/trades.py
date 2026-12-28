"""Tools carried in the hands. Each Work node is animated in chest space."""
from forge import *

def dress(torso,name):
    if name=='Vilo':
        # Brass clasps and a parcel scale woven into the merchant's red coat.
        torso.loft((0,0,0),[(1.209,.265,.171),(1.282,.261,.169),(1.325,.16,.118)],'672c39',10)
        torso.loft((0,0,0),[(1.244,.269,.176),(1.262,.269,.176)],BRASS,10)
        for k in range(3):
            y=1.173-k*.069
            torso.beam((-.091,y,.162),(.091,y,.162),.009,OAK)
            for s in (-1,1):
                torso.oval((s*.083,y,.168),(.014,.014,.011),GOLD,6,3)
        torso.ring((-.104,1.249,.167),Z,.036,.007,BRASS,9)
    if name=='Tono':
        # The uneven scallops follow the edge of the sheepskin mantle.
        for s in (-1,1):
            torso.pipe([(s*.197,1.267,.067),(s*.108,1.131,.144),
                        (s*.129,.929,.124)],[.081,.039,.037],WOOD,7)
        for i in range(-4,5):
            a=i*pi/9
            torso.oval((sin(a)*.219,1.251+.045*abs(sin(a)),cos(a)*.156),
                      (.067,.055,.052),IVORY if i%2==0 else CREAM,7,3)
        torso.pipe([(0,1.214,.172),(0,1.16,.172)],.011,LEATHER)
        torso.oval((0,1.142,.177),(.032,.035,.01),BRASS,7,4)
    if name=='Niko':
        torso.pipe([(-.146,1.294,.096),(-.079,1.135,.153),(.174,.936,.12)],[(.016,.031)]*3,WOOD,6)
        torso.pipe([(.148,1.278,.113),(.092,1.054,.151),(-.021,.952,.16)],[(.013,.028)]*3,OAK,6)
        torso.ring((-.038,1.111,.182),Z,.034,.008,GOLD,9)
        for i in range(4):torso.beam((-.073+.018*i,1.231,.151),(-.068+.018*i,1.217,.151),.005,IVORY)
    if name=='Oto':
        for s in (-1,1):
            torso.pipe([(s*.149,1.318,.081),(s*.12,1.183,.168),(0,1.1,.198)],.009,BRASS,6)
            torso.pipe([(s*.231,1.228,.1),(s*.184,1.031,.15),(s*.203,.689,.172)],.017,'304365',6)
        torso.ring((0,1.088,.199),Z,.064,.012,BRASS)
        torso.prism([(-.019,1.093,.204),(.011,1.149,.204),(.022,1.095,.204),(.003,1.037,.204)],(0,0,.013),GLASS)

def tools(model,name):
    if name=='Ada':
        return
    b=model.part('Work')
    if name=='Mila':
        # Flour sieve with ash-wood hoops and rye-coloured handles.
        b.loft((0,0,0),[(-.052,.129,.107),(.042,.147,.122)],OAK,16)
        b.loft((0,0,0),[(.04,.15,.123),(.053,.151,.124)],LEATHER,16)
        b.oval((0,.052,0),(.137,.031,.111),IVORY,12,4)
        for s in (-1,1):
            b.pipe([(s*.123,0,0),(s*.232,0,0)],.023,OAK)
            b.pipe([(s*.216,0,0),(s*.251,0,0)],.031,BRASS)
    elif name=='Juro':
        # A smith testing whether a hand-forged blade is straight.
        b.pipe([(.278,0,0),(.054,0,0)],.027,CHESTNUT)
        b.pipe([(.061,-.088,0),(.061,.088,0)],.019,BRASS)
        b.pipe([(.049,0,0),(-.201,0,0),(-.352,0,0)],
               [(.027,.047),(.02,.045),(.002,.001)],STEEL,4,ref=Z)
        b.pipe([(.044,.018,.021),(-.184,.015,.017),(-.334,0,.001)],[.006,.005,.001],SLATE,4)
        b.oval((.272,0,0),(.034,.031,.025),BRASS,8,4)
        b.pipe([(-.284,0,0),(-.216,0,0),(-.143,0,0)],[.044,.056,.063],LEATHER,8,ref=Z)
    elif name in ('Tea','Lea','Pavol'):
        if name=='Tea':
            b.block((0,0,0),(.381,.228,.043),LEATHER)
            for s in (-1,1):
                b.block((s*.092,0,-.026),(.174,.209,.017),CREAM)
                for j in range(5):b.block((s*.091,.078-.03*j,-.036),(.121,.007,.003),OAK)
                b.block((s*.017,0,.025),(.011,.231,.01),GOLD)
            b.block((.01,-.11,.007),(.013,.072,.022),RED)
        elif name=='Lea':
            b.block((0,0,0),(.273,.167,.015),CREAM)
            b.prism([(-.136,.081,.013),(0,-.012,.013),(.136,.081,.013)],(0,0,.007),IVORY)
            b.pipe([(0,0,.013),(0,0,.03)],.026,RED,9)
            b.ring((0,0,.029),Z,.018,.003,BRASS,7)
        else:
            b.block((0,0,0),(.343,.239,.014),CREAM)
            for s in (-1,1):b.pipe([(s*.189,-.144,0),(s*.189,.144,0)],.026,IVORY)
            b.pipe([(-.175,.017,.011),(-.063,.052,.011),(.033,-.027,.011),
                    (.103,-.057,.011),(.178,-.036,.011)],.012,BLUE,5)
            b.pipe([(-.09,-.119,.012),(-.062,.037,.012),(.087,.054,.012),(.142,.119,.012)],.006,OAK,4)
            for x,y in [(-.063,.052),(.087,.054),(-.09,-.076)]:
                b.oval((x,y,.019),(.014,.014,.006),RED,7,3)
    elif name=='Vilo':
        b.beam((-.214,.018,0),(.214,.018,0),.014,BRASS)
        b.pipe([(0,-.09,0),(0,.214,0)],.016,OAK)
        b.ring((0,.226,0),Z,.052,.009,GOLD)
        for s in (-1,1):
            x=s*.175
            for z in (-.071,.071):b.beam((x,.01,0),(x,-.194,z),.005,LEATHER)
            b.loft((x,-.185,0),[(-.036,.023,.023),(.002,.094,.084)],BRASS,9)
            b.oval((x,-.176,0),(.05,.06,.053),RED if s<0 else IRON,7,4)
    elif name=='Bela':
        for j in range(7):
            a=TAU*j/7
            bud=V((.097*sin(a),.18+.04*sin(a*3),.084*cos(a)))
            b.pipe([(-.014,-.117,.009),(0,0,0),bud],.008,'436534',5)
            b.oval(bud,(.032,.053,.032),'a47ad1' if j%2==0 else CREAM,6,3)
            b.oval(bud*.553,(.024,.047,.021),'758939',5,3)
        b.pipe([(0,-.055,0),(0,.019,0)],.023,OAK)
    elif name=='Tono':
        b.pipe([(-.304,0,0),(.302,0,0)],.023,BRASS,8,ref=Z)
        for x in (-.291,-.209,0,.214,.286):b.pipe([(x-.009,0,0),(x+.009,0,0)],.026,LEATHER)
        for j in range(6):b.oval((-.117+j*.046,.01,.021),(.009,.009,.006),INK,6,3)
    elif name=='Iva':
        b.pipe([(0,-.474,0),(0,-.279,.107),(0,0,.126),(0,.292,.11),(0,.541,0)],
               [.008,.019,.027,.019,.008],OAK,7)
        b.pipe([(0,-.084,.126),(0,.107,.126)],.032,LEATHER,8)
        b.pipe([(0,-.474,0),(0,.541,0)],.003,IVORY,4)
        for s in (-1,1):b.pipe([(0,s*.269,.109),(0,s*.291,.108)],.021,BRASS,7)
    elif name=='Niko':
        b.ring((0,0,0),Z,.172,.022,OAK,16)
        b.pipe([(0,0,-.065),(0,0,.065)],.041,BRASS,10)
        for j in range(12):
            p=V((sin(j*TAU/12),cos(j*TAU/12),0))
            b.beam(p*.164,p*.21,.022,WOOD)
            if j%2==0:b.beam((0,0,0),p*.16,.018,OAK)
    elif name=='Tana':
        b.pipe([(0,-.796,0),(0,.777,0)],.028,WOOD,8)
        b.loft((0,0,0),[(.707,.023,.023),(.825,.033,.036),(.953,.062,.032),(1.19,.001,.001)],STEEL,5)
        for z in (-.782,.612,.784):b.pipe([(0,z-.032,0),(0,z+.032,0)],.034,BRASS)
        b.pipe([(0,.68,0),(.104,.513,.043),(.043,.416,.105)],[.033,.043,.009],RED,5)
    else:
        assert name=='Oto'
        b.pipe([(0,0,-.024),(0,0,.024)],.117,SLATE,12)
        b.ring((0,0,.025),Z,.113,.013,BRASS,14)
        b.prism([(-.027,0,.031),(.027,0,.031),(.026,.093,.031)],(0,0,.006),MINT)
        b.prism([(-.027,0,.031),(.027,0,.031),(-.026,-.093,.031)],(0,0,.006),RED)
        for j in range(8):
            b.oval((sin(TAU*j/8)*.086,cos(TAU*j/8)*.086,.027),(.006,.006,.003),CREAM,5,3)
