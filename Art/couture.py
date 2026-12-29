"""Sewn valley clothes, weighted sleeves, leather boots and work aprons."""
from spine import *


def trunk(x,y,z):
    return joint('Waist','Chest',edge(y,.848,1.012))


def clothes(p,bulk):
    b=p.skin
    name=p.name
    coat,trim,pants,hair,skin,style=CAST[name]
    hero=name=='Ada'
    apron=name in ('Mila','Bela','Juro','Tea','Ruza')
    pale=name in ('Mila','Bela','Tea')
    wool='e8d2a4' if pale else '345961' if name=='Zora' else coat
    shade=mix(coat,'191a35',.39)
    piping=mix(coat,IVORY,.26)
    thread='f8ca75' if not pale else 'ffeab4'
    # Cloth narrows under the sash, broadens over a padded shoulder, and
    # follows the lower body on the left and right of the split.
    def skirt(x,y,z):
        amb=(1-edge(y,.543,.827))*edge(abs(x),.019,.115)*.5
        return joint('Waist','LegL' if x<0 else 'LegR',amb)
    def seams(x,y,z):
        a=math.atan2(x,z)
        return mix(shade,coat,.28+.61*(.5+.5*sin(a*11-.8*y)))
    b.use(skirt,seams)
    base=.535 if apron else .641 if hero else .607
    b.loft((0,0,0),[(base,.237*bulk,.174,0,-.013),(base+.089,.221*bulk,.164,0,-.009),
        (.75,.21*bulk,.149),(.837,.179*bulk,.131),(.91,.155*bulk,.117)],coat,30)
    b.use(skirt)
    b.loft((0,0,0),[(base-.008,.24*bulk,.18,0,-.013),(base+.027,.237*bulk,.179,0,-.013)],trim,22)
    b.loft((0,0,0),[(base+.039,.235*bulk,.177,0,-.012),(base+.047,.234*bulk,.176,0,-.011)],thread,22)
    b.use(trunk)
    b.loft((0,0,0),[(.856,.174*bulk,.129),(.88,.169*bulk,.129),(.966,.153*bulk,.115),
        (1.061,.177*bulk,.129),(1.142,.192*bulk,.143),(1.223,.192*bulk,.13),
        (1.259,.209*bulk,.109),(1.297,.166*bulk,.096),(1.329,.082,.08)],coat,18)
    b.use(lambda x,y,z:joint('Neck','Head',edge(y,1.342,1.427)))
    b.loft((0,0,0),[(1.279,.078,.073),(1.309,.065,.061),(1.365,.058,.056),
        (1.403,.064,.061,0,.002),(1.44,.076,.064,0,.01)],skin,12)
    b.use(trunk)
    for k,s in SIDES:
        x=bulk*k
        b.pipe([(x*.058,1.312,.064),(x*.122,1.235,.107),(x*.108,1.13,.124),
                (x*.079,1.016,.115),(x*.084,.934,.111)],[.015,.009,.006,.007,.008],piping,5)
    b.pipe([(0,1.212,.14),(0,1.146,.146),(0,.97,.123),(0,.87,.134)],.005,shade,5)
    for i in range(4):
        b.oval((0,1.177-i*.061,.15-i*.006),(.008,.009,.005),BRASS,6,3)
    b.use(trunk)
    b.loft((0,0,0),[(.853,.19*bulk,.15),(.873,.188*bulk,.144),(.94,.178*bulk,.137)],LEATHER,20)
    for y,thick in ((.857,.152),(.923,.141)):
        b.loft((0,y,0),[(0,thick*1.29*bulk,thick),(.006,thick*1.286*bulk,thick)],OAK,20)
    b.use(trunk,sharp=True)
    b.block((.002,.892,.145),(.09,.058,.014),BRASS)
    b.block((.002,.892,.154),(.065,.037,.006),CHESTNUT)
    b.block((.024,.892,.16),(.049,.009,.007),GOLD)
    b.use('Waist')
    b.loft((-.186*bulk,.785,.066),[(-.052,.048,.032),(-.035,.061,.041),(.084,.061,.041),
        (.098,.052,.04)],WOOD,10)
    b.loft((-.186*bulk,.841,.073),[(-.013,.064,.042),(.038,.062,.047),(.058,.048,.037)],LEATHER,10)
    b.oval((-.186*bulk,.838,.12),(.01,.01,.004),GOLD,6,4)
    if apron:
        leather=name in ('Juro','Ruza')
        fabric='713c2e' if leather else 'f2deba'
        accent=trim if leather else coat
        b.use(trunk)
        # Bound upper edge, patch pocket and ties of the work apron.
        b.loft((0,0,0),[(.885,.141,.009,0,.163),(1,.102,.008,0,.139),
            (1.131,.109,.009,0,.155),(1.217,.114,.009,0,.146)],fabric,10)
        b.use(skirt)
        b.loft((0,0,0),[(base-.03,.176,.025,0,.157),(base+.019,.171,.022,0,.158),
            (.78,.148,.019,0,.158),(.899,.14,.013,0,.162)],fabric,12)
        for y in (base-.006,base+.029):
            b.pipe([(-.156,y,.169),(-.084,y,.181),(0,y,.186),(.084,y,.181),(.156,y,.169)],.006,accent,5)
        b.pipe([(-.139,.895,.164),(0,.895,.178),(.139,.895,.164)],.013,accent,7)
        for i in range(-4,5):
            x=i*.031
            b.pipe([(x-.012,base+.061,.183-.46*x*x),(x,base+.084,.185-.46*x*x),
                    (x+.012,base+.061,.183-.46*x*x)],.0036,accent,5)
        b.use(trunk)
        b.block((.009,1.084,.164),(.15,.082,.013),mix(fabric,LEATHER,.29))
        b.block((.009,1.117,.174),(.154,.011,.006),accent)
        for k,s in SIDES:
            b.pipe([(k*.137,1.287,-.061),(k*.139,1.317,.007),(k*.14,1.29,.072),
                    (k*.09,1.203,.151),(k*.081,1.166,.155)],[(.016,.021)]*5,LEATHER,8,ref=Z)
            b.ring((k*.088,1.194,.174),Z,.013,.004,BRASS,10)
            b.oval((k*.088,1.194,.174),(.007,.007,.004),GOLD,6,3)
            for i in range(3):
                x=k*(.012+i*.021)
                b.beam((x-.009,1.154,.164),(x+.009,1.174,.164),.003,accent,4)
                b.beam((x+.009,1.154,.164),(x-.009,1.174,.164),.003,accent,4)
        if name=='Ruza':
            # Leather squares are riveted beside a curling glassmaker's mark.
            for k,s in SIDES:
                b.beam((k*.065,1.045,.173),(k*.065,1.104,.173),.003,BRASS,5)
                for dy in (1.052,1.097):
                    b.oval((k*.065,dy,.177),(.005,.005,.002),GOLD,6,3)
            b.ring((.004,1.076,.176),Z,.021,.004,'f3a156')
            b.pipe([(-.021,1.069,.177),(.004,1.086,.177),(.029,1.067,.177)],.0034,GLASS,5)
        if name=='Mila':
            # Ears of wheat are worked in stem stitch on the front pocket.
            for k,s in SIDES:
                b.pipe([(0,1.048,.174),(k*.014,1.069,.174),(k*.045,1.103,.174)],.0024,accent,5)
                for i in range(4):
                    u=.015+i*.007
                    b.pipe([(k*u,1.054+u,.175),(k*(u+.001),1.064+u,.175),(k*(u+.002),1.069+u,.175)],[.001,.004,.001],accent,5)
                    b.pipe([(k*u,1.054+u,.175),(k*(u+.01),1.055+u,.175),(k*(u+.014),1.057+u,.175)],[.001,.004,.001],accent,5)
            for j in range(19):
                x=.091*sin(j*5.2)
                b.oval((x,1.022+.086*sin(j*2.35),.173-.03*abs(x)),(.003,.005,.002),IVORY,5,3)

    neck='b83726' if hero else shade if pale else trim
    b.use('Chest')
    b.loft((0,0,0),[(1.238,.142,.112,0,.028),(1.26,.158,.131,0,.021),
        (1.302,.137,.108),(1.336,.099,.085)],neck,17)
    b.pipe([(-.121,1.307,.028),(-.081,1.278,.121),(-.035,1.258,.151),
            (.077,1.288,.114),(.115,1.329,.003)],[.012,.013,.008,.013,.016],mix(neck,IVORY,.19),6)
    b.ring((-.067,1.282,.146),Z,.023,.005,BRASS,10)
    b.oval((-.067,1.282,.145),(.019,.019,.008),GLASS,7,3)
    if name=='Zora':
        # The ferrymaster's waxed yoke, split collar and cord fastenings.
        b.use(trunk)
        b.loft((0,0,0),[(1.156,.202,.147),(1.188,.207,.146),(1.256,.221,.124),
                (1.299,.174,.106),(1.324,.114,.09)],'9c4a31',22)
        for k,s in SIDES:
            b.pipe([(k*.184,1.162,.063),(k*.125,1.162,.123),(k*.075,1.162,.142),(0,1.162,.15)],.005,'e7b666',6)
            b.pipe([(k*.184,1.177,.066),(k*.125,1.177,.124),(k*.075,1.177,.141),(0,1.177,.15)],.003,IVORY,5)
            b.pipe([(k*.114,1.294,.096),(k*.097,1.252,.145),(k*.054,1.212,.159),
                    (k*.021,1.192,.158)],[.015,.026,.022,.006],coat,7)
        for y,front in ((1.129,.151),(1.061,.137),(.991,.129)):
            b.pipe([(-.074,y,.133),(-.038,y-.01,front),(0,y-.012,front+.011),
                    (.044,y-.005,front),(.07,y,.131)],.004,'fae1a9',5)
            b.block((-.043,y-.01,front),(.038,.013,.014),'d69242',.19)
            b.oval((.052,y-.003,front),(.009,.009,.006),GOLD,7,3)
        b.use('Waist')
        for i in range(3):
            b.ring((.136+.004*i,.866,.119+.008*i),V((.47,.05,.95)),.068,.007,CREAM if i==2 else OAK,14)
    if name=='Pavol':
        b.use(trunk)
        for k,s in SIDES:
            b.pipe([(k*.175,1.276,.065),(k*.149,1.224,.1),(k*.123,1.172,.119),(k*.059,1.109,.147)],
                [.041,.042,.026,.004],trim,8)
            b.pipe([(k*.179,1.277,.102),(k*.15,1.221,.142),(k*.126,1.17,.146),(k*.061,1.109,.152)],
                [.007,.007,.006,.003],BRASS,5)
    if hero or name in ('Iva','Lea','Pavol','Tana'):
        b.use(trunk)
        b.pipe([(-.126,1.298,.066),(-.091,1.234,.123),(-.018,1.13,.151),
                (.067,1.039,.117),(.157,.893,.079)],[(.01,.028)]*5,LEATHER,6,ref=Z)
        b.ring((-.037,1.157,.159),Z,.023,.006,BRASS,11)
        # Reinforced map case, compass rose and leather straps, visible in play.
        b.loft((0,1.024,-.129),[(-.114,.131,.047),(-.084,.152,.073),(.151,.151,.078),
            (.199,.117,.052)],'784638',12)
        b.loft((0,1.137,-.143),[(-.06,.153,.079),(.015,.163,.085),(.077,.145,.063)],'a9633c',13)
        for k,s in SIDES:
            b.pipe([(k*.119,1.173,-.19),(k*.111,1.101,-.211),(k*.106,.945,-.194)],
                   [.012,.014,.012],LEATHER,5)
            b.oval((k*.107,1.055,-.218),(.014,.019,.007),BRASS,6,3)
        b.pipe([(0,1.073,-.23),(0,1.073,-.213)],.058,INK,16,ref=Y)
        b.ring((0,1.073,-.233),Z,.057,.006,BRASS,15)
        b.prism([(-.016,1.069,-.239),(.027,1.117,-.239),(.013,1.077,-.239),
                 (-.026,1.029,-.239)],(0,0,.004),GOLD)
        b.pipe([(-.218,.788,-.161),(.221,1.299,-.145)],.056,OAK,9)
        for t in (0,.05,.91,.974):
            point=V((-.218,.788,-.161))+V((.439,.511,.016))*t
            b.pipe([point,point+V((.01,.012,0))],.06,BRASS if t in (0,.974) else LEATHER,10)
    if hero:
        # Split scarf with a second hinge for trailing through a change in direction.
        p.bone('Scarf','Chest',(.092,1.296,-.113),(.233,1.121,-.188))
        p.bone('Stream','Scarf',(.233,1.121,-.188),(.335,.882,-.239))
        b.use(lambda x,y,z:joint('Stream','Scarf',edge(y,1.053,1.214)))
        b.pipe([(.08,1.293,-.106),(.171,1.233,-.176),(.207,1.157,-.221),(.269,1.046,-.25),
                (.286,.952,-.268),(.376,.826,-.278)],
               [(.027,.049),(.023,.081),(.02,.063),(.018,.083),(.017,.07),(.011,.026)],'c83626',7,ref=Z)
        b.pipe([(.179,1.222,-.209),(.228,1.148,-.247),(.289,1.036,-.268),(.308,.941,-.288),
                (.372,.85,-.29)],[.004,.005,.007,.006,.004],GOLD,5)
    if name in ('Oto','Juro','Vilo','Tono','Niko'):
        from trades import dress
        b.use('Chest')
        dress(b,name)
    # Continuous fibres bridge each articulated joint. Creases and piping
    # reinforce the volume at the elbow and top of the boot.
    for k,s in SIDES:
        x=k*.189*bulk
        elbow=x+k*.057
        def sleeve(x,y,z):
            if y>1.174:return joint('Arm'+s,'Shoulder'+s,edge(y,1.174,1.326)*.566)
            if y>.832:return joint('Wrist'+s,'Arm'+s,edge(y,.892,1.022))
            return joint('Hand'+s,'Wrist'+s,edge(y,.737,.819))
        b.use(sleeve)
        b.loft((x,0,0),[(.917,.057,.06,k*.056,.047),(.984,.059,.069,k*.053,.012),
            (.998,.068,.071,k*.049,.014),(1.014,.078,.082,k*.05,.01),
            (1.061,.072,.077,k*.041,.006),(1.13,.061,.071,k*.03,.005),
            (1.174,.066,.074,k*.027,.001),(1.211,.076,.085,k*.022,.001),
            (1.24,.077,.081,k*.015,0),(1.263,.068,.074,k*.009,0),
            (1.285,.054,.06,-k*.009,0),(1.297,.03,.044,-k*.024,0),
            (1.301,.011,.019,-k*.031,0)],wool,14)
        if pale:
            for z in (-.023,.0,.024):
                b.pipe([(x+k*.087,1.237,z),(x+k*.084,1.186,z*1.17),
                        (x+k*.087,1.12,z*1.08),(x+k*.11,1.029,z*.96)],
                       [.002,.006,.003,.001],mix(wool,OAK,.2),5)
            b.loft((x,0,0),[(1.188,.079,.086,k*.024,0),(1.201,.08,.086,k*.023,0)],
                 trim,14)
        if hero or name in ('Ruza','Zora'):
            # Follow the outer sleeve contour. A narrow edge seen end-on
            # used to disappear into the forearm after skinning.
            accent='a95335' if name=='Zora' else shade
            b.loft((x,0,0),[(1.112,.067,.077,k*.034,.005),(1.143,.068,.078,k*.031,.005)],accent,16)
            for y in (1.115,1.141):
                b.loft((x,0,0),[(y-.002,.069,.078,k*.033,.005),(y+.003,.069,.078,k*.033,.005)],thread,16)
            if hero or name=='Ruza':
                def stitch(angle,y):
                    radius=.069+edge(y,1.145,1.206)*.012
                    return (x+k*(.029-.065*(y-1.145)+radius*sin(angle)),y,.003+(radius+.009)*cos(angle))
                for i in range(2):
                    y=1.145+i*.037
                    b.pipe([stitch(.39,y+.038),stitch(.68,y+.021),stitch(.962,y+.006),
                           stitch(1.235,y+.021),stitch(1.522,y+.038)],
                           [.002,.005,.005,.005,.002],BRASS if i==0 else IVORY,5)
                b.oval(stitch(.962,1.218),(.007,.009,.007),GOLD,6,4)
        b.loft((elbow,.958,.015),[(-.042,.067,.073,0,.024),(-.007,.071,.074,0,.012),(.021,.071,.077,0,.001)],shade,16)
        b.loft((elbow,.958,.015),[(-.027,.072,.077,0,.021),(-.016,.073,.077,0,.017)],thread,16)
        b.loft((elbow,0,0),[(.759,.036,.041,k*.017,.14),(.825,.048,.054,k*.012,.094),
            (.902,.057,.063,k*.004,.043),(.971,.051,.056,0,.012)],skin if pale else LEATHER,10)
        for level in (.778,.809,.887):
            if pale and level>.807:continue
            u=(.925-level)/.18
            b.loft((elbow+k*.017*u,level,.026+.138*u),[(-.008,.062-.014*u,.069-.014*u,0,.004),
                (.01,.062-.014*u,.069-.014*u,0,-.005)],BRASS if level<.8 else OAK,11)
        glove=skin if pale or name in ('Niko','Zora') else '4e2c32'
        b.oval((elbow+k*.022,.735,.151),(.043,.058,.048),glove,9,5)
        for i in range(4):
            q=elbow+k*(.006+i*.013)
            y=.703+(i-1)*.003
            b.pipe([(q,y+.034,.17),(q,y+.009,.188),(q,y-.008,.166),(q,y,.149)],
                [.013,.012,.011,.006],glove,6)
        b.pipe([(elbow-k*.012,.748,.153),(elbow-k*.019,.726,.184),(elbow+k*.009,.714,.19)],
               [.017,.014,.009],glove,6)
        def leg(x,y,z):
            if y>.62:return joint('Leg'+s,'Waist',edge(y,.71,.889))
            if y>.264:return joint('Calf'+s,'Leg'+s,edge(y,.388,.523))
            return joint('Foot'+s,'Calf'+s,edge(y,.088,.157))
        b.use(leg)
        b.loft((k*.105,0,0),[(.331,.066,.068,0,.013),(.41,.069,.076,0,.018),(.45,.071,.078,0,.026),
            (.527,.081,.088,0,.021),(.627,.088,.108),(.786,.089,.119,-k*.013,0),
            (.893,.075,.09,-k*.019,0)],pants,12)
        b.loft((k*.109,0,0),[(.075,.064,.081,0,.002),(.149,.061,.067,0,-.009),
            (.222,.066,.078,0,-.026),(.297,.074,.079,0,-.011),(.392,.072,.077,0,.012)],LEATHER,11)
        b.loft((k*.109,0,0),[(.339,.079,.083,0,.004),(.386,.079,.087,0,.013)],OAK,11)
        b.loft((k*.109,0,0),[(.357,.081,.086,0,.008),(.367,.082,.086,0,.011)],BRASS,11)
        b.loft((k*.109,0,0),[(.022,.076,.135,0,.04),(.054,.078,.139,0,.042),
            (.081,.069,.132,0,.035),(.14,.059,.065,0,-.019)],'572f32',14)
        b.loft((k*.109,0,0),[(.002,.073,.136,0,.044),(.014,.082,.146,0,.044),
            (.038,.079,.141,0,.044)],INK,14)
        b.pipe([(k*.054,.084,.083),(k*.109,.108,.072),(k*.166,.086,.084)],.011,OAK,6)
        b.block((k*.181,.367,.029),(.012,.036,.033),BRASS)
