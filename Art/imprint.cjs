// Original two-colour block prints for Vetrisko. Run with Node and @napi-rs/canvas.
// Only source coordinates and seeded ink grain are used. No fonts or bitmaps are read.
const { createCanvas, Path2D } = require('@napi-rs/canvas')
const fs = require('node:fs')
const path = require('node:path')
const out=process.argv[2]||path.join(__dirname,'../Assets/Vetrisko/Interface/Press')
fs.mkdirSync(out,{recursive:true})
const dark='#102329',deep='#0e1e26',pine='#21504e',sea='#41766b',sun='#ffce7e',wax='#b33d27',red='#9d311d',gold='#e4a95c',white='#ffedc5'
let seed=3798439, p
const rand=()=>((seed=(Math.imul(seed,1664525)+1013904223)>>>0)/4294967296)
function print(name,w,h,ss,draw){
  const c=createCanvas(w*ss,h*ss)
  p=c.getContext('2d')
  p.scale(ss,ss)
  p.lineCap='round'
  p.lineJoin='round'
  p.save()
  draw(w,h)
  p.restore()
  const data=c.toBuffer('image/png')
  const file=path.join(out,name+'.png')
  fs.writeFileSync(file,data)
  if(!fs.readFileSync(file).equals(data))throw new Error(name)
  console.log(name,c.width,c.height,data.length)
}
function pathInk(d,fill,stroke,width=1){
  const line=new Path2D(d)
  if(fill){p.fillStyle=fill;p.fill(line)}
  if(stroke){p.lineWidth=width;p.strokeStyle=stroke;p.stroke(line)}
}
function draw(x,y,scale,act,angle=0){
  p.save(); p.translate(x,y); p.rotate(angle); p.scale(scale,scale); act(); p.restore()
}
function oval(x,y,rx,ry,c,edge,width=1){
  p.beginPath()
  p.ellipse(x,y,rx,ry,0,0,Math.PI*2)
  if(c){p.fillStyle=c;p.fill()}
  if(edge){p.strokeStyle=edge;p.lineWidth=width;p.stroke()}
}
function rect(x,y,w,h,c){p.fillStyle=c;p.fillRect(x,y,w,h)}
function linear(x,y,s,t,stops){
  const g=p.createLinearGradient(x,y,s,t)
  for(const [a,b] of stops)g.addColorStop(a,b)
  return g
}
function flecks(w,h,n,c){
  p.save()
  p.fillStyle=c
  for(let i=0;i<n;i++){
    const a=rand(),r=rand()
    p.globalAlpha=.05+r*.14
    p.fillRect(rand()*w,rand()*h,a<.14?4+rand()*12:.45+rand()*2,.45+rand()*.63)
  }
  p.restore()
}
const tree=(x,y,k,col,tint=null)=>draw(x,y,k,()=>{
  pathInk('M-1 0L-1 -5 -8 -4 -4 -11 -7 -10 -3 -17 -5 -16 0 -29 4 -17 3 -18 6 -10 3 -11 8 -4 1 -5 1 0Z',col)
  if(tint)pathInk('M0 -27 L-2 -18 0 -19 -4 -12 0 -14 -5 -6 0 -9Z',tint)
})
function rotor(){
  for(let i=0;i<4;i++)draw(0,0,1,()=>{
    pathInk('M-1 -2 L-1 -39 8 -37 6 -14 1 -13 1 -3Z',deep,gold,1)
    pathInk('M1 -37 L6 -36 5 -16 1 -16Z',white)
    for(let k=19;k<36;k+=4)pathInk('M1 -'+k+'h5',null,dark,1)
  },i*Math.PI/2)
  oval(0,0,5,5,deep,sun,1.3)
  oval(0,0,2.4,2.4,white)
}
print('Sails',86,86,4,()=>draw(43,43,1,rotor,-.24))
print('Seal',320,146,3,()=>{
  p.translate(160,0)
  const g=linear(0,12,0,128,[[0,white],[.5,sun],[1,gold]])
  oval(0,76,62,62,deep,sun,1.3)
  oval(0,76,58,58,g)
  for(let a=-12;a<=12;a++){
    draw(0,76,1,()=>pathInk(a%2?'M0 -65L1 -69 0 -72 -1 -69Z':'M0 -64L1 -71 0 -78 -1 -71Z',sun),a*.118)
  }
  p.save()
  p.beginPath();p.arc(0,76,58,0,Math.PI*2);p.clip()
  for(let y=59;y<119;y+=4)rect(-59,y,118,1,'#da8753')
  for(let i=0;i<13;i++)rect(-54+rand()*65,25+rand()*38,rand()*32+8,.7,white)
  pathInk('M-65 99L-55 86 -36 70 -25 81 -19 78 -9 83 13 77 17 81 30 65 34 68 45 53 60 81 65 90 60 137H-60Z','#b55f3a')
  pathInk('M-57 89L-36 70 -45 83 -38 80 -42 86 -36 83 -41 89ZM45 53L40 72 46 69 37 78 39 69 28 79Z',white)
  pathInk('M-62 76L-51 93 -33 90 -24 96 -20 98 0 91 23 98 40 95 59 82 66 138H-60Z',pine)
  for(let i=-58;i<59;i+=4)if(Math.abs(i)>22)tree(i,110-rand()*12,rand()*.7+.38,deep)
  pathInk('M-18 105 L-12 65 13 65 18 105Z',white,dark,2)
  pathInk('M2 101 L4 67H12L16 105Z',gold)
  pathInk('M-18 66L-7 54 4 52 16 62 19 67 5 69Z',deep,sun,1)
  pathInk('M-7 106V92 Q-3 85 1 92L2 106M4 76H9V84H4Z',deep)
  pathInk('M-60 105Q-34 96 -21 103Q-10 100 8 103 Q27 102 53 98 L61 140H-61Z',deep)
  pathInk('M-1 104 Q-26 107 -3 111 T-21 124 Q27 114 2 110 Q-16 108 -1 104Z',gold)
  p.restore()
  for(const s of [-1,1]){
    p.save();p.scale(s,1)
    pathInk('M24 128 Q58 123 77 97 Q94 80 114 91 Q88 88 78 102 Q51 132 24 128Z',sun)
    pathInk('M35 128 Q48 132 70 114 Q92 92 126 100 S155 75 140 86 Q132 93 141 93',null,white,1.5)
    pathInk('M51 137 Q56 119 73 118 Q65 129 51 137ZM67 120Q73 107 83 107L83 109Q76 118 67 120ZM80 110Q91 99 104 104Q96 108 80 110ZM59 108Q59 88 70 81L70 85Q71 96 59 108ZM74 92Q77 75 92 71Q85 86 74 92ZM89 84Q103 70 114 79Q110 82 89 84Z',gold)
    pathInk('M118 74L122 67 125 74 122 81Z M129 104L132 100 135 104 132 108Z',white)
    p.restore()
  }
})
print('Frost',256,256,1, (w,h)=>{
  rect(0,0,w,h,linear(0,0,0,h,[[0,'#0e202bc9'],[.22,'#1d252c69'],[.46,'#172a3100'],[.60,'#19243016'],[.94,'#0b2028ec'],[1,'#0b2028ff']]))
  const g=p.createRadialGradient(128,78,2,128,78,91)
  g.addColorStop(0,'#14273388');g.addColorStop(1,'#14273300')
  rect(0,0,w,h,g)
})
print('Veil',256,128,1,(w,h)=>{
  rect(0,0,w,h,linear(0,0,0,h,[[0,'#09181e76'],[.2,'#0c182200'],[.65,'#09171d00'],[1,'#0f1d26ad']]))
})
print('Pigment',196,64,2,(w,h)=>{
  const wash=linear(0,0,w,0,[[0,'#0e222bdc'],[.68,'#13232be1'],[1,'#16212a00']])
  for(let i=0;i<1100;i++){
    const y=rand()*h
    p.globalAlpha=Math.min(.38,Math.min(y,h-y)*.06)
    rect(0,y,w-rand()*40,.8+rand()*1.8,wash)
  }
})
print('Rag',410,66,2,(w,h)=>{
  for(let s=0;s<2;s++){
    p.save()
    if(s){p.translate(w,h);p.rotate(Math.PI)}
    pathInk('M0 6 L200 3 227 7 206 57 1 61 24 32Z',red,sun,1.45)
    p.restore()
  }
  rect(57,6,297,54,linear(57,0,354,0,[[0,red],[.45,wax],[1,red]]))
  pathInk('M9 10L47 10 54 17 60 10H350L356 17 363 10H401M9 56L47 56 54 49 60 56H350L356 49 363 56H401',null,gold,1)
  for(let x of [54,356])draw(x,33,1,()=>{
    pathInk('M0 -14L3 -4 14 0 3 4 0 14 -3 4 -14 0 -3 -4Z',sun)
    oval(0,0,3,3,red)
  })
  flecks(w-60,h,350,white)
})
print('Folio',512,344,1,(w,h)=>{
  rect(0,0,w,h,linear(0,0,0,h,[[0,'#233c40'],[.3,'#182d32'],[1,'#13252a']]))
  flecks(w,h,9500,'#63887b')
  for(let x=-h;x<w;x+=5)pathInk('M'+x+' 0 l'+h+' '+h,null,'#7197950a',.6)
  for(let i of [1,6]){
    p.strokeStyle=i===1?gold:'#976c42';p.lineWidth=1;p.strokeRect(i+.5,i+.5,w-2*i-1,h-2*i-1)
  }
  for(const a of [1,-1])for(const b of [1,-1]){
    p.save()
    p.translate(a>0?0:w,b>0?0:h);p.scale(a,b)
    pathInk('M3 42 L3 3H44L32 10 15 10 10 15 10 31Z',deep,gold,1)
    pathInk('M8 8L22 11 12 12 11 22Z M7 39L10 43 7 47 4 43Z M39 7L43 4 47 7 43 10Z',sun)
    p.restore()
  }
})
print('Paper',362,270,1,(w,h)=>{
  rect(0,0,w,h,linear(0,10,12,h,[[0,'#f4dfb1'],[.6,'#ebd1a2'],[1,'#d7b583']]))
  flecks(w,h,4200,'#714931')
  for(let i=0;i<35;i++)rect(0,rand()*h,w,1,'#fff3d520')
  p.strokeStyle='#89633e';p.lineWidth=1;p.strokeRect(4.5,4.5,w-9,h-9)
  p.strokeStyle='#b1905e';p.strokeRect(7.5,7.5,w-15,h-15)
})
// The plate is 258 x 222 m. The affine transform below is shared with Survey.cs.
// It never contains the player's position, bridge state, objective or discoveries.
print('Cartograph',258,222,4,(w,h)=>{
  const wave='#8db4a0',shore='#a58551',rock='#82533d',moss='#97754a',river='#527c76',ochre='#eece8f'
  const land='M14 96Q43 102 80 98L94 99 114 99 124 98 133 98 154 101 Q203 98 244 99 L242 112 Q247 124 242 132 L245 148 243 186 213 202 201 201 169 206 148 203 129 206 110 202 60 205 14 200 11 173 17 157 12 138 16 127Z'
  const north='M93 19L102 16 114 19 123 15 139 18 153 15 163 16 165 49 161 59 164 83 152 85 146 81 135 84 127 82 114 84 94 82 96 63 92 54 96 41Z'
  rect(0,0,w,h,river)
  for(let i=0;i<470;i++){
    const x=rand()*w,y=rand()*h
    draw(x,y,rand()*.5+.4,()=>pathInk('M-3 0L0 -1 3 0 7 -1 11 0',null,wave,.7))
  }
  for(const d of [north,land]){
    for(const [w,c] of [[9,'#689991'],[6,wave],[4,river],[2.5,white],[1.3,rock]])pathInk(d,ochre,c,w)
    p.save()
    p.clip(new Path2D(d))
    pathInk('M8 88L112 84Q128 106 86 122Q101 153 81 180T78 220H4Z','#d4a972')
    pathInk('M158 92Q145 103 154 136T143 178Q164 199 192 179L249 152 250 86Z','#b7af70')
    pathInk('M228 222L166 219Q198 207 201 194T227 179Q234 163 244 171L252 209Z',river,shore,.8)
    pathInk('M97 37Q120 28 142 30T167 22L167 14 90 9Z','#cc9965')
    for(let i=0;i<260;i++){
      const x=rand()*w,y=rand()*h
      draw(x,y,rand()*.7+.25,()=>pathInk('M-2 0 Q0 -1 5 -1 M-2 1L0 1',null,'#ad824c',.48))
    }
    p.restore()
  }
  function hill(x,y,n){
    draw(x,y,n,()=>{
      pathInk('M-9 1Q-6 -3 -1 -12L2 -15 5 -8 12 0',ochre,rock,.75)
      pathInk('M2 -14 L4 -8 10 -1 2 -3 -1 -2 1 -7 -3 -6Z',moss)
      pathInk('M-3 -5L-6 0 M-1 -5L-4 0M3 -12L6 -6 M4 -7L9 0',null,rock,.42)
      pathInk('M2 -14L4 -9 3 -8 1 -10 -3 -7Z',white)
    })
  }
  for(const d of [[109,28,1.1],[127,25,1.2],[148,30,1.5],[158,38,.68],[103,48,.85],[153,57,.8],[109,69,1.4],[37,110,1.1],[64,104,1.5],[85,112,1.2],[93,119,.75],[27,132,.95],[36,149,1.55],[51,147,1.3],[36,159,.87],[100,196,.7],[137,100,.9],[213,102,.6],[230,111,1.15]])hill(...d)
  for(const [x,y,wid,hei,n] of [[155,105,49,32,31],[207,121,26,32,30],[153,147,28,16,10],[80,166,19,21,11],[95,105,19,25,7],[102,59,46,19,15],[31,172,18,22,10]]){
    const woods=Array.from({length:n},()=>[x+rand()*wid,y+rand()*hei])
    for(const [a,b] of woods.sort((u,v)=>u[1]-v[1]))tree(a,b,.14+rand()*.22,pine,sea)
  }
  for(const d of ['M50 119Q56 129 72 136T91 149Q116 150 119 138L126 162 133 176','M126 162Q132 132 129 102L129 73Q140 58 129 39','M126 162Q154 156 160 160Q164 142 180 127T206 110','M160 160Q175 163 198 181','M72 136Q56 165 60 182']){
    pathInk(d,null,'#98573a',1.9)
    pathInk(d,null,white,1.1)
  }
  const house=()=>{pathInk('M-4 0V-5L-1 -8 4 -5 5 0Z',white,rock,.65);pathInk('M-6 -4L-1 -9 3 -9 7 -4H2L-1 -7Z M-2 0V-4H0V0Z',wax)}
  for(const a of [[112,157,.9],[142,158,1],[144,169,.7],[115,173,.76],[181,124,.7],[75,133,.78],[197,177,.8]])draw(...a,house)
  draw(119,138,.84,()=>{
    pathInk('M-7 0L-4 -14 -7 -15 0 -21 7 -15 5 -14 7 0Z',white,rock,.95)
    draw(0,-14,.27,rotor,.6)
  })
  for(const [x,y] of [[129,39],[50,119],[206,110]]){
    draw(x,y,1,()=>{
      pathInk('M-5 0L-4 -14 5 -14 6 0Z',white,rock,.85)
      pathInk('M-7 -14L0 -24 7 -14Z',wax,rock,.8)
      pathInk('M-2 0V-5Q0 -7 2 -5V0M-1 -9V-12H1V-9Z',rock)
    })
  }
  for(let i=0;i<8;i++)draw(60,182,.7,()=>pathInk('M-2 -10V-15H2V-10Z',white,rock,1),i*Math.PI/4)
  draw(44,49,1,()=>{
    oval(0,0,20,20,null,white,.6)
    oval(0,0,16,16,null,white,.45)
    for(let i=0;i<8;i++)draw(0,0,i%2===0?1:.56,()=>{
      pathInk('M0 -25L5 0H-5Z',i===0?red:dark,white,.7)
      pathInk('M0 -25L4 0H0Z',white)
    },i*Math.PI/4)
    oval(0,0,4,4,red,white,.7)
    pathInk('M-2 -28V-35L2 -28V-35',null,white,1)
  })
  draw(208,52,.9,()=>{
    pathInk('M-23 0Q-7 -8 -2 -1Q3 -13 14 -10Q4 -6 -1 2Q-8 -4 -23 0Z',white)
    draw(18,9,.63,()=>pathInk('M-23 0Q-7 -8 -2 -1Q3 -13 14 -10Q4 -6 -1 2Q-8 -4 -23 0Z',white))
    draw(-21,13,.4,()=>pathInk('M-23 0Q-7 -8 -2 -1Q3 -13 14 -10Q4 -6 -1 2Q-8 -4 -23 0Z',white))
  })
  flecks(w,h,3500,'#5b402c')
})

