"""Sculpted contours, eye and lip rigs, mill scarves, braids and work hats.
No scanned likenesses, image sources or external models.
"""
from spine import *

# Height, half width, depth in front, depth behind the ear line.
HEAD=[
    (1.372,.028,.072,.036),(1.382,.047,.097,.046),(1.391,.062,.113,.053),
    (1.408,.079,.117,.072),(1.421,.09,.118,.081),(1.436,.099,.12,.095),
    (1.448,.106,.12,.108),(1.46,.111,.117,.122),(1.468,.115,.118,.13),
    (1.478,.118,.119,.133),(1.49,.12,.12,.138),(1.505,.122,.119,.143),
    (1.521,.122,.119,.145),(1.538,.122,.12,.148),(1.554,.121,.121,.15),
    (1.573,.12,.12,.152),(1.598,.118,.113,.148),(1.623,.107,.099,.136),
    (1.647,.085,.076,.115),(1.669,.045,.045,.08),(1.676,.013,.008,.046)
]
EYES={'Ada':'2e6c70','Mila':'548455','Zora':'267b81','Ruza':'6a3d25',
      'Bela':'778345','Iva':'355365','Pavol':'245857','Niko':'44818a'}
MEN=('Pavol','Vilo','Tono','Niko','Juro','Oto')


def bell(t):
    return math.exp(-t*t)


def weights(x,y,z):
    chin=.92*(1-edge(y,1.411,1.455))*edge(z,.02,.081)
    lip=.56*bell((abs(x)-.038)/.014)*bell((y-1.433)/.016)*edge(z,.05,.101)
    return {'Head':(1-chin)*(1-lip),'Jaw':chin*(1-lip),'Lip'+('L' if x<0 else 'R'):lip}