// Raster fallback for renderer variants that reject an SVG in a style sheet.
// 6x the viewBox keeps the inventory art sharp even at 4K.
const glyphs=path.join(__dirname,'../Assets/Vetrisko/Interface/Icons')
for(const file of fs.readdirSync(glyphs).filter(f=>f.endsWith('.svg')).sort()){
  const source=fs.readFileSync(path.join(glyphs,file),'utf8')
  const d=source.match(/<path d="([^"]+)"/)?.[1]
  if(!d||!source.includes('viewBox="0 0 24 24"')||!source.includes('stroke-width="2"'))throw new Error(file)
  print('Glyph'+file.slice(0,-4),24,24,6,()=>pathInk(d,null,'#fff',2))
}

// Simplified mill on a setting sun. Strong silhouettes at 16, 24 and 32 pixels.
print('Waypoint',128,128,4,()=>{
  oval(64,64,62,62,deep,sun,2)
  oval(64,64,56,56,linear(0,12,0,124,[[0,white],[.5,sun],[1,wax]]))
  p.save()
  p.beginPath()
  p.arc(64,64,56,0,Math.PI*2)
  p.clip()
  for(let y=56;y<104;y+=4)rect(0,y,128,.8,'#d15730')
  pathInk('M0 75L9 67 22 78 35 65 64 79 82 73 108 55 126 80V126H0Z',red)
  pathInk('M0 83L26 81 44 75 83 92 126 73V124H0Z',pine)
  for(const s of [-1,1])draw(64+40*s,100,1,()=>{tree(0,0,1.3,deep);tree(-10*s,1,.74,deep)})
  pathInk('M42 101L49 53 79 53 87 101Z',white,deep,3)
  pathInk('M65 98L67 54H77L85 97Z',gold)
  pathInk('M40 57L63 37 88 57Z',deep)
  pathInk('M58 103V86Q64 79 70 86V103',deep)
  pathInk('M7 100Q33 90 60 97 Q92 85 120 103 L134 130H-6Z',deep)
  draw(64,54,1.22,rotor,-.33)
  pathInk('M72 96Q43 102 66 105Q81 107 49 116 Q92 109 73 104Q56 101 72 96Z',sun)
  p.restore()
})

// The cover is a working camera view. Keep the centre clear for the mill.
print('Twilight',360,160,1,(w,h)=>{
  rect(0,0,w,h,linear(0,0,w,0,[[0,'#111a25e6'],[.27,'#111923aa'],[.44,'#12233347'],[.62,'#14233500']]))
  rect(0,0,w,h,linear(0,0,0,h,[[0,'#13273870'],[.29,'#14233500'],[.57,'#1b243100'],[1,'#0e202bc4']]))
})

// A twin scroll with the coloured slip of glass that holds the journal together.
print('Clasp',248,38,3,()=>{
  for(const s of [-1,1]) {
    p.save()
    p.translate(124,19)
    p.scale(s,1)
    pathInk('M14 0H120M17 4C29 8 42 -3 56 6Q43 1 36 7Q28 13 17 4Z',null,gold,1.3)
    pathInk('M15 -7C34 -19 48 -3 76 -7Q55 -2 48 -4Q22 -11 15 -7Z',sun)
    pathInk('M66 4L82 3L97 5L80 6Z',gold)
    pathInk('M108 0L114 -3L120 0L114 3Z',sun)
    p.restore()
  }
  pathInk('M124 1L137 19L124 37L111 19Z',deep,gold,1.8)
  pathInk('M124 6L133 19L124 32L115 19Z','#4aafad',white,.8)
  pathInk('M124 6L124 19L115 19ZM124 19L124 32L133 19Z',white)
})