def likeness(p):
    b=p.skin
    name=p.name
    coat,trim,_,hair,skin,style=CAST[name]
    man=name in MEN
    elder=name in ('Pavol','Oto','Tea','Ruza','Zora','Bela')
    face_width={'Juro':1.077,'Mila':1.035,'Ada':.954,'Ruza':.987,'Zora':1.019,
                'Iva':.966,'Niko':.984,'Vilo':1.084,'Bela':1.052}.get(name,1.)
    iris=EYES.get(name,'81512c')
    lip=mix(skin,'862637',.36 if man else .68)
    hair_light=mix(hair,'ffe1a3',.27)
    brow=mix(hair,'321e30',.47 if elder else .28)
    dark=mix(skin,'601d28',.69)
    nose=1.16 if man else (1.08 if elder else .94)

    def form(y):
        for i in range(len(HEAD)-1):
            if y>HEAD[i+1][0]:continue
            u=clamp((y-HEAD[i][0])/(HEAD[i+1][0]-HEAD[i][0]))
            w,z1,z2=[a+(b-a)*u for a,b in zip(HEAD[i][1:],HEAD[i+1][1:])]
            return w*face_width*(1+(.081 if man else 0)*(1-edge(y,1.395,1.48))),z1,z2
        return HEAD[-1][1:]

    def contour(x,y):
        width,front,back=form(y)
        side=clamp(abs(x)/width)
        curve=pow(max(0,1-side*side),.365)
        depth=front*curve
        eyes=bell((abs(x)-.052)/.032)*bell((y-1.515)/.02)
        cheek=bell((abs(x)-.067)/.029)*bell((y-1.483)/.026)
        bridge=bell(x/.0145)*bell((y-1.495)/.041)
        tip=bell(x/.019)*bell((y-1.477)/.013)
        wing=bell((abs(x)-.015)/.01)*bell((y-1.469)/.007)
        ridge=bell(x/.056)*bell((y-1.434)/.013)
        return depth+(.02*bridge+.021*tip+.012*wing)*nose+.007*cheek-.005*eyes+.0026*ridge

    def cheek(x,y,z):
        if z<.025:return mix(skin,dark,.24)
        pink=.35*bell((abs(x)-.069)/.029)*bell((y-1.481)/.021)+.21*bell(x/.02)*bell((y-1.47)/.016)
        shade=.35*bell((abs(x)-.047)/.034)*bell((y-1.533)/.017)+.27*bell(x/.02)*bell((y-1.462)/.007)
        shade+=.32*bell(x/.078)*bell((y-1.603)/.017)+.18*bell((y-1.418)/.007)
        paint=mix(skin,'bd4950',pink)
        luminous=.085*bell(x/.047)*bell((y-1.562)/.021)+.12*bell(x/.011)*bell((y-1.482)/.008)
        return mix(mix(paint,dark,clamp(shade)),IVORY,clamp(luminous))

    # Additional loops are concentrated around the nose instead of spending
    # triangles on the back of the skull hidden by hair.
    angles=[a*pi/180 for a in (0,3,6,9,13,18,24,31,39,48,58,68,79,90,105,124,143,161,180)]
    angles+=list(-a for a in reversed(angles[1:-1]))
    rows=[]
    for y,_,_,_ in HEAD:
        width,front,back=form(y)
        rows.append([(sin(a)*width,y,contour(sin(a)*width,y) if cos(a)>0 else back*cos(a)) for a in angles])
    b.use(weights,cheek).tube(rows,skin)
    for k,s in SIDES:
        b.use('Head')
        b.oval((k*.124*face_width,1.49,-.001),(.026,.036,.014),skin,9,5)
        b.oval((k*.13*face_width,1.491,.011),(.012,.024,.004),mix(skin,dark,.43),8,4)
        b.pipe([(k*.126*face_width,1.483,.014),(k*.132*face_width,1.493,.015),
                (k*.132*face_width,1.503,.015),(k*.125*face_width,1.505,.013)],
               [.003,.004,.003,.001],skin,5)
        if not man or name=='Vilo':
            b.oval((k*.128*face_width,1.464,.013),(.006,.006,.005),GOLD,6,4)
            if name in ('Zora','Ruza','Mila','Tea','Vilo'):
                b.ring((k*.128*face_width,1.449,.013),Z,.012,.0026,BRASS,11)
                if name in ('Zora','Ruza'):b.oval((k*.128*face_width,1.432,.014),(.006,.014,.005),GLASS,6,3)

        def at(x,y,lift=.0018):
            return (k*x,y,contour(x,y)+lift)

        b.pipe([at(.007,1.465),at(.012,1.4655),at(.018,1.466),at(.021,1.469)],
            [.0009,.0019,.0015,.0004],dark,5)
        b.pipe([at(.019,1.463,.0009),at(.023,1.467,.001),at(.0235,1.471,.0006)],
            [.0004,.0008,.0002],mix(dark,skin,.56),5)
        if name in ('Mila','Ada','Niko','Iva','Zora','Bela'):
            for j,(x,y) in enumerate(((.048,1.485),(.062,1.481),(.079,1.488),(.072,1.476),(.034,1.483))):
                radius=.0011+(j%3)*.0004
                yy=y+.003*sin(k*1.903+j)
                b.oval(at(x,yy,.0014),(radius,radius,.0012),mix(dark,skin,.455),5,3)
        if elder:
            for j in range(2):
                b.pipe([at(.079,1.508-j*.005),at(.087+j*.002,1.509-j*.008),at(.094,1.51-j*.011)],
                    [.0002,.0012,.0002],mix(dark,skin,.57),4)
            b.pipe([at(.031,1.459),at(.046,1.44),at(.048,1.424)],[.0002,.001,.0002],
                mix(dark,skin,.73),4)

        # The lids and eye travel together. The iris can move within this
        # small opening but cannot float off the head during a blink.
        width=.031 if man else .0325
        upper=.0116 if elder or man else .0143
        lower=.009 if elder or man else .011
        row=[]
        b.use('Eyes'+s)
        for j in range(13):
            u=(j-6)/6
            x=.052+width*u
            mid=1.512+.0029*u
            h=max(.014,1-u*u)
            row.append((at(x,mid-lower*h,.0035),at(x,mid+upper*h,.0035)))
        verts=[point for column in row for point in column]
        quads=[(i,i+2,i+3,i+1) if k>0 else (i,i+1,i+3,i+2) for i in range(0,len(verts)-2,2)]
        b.solid(verts,quads,'ffebcf')
        top=[x[1] for x in row]
        b.pipe(top+[at(.089,1.519)], [.0007,.0011,.0014,.0018,.0021,.0024,.0025,
            .0025,.0029,.003,.0027,.0024,.0016,.0001],INK,5)
        b.pipe([x[0] for x in row],[.0002]+[.00081]*11+[.0013],dark,4)
        if not man:
            b.pipe([at(.077,1.519,.004),at(.084,1.52,.004),at(.087,1.523,.003)],
                [.0018,.001,.0002],INK,4)
        b.use('Head')
        b.pipe([at(.026,1.523),at(.042,1.531),at(.059,1.533),at(.074,1.53),at(.082,1.523)],
            [.0004,.0011,.0016,.001,.0002],mix(dark,skin,.27),5)
        b.use('Look'+s)
        x=.0523
        eye_r=.0106 if man or elder else .01225
        for radius,depth,paint in [(1,.0055,'251d2d'),(.834,.0061,iris),(.523,.0067,INK)]:
            rings=[at(x+eye_r*radius*cos(j*TAU/14),1.512+eye_r*radius*sin(j*TAU/14),depth+.001)
                   for j in range(14)]
            if k<0:rings.reverse()
            b.solid(rings,[tuple(range(14))],paint)
        b.oval(at(x-k*.0035,1.516,.0079),(.0027,.00265,.0016),IVORY,6,3)
        b.oval(at(x+k*.0034,1.508,.0076),(.0013,.0013,.0009),CREAM,5,3)

        b.use('Brows'+s)
        tilt=(.004 if name in ('Iva','Tana','Ada','Juro','Zora') else -.001)
        brow_y=1.546+(.002 if k==1 else 0)
        pts=[(.021,brow_y-tilt),(.031,brow_y+.003-tilt),(.055,brow_y+.007),
             (.067,brow_y+.007+tilt),(.079,brow_y+.004+tilt),(.092,brow_y-.002)]
        b.pipe([at(x,y,.004) for x,y in pts],[.0019,.0047,.0049,.004,.0028,.0001],brow,6)

    # A modelled upper and lower lip. Separate corners permit a crooked
    # smile or a tightened mouth without scaling the entire face.
    def lipweights(x,y,z):
        t=smooth((abs(x)-.012)/.023)
        return {'Jaw' if y<1.436 else 'Head':1-t,'Lip'+('L' if x<0 else 'R'):t}

    b.use(lipweights)
    half=.036 if man else .033
    opening=[]
    for j in range(15):
        u=(j-7)/7
        x=half*u
        base=1.434+(.005 if name in ("Mila","Bela","Lea") else .0028)*u*u+u*.0004
        z=contour(x,base)+.0041
        opening += [(x,base-.002*(1-u*u),z),(x,base+.0013*(1-u*u),z)]
    b.solid(opening,[(i,i+2,i+3,i+1) for i in range(0,28,2)],'552032')
    for lower in (True,False):
        pts=[];radii=[]
        for j in range(11):
            u=(j-5)/5
            x=(half+.001)*u
            y=1.434+u*.0004+(.005 if name in ("Mila","Bela","Lea") else .0028)*u*u
            y+=(-.0038 if lower else .0018+.0022*bell((abs(u)-.32)/.21))*(1-u*u)
            pts.append((x,y,contour(x,y)+.0038))
            radii.append(.0008+.0026*(1-u*u))
        b.pipe(pts,radii,mix(lip,skin,.29) if lower else lip,6)
    b.use('Jaw')
    b.pipe([(-.016,1.43,.125),(-.003,1.429,.128),(.011,1.43,.126)],
           [.0001,.001,.0001],mix(IVORY,skin,.37),5)
    coiffure(p,hair,hair_light,coat,trim,style,face_width,elder)


def coiffure(p,hair,shine,coat,trim,style,width,elder):
    b=p.skin.use('Head')
    name=p.name
    # The hairline slopes down to the nape, curls, cloth and embroidery
    # follow that contour instead of forming a horizontal helmet.
    def sweep(a,u,margin=0):
        edge_y=1.513+.081*cos(a)+.008*sin(3*a+.3)
        angle=math.asin(clamp((edge_y-1.41)/.31)*2-1)
        v=angle+(pi*.5-angle)*u
        ry=.16+margin
        return V(((.132*width+margin)*sin(a)*cos(v),
                  1.565+ry*sin(v)+.007*sin(a+.7)*cos(v),
                  -.021+(.155+margin)*cos(a)*cos(v)-.018*sin(v)))
    b.tube([[sweep(i*TAU/26,u) for i in range(26)] for u in (0,.12,.31,.52,.79,.981)],hair)
    # Large directional locks and lower hair masses.
    for k,s in SIDES:
        b.pipe([(k*.101,1.602,.065),(k*.117,1.559,.051),(k*.117,1.49,.035),
                (k*.104,1.463,.042)], [.029,.026,.015,.003],hair,7)
        b.pipe([(k*.104,1.581,.082),(k*.119,1.556,.07),(k*.121,1.499,.045)],
               [.002,.004,.0002],shine,5)
        b.pipe([(k*.082,1.549,-.103),(k*.093,1.481,-.098),(k*.08,1.42,-.084),
                (k*.061,1.372,-.067)],[.047,.042,.037,.005],hair,8)
    # Hair tucked under a scarf or cap is swept sideways below the binding.
    tied=style in ('kerchief','bonnet','boat')
    tilt=-1 if name in ('Zora','Pavol','Tana','Iva','Tea','Niko') else 1
    for i in range(3 if tied else 5):
        a=.052*i
        pts=[(.063-a*.38,1.664-.061*a,.063+a*.1),(.025-a*.51,1.626-.071*a,.118),
             (-.026-a*.42,1.59+.007*i,.134-.047*a),(-.078-a*.107,1.584+.007*i,.103),
             (-.115,1.55+.01*i,.048)]
        if tied:
            pts=[(.086,1.58+.002*i,.09),(.037,1.597+.003*i,.113),
                 (-.021,1.58+.007*i,.13),(-.084,1.57+.006*i,.106),(-.115,1.526+.008*i,.04)]
        pts=[(x*tilt,y,z) for x,y,z in pts]
        tint=mix(hair,shine,.67 if elder and i==1 else i*.087)
        b.pipe(pts,[.016,.016,.013,.012,.002] if tied else [.023,.024,.016,.018,.002],tint,7)
        if i%2==0:
            b.pipe([V(t)+V((0,.003,.015)) for t in pts[1:-1]],[.001,.0024,.0003],shine,5)
    if not tied:
        b.pipe([(.047*tilt,1.629,.093),(.063*tilt,1.597,.119),(.073*tilt,1.573,.111),(.062*tilt,1.564,.111)],
               [.018,.017,.007,.0008],hair,7)
    if style in ('beard','grey','surveyor','hat') or name=='Vilo':
        length={'beard':.092,'grey':.119,'surveyor':.05,'hat':.02}.get(style,.0)
        if length>0:
            b.use('Jaw')
            for j in range(-4,5):
                x=j*.021;z=.112-.045*(j/4)**2
                paint=mix(hair,shine,.28 if j%3==0 else .04)
                b.pipe([(x*1.22,1.419+.054*abs(j)/4,z-.006),(x,1.398+.028*abs(j)/4,z),
                        (x*.92,1.368,z-.01),(x*.61,1.367-length*(1-(j/4)**2*.81),z-.045)],
                       [.013,.024,.021,.0021],paint,6)
        b.use('Head')
        for k,s in SIDES:
            b.pipe([(0,1.452,.126),(k*.031,1.448,.126),(k*.055,1.435,.11),
                    (k*.074,1.426,.095),(k*.076,1.433,.09)],[.005,.011,.01,.004,.001],hair,7)
    if style in ('kerchief','bonnet','boat'):
        cloth=coat if style!='bonnet' else IVORY
        edgepaint=GOLD if style!='bonnet' else '739349'
        def scarf(a,u):
            ca,sa=cos(a),sin(a)
            r=cos(u*pi*.5)
            angle=.071*ca-.013*sa
            return V((.155*width*r*sa-.012*u,
                1.544+.207*sin(u*pi*.5)+angle*r*r-.004*sin(a*5)*r,
                -.015+.186*r**.84*ca-.058*u))
        b.tube([[scarf(i*TAU/30,u) for i in range(30)] for u in (0,.08,.28,.59,.79,.97)],cloth)
        b.pipe([scarf(i*TAU/30,.018) for i in range(31)],.0046,edgepaint,5)
        for i in range(-8,9):
            knot=scarf(i*.195,.093)+V((sin(i*.195),.25,cos(i*.195)))*.003
            b.oval(knot,(.0052,.006,.0052),edgepaint if i%2==0 else IVORY,5,3)
        b.pipe([scarf(i*TAU/30,.147) for i in range(31)],.0031,mix(cloth,CREAM,.45),5)
        for k,_ in SIDES:
            b.pipe([(k*.122,1.584,.072),(k*.146,1.543,-.021),(k*.109,1.476,-.108),(.054,1.45,-.151)],
                   [.013,.019,.015,.013],cloth,6)
        b.oval((.055,1.452,-.165),(.044,.041,.039),edgepaint,8,4)
        b.pipe([(.055,1.443,-.166),(.069,1.364,-.179),(.112,1.313,-.159)],
               [.034,(.042,.029),.008],cloth,6)
    elif style in ('cap','hat','guard','ranger','surveyor'):
        wide=style in ('hat','ranger')
        radius=.25 if wide else .162
        base=OAK if wide else SLATE if style=='guard' else coat
        b.loft((0,1.626,-.013),[(-.009,radius,radius,0,.013),(.005,radius,radius,0,.014),
            (.013,.146,.175),(.063,.141,.161,0,-.013),(.103,.109,.126,.024,-.041),
            (.121,.052,.082,.041,-.052)],base,20)
        b.loft((0,1.636,-.013),[(0,.15,.182),(.022,.148,.173,0,-.006)],LEATHER if wide else trim,20)
        b.ring((.074,1.651,.144),Z,.022,.005,GOLD,10)
    else:
        for i in range(10):
            a=i*TAU/10
            b.pipe([sweep(a-.17*u,u,.004) for u in (.15,.36,.62,.81,.94)],
                   [.0006,.0023,.003,.002,.001],shine,5)
        if name in ('Tea','Ruza'):
            b.oval((.02,1.69,-.135),(.097,.084,.093),hair,13,7)
            for i in range(3):
                b.ring((.023,1.687,-.139),V((.25*i,1,.2)),.089-i*.005,.006,shine,16)
            b.pipe([(-.136,1.668,-.14),(.125,1.729,-.112)],.007,BRASS,7)
        if name in ('Lea','Ada'):
            p.bone('Braid','Head',(-.045,1.505,-.136),(-.092,1.302,-.21))
            p.bone('BraidEnd','Braid',(-.092,1.302,-.21),(-.149,1.102,-.239))
            b.use(lambda x,y,z:joint('BraidEnd','Braid',edge(y,1.263,1.354)))
            for j in range(13):
                k=-1 if j%2==0 else 1
                b.oval((-.057-.0074*j+.017*k,1.505-j*.031,-.154-.009*j),
                    (.042-.0016*j,.047-.0011*j,.039-.001*j),hair if k<0 else mix(hair,shine,.54),8,4)
            b.loft((-.145,1.118,-.267),[(-.012,.03,.031),(.016,.039,.037)],GOLD,9)
            b.pipe([(-.143,1.109,-.266),(-.166,1.066,-.27),(-.139,1.028,-.286)],[.021,.031,.002],hair,7)
    b.use('Head')
    if name in ('Tea','Pavol'):
        for k,s in SIDES:
            b.ring((k*.053,1.511,.129),Z,.039,.0026,BRASS,22)
            b.pipe([(k*.089,1.519,.128),(k*.128,1.532,.012)],.0024,BRASS,5)
        b.pipe([(-.015,1.515,.132),(0,1.519,.146),(.015,1.515,.132)],.0026,BRASS,6)
    if name=='Mila':
        for j in range(7):
            a=TAU*j/7
            b.oval((-.117+.013*cos(a),1.608+.013*sin(a),.111),
                   (.007,.008,.005),IVORY,5,3)
        b.oval((-.117,1.608,.116),(.009,.009,.006),BRASS,6,4)
    if name=='Ruza':
        b.loft((0,1.618,-.018),[(-.007,.145,.167),(.029,.143,.158)],LEATHER,19)
        for k in (-1,1):
            b.pipe([(k*.054,1.625,.121),(k*.054,1.625,.149)],.039,SLATE,16,ref=Y)
            b.ring((k*.054,1.625,.151),Z,.039,.006,BRASS,18)
            b.pipe([(k*.054,1.625,.148),(k*.054,1.625,.152)],.031,GLASS,16,ref=Y)
            b.pipe([(k*.054-.02,1.631,.153),(k*.054-.006,1.644,.153)],.0037,IVORY,5)
    if name=='Ada':
        b.loft((0,1.617,-.019),[(-.004,.145,.164),(.014,.148,.169),(.035,.142,.163)],'ab3b2a',24)
        for dy in (.003,.029):
            b.loft((0,1.617+dy,-.019),[(0,.149,.17),(.004,.149,.17)],'e8b857',24)
        for i in range(9):
            u=.78+.126*i
            b.oval((-.148*sin(u),1.633,-.019+.171*cos(u)),(.004,.006,.004),IVORY,5,3)
        b.pipe([(-.125,1.63,.068),(-.153,1.714,.054),(-.186,1.781,-.003),(-.211,1.813,-.049)],
            [.009,(.028,.018),(.021,.014),.001],CREAM,6)
        b.pipe([(-.125,1.63,.081),(-.156,1.714,.076),(-.208,1.806,-.04)],[.004,.003,.001],GOLD,6)
        b.ring((-.093,1.634,.117),Z,.023,.005,BRASS,12)
        b.oval((-.093,1.634,.117),(.017,.017,.007),GLASS,8,4)
        # Barbs form two combs on either side of the quill.
        for i in range(6):
            u=i/5
            v=V((-.137-.043*u,1.666+.107*u,.083-.073*u*u))
            for k,_ in SIDES:
                b.pipe([v,v+V((.011*k-.003,.016,.004*k-.006)),v+V((.019*k-.012,.028,.009*k-.016))],
                    [.003,.005-.002*u,.0008],IVORY if i%2==0 else 'dfc68f',5)
