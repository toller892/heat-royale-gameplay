import camera
from edit import *
import sys,time,numpy as np,glob,functools
sys.path.append(str(base/'work/still07/detect/lib/python3.11/site-packages'))
import cv2 as cv
cv.setNumThreads(2); cv.ocl.setUseOpenCL(False)
W,H=1920,1080
cache=functools.lru_cache
def clamp(x):return min(1,max(0,x))
def smooth(x):
 x=clamp(x);return x*x*(3-2*x)
def fads(t,seq):
 return sum(u*exp(-(t-a)/d) for a,u,d in seq if 0<=t-a<6*d)
shake=[(4.4,11,.18),(6.2,28,.18),(7.2,5,.21),(8,14,.17),(9.64,5,.11),(12.2,4,.11),(13.0,4,.11),(13.76,6,.11),(14.6,5,.1),(15.7,19,.17),(16.8,19,.13),(17.39,8,.11),(17.93,6,.21),(19.5,7,.17),(20,23,.21),(21.94,9,.09),(22.93,7,.12),(24.15,11,.13),(24.88,22,.13),(28.45,24,.32),(33.62,10,.32),(35.88,6,.16),(37.28,33,.23),(39.5,8,.2),(40.5,14,.13),(41.78,19,.17),(42.4,16,.18),(43.9,24,.22),(53.333,24,.21)]
flash=[(3.79,.13,.115),(6.2,.68,.11),(8,.34,.1),(12.2,.13,.055),(13.0,.10,.06),(13.765,.2,.064),(15.70,.22,.078),(16.86,.30,.043),(20,.55,.064),(20.8,.21,.06),(22.01,.31,.062),(23.93,.14,.065),(24.89,.137,.08),(25.17,.18,.059),(28.43,.33,.148),(33.68,.117,.17),(37.37,.38,.108),(39.2,.09,.076),(40.07,.25,.1),(41.8,.20,.14),(42.4,.39,.11),(43.9,.53,.1),(53.333,.63,.119)]
numfont=str(R/'Score.ttf'); eng=str(R/'Body.ttf')
zhfont=glob.glob('/System/Library/AssetsV2/com_apple_MobileAsset_Font8/*/AssetData/PingFang.ttc')[0]
@cache(200)
def glyph(txt,size,track,font,stroke=0,italic=0):
 f=ImageFont.truetype(zhfont if font=='zh' else font,size,index=11 if font=='zh' else 0)
 canvas=Image.new('L',(max(100,round(sum(f.getlength(c)+track for c in txt))+42),size*2+20))
 x=14
 d=ImageDraw.Draw(canvas)
 for c in txt:
  d.text((round(x),4),c,255,font=f,stroke_width=stroke,stroke_fill=255)
  x+=f.getlength(c)+track
 m=np.array(canvas.crop(canvas.getbbox()))
 if italic:m=cv.warpAffine(m,np.float32([[1,-italic,m.shape[0]*italic],[0,1,0]]),(m.shape[1]+round(m.shape[0]*italic)+1,m.shape[0]),flags=cv.INTER_CUBIC)
 return cv.cvtColor(m,cv.COLOR_GRAY2BGR)
def paint(img,mask,cx,cy,color,alpha=1,shadow=True,sz=1.):
 if alpha<=0:return
 if sz!=1:mask=cv.resize(mask,(0,0),fx=sz,fy=sz,interpolation=cv.INTER_LANCZOS4)
 h,w=mask.shape[:2];x,y=round(cx-w/2),round(cy-h/2)
 if x<0 or y<0 or x+w>W or y+h>H:return
 if shadow:
  q=cv.GaussianBlur(cv.copyMakeBorder(mask,12,12,12,12,cv.BORDER_CONSTANT), (25,25),3.65)
  dest=img[y-8:y+h+16,x-12:x+w+12];cv.subtract(dest,cv.multiply(dest,q,scale=.94*alpha/255),dest)
 dest=img[y:y+h,x:x+w]
 cv.add(dest,cv.multiply(cv.subtract(np.broadcast_to(np.asarray(color,np.float32),mask.shape).copy(),dest,dtype=cv.CV_32F),mask,scale=alpha/255,dtype=cv.CV_32F),dest,dtype=cv.CV_8U)
# Hand placed title/subtitle strip
def subtitle(img,t):
 for ta,tb,txt in subs:
  if ta<=t<tb:
   env=min(smooth((t-ta+.015)/.094),smooth((tb-t+.01)/.1))
   paint(img,glyph(txt,48,4,'zh'),960,1000+4*(1-env),(242,249,255),env)
def heat(img,t):
 # A diegetic heating meter, anchored to Summer's wrist alarm
 if not 17.9<=t<20.8:return
 u=clamp((t-17.9)/2.05);hit=t>=19.99
 val=round(np.interp(u,[0,.29,.48,.65,.81,.92,1],[67,74,78,86,92,98,100]))
 opacity=min(smooth((t-17.90)/.19),smooth((20.81-t)/.109))
 x=1514 if hit else 1514
 w=780
 ramp=np.minimum(1,np.maximum(0,(np.arange(w)/w-.012)*2.36))
 win=img[:,W-w:]
 cv.multiply(win,np.broadcast_to((1-.64*opacity*ramp[None,:,None]).astype('f'),win.shape).copy(),win,dtype=cv.CV_8U)
 orange=(49,107,255); white=(223,244,255); teal=(206,234,212)
 label='过 热 淘 汰' if hit else '实 时 体 温'
 # Thin indexed scale / reference maximum
 paint(img,glyph(label,45,5,'zh',1),x,377,(78,165,255) if hit else white,opacity)
 paint(img,glyph('%d°C'%val,235,-3,numfont,0,.105),x,547,(58,100+int(121*(1-u)),255) if not hit else (229,250,255),opacity,True,1+(.092*exp(-13*(t-20)) if hit else 0))
 for i in range(41):
  k=1 if i/40<=val/100 else .23
  px=x-242+i*12;h=32 if i%5==0 else 19
  img[713-h:713,px:px+6]=np.uint8(np.array(orange if i>34 else white)*k*opacity)
def closing(img,t):
 if t<53.33:return
 u=t-53.333333
 e=smooth((u-.275)/.55)
 a=smooth((u-.78)/.48)
 # Lower third is held clear of the game's brush lettering.
 paint(img,glyph('为一场雨而战',52,17,'zh',1),960,763+11*(1-e),(223,248,255),e)
 paint(img,glyph('macOS    /    WINDOWS',31,5,eng),960,855+9*(1-a),(201,231,255),a)
 paint(img,glyph('THE SUMMONING   /   SCOTT BUCKLEY    •    CC BY 4.0    •    WWW.SCOTTBUCKLEY.COM.AU',23,2,eng),960,1013,(199,208,211),.95*a)
def decorate(img,t,k):
 rain=k in ('Drop','Question','Ripple','Release','Awake','Title')
 fire=k in ('Sun','Eclipse','Drive','Oath','Fight','Locked','Resolve','Title','StartingLine','Alarm','Breathe','Promise')
 if not rain and not fire:return
 n=int(t*30)
 l=np.zeros((540,960,3),np.uint8)
 if fire:
  scale=.66 if k not in ('Title','Breathe','Resolve','Oath','Sun','Alarm') else 1
  for i,(x,y,z,p) in enumerate(particles[:int(128*scale)]):
   q=(y-t*(.026+z**3*.178))%1
   b=(x+t*.022*z+.024*sin(2*t+18*p))%1
   if k=='Title' and b>.56:continue
   if .22<b<.78 and .23<q<.68 and i%6:continue
   a=(sin(p*39+t*4)*.35+.65)*(.24+z*.7)
   m=int(1+5*z**4);col=(int(55*a),int((80+90*p)*a),int(240*a))
   xx=int(b*960);yy=int(q*540)
   cv.line(l,(xx,yy),(xx-m,yy+m*2),col,1+int(z>.84),cv.LINE_AA)
 if rain:
  for i,(x,y,z,p) in enumerate(particles[:219]):
   q=(y+t*(.24+z*.86))%1
   b=(x-t*(.069+z*.17))%1
   if k=='Title' and b<.54:continue
   if k in ('Question','Awake') and b>.28:continue
   a=.13+.42*z
   if .23<b<.78 and .25<q<.70:a*=.30
   xx=int(b*960);yy=int(q*540);m=int(6+z**2*18)
   cv.line(l,(xx,yy),(xx+int(m*.38),yy-m),(int(160*a),int(130*a),int(79*a)),1,cv.LINE_AA)
 sm=cv.GaussianBlur(l,(15,15),4);cv.addWeighted(l,.97,sm,1.6,0,l)
 cv.add(img,cv.resize(l,(W,H)),img)
particles=np.random.default_rng(918).random((256,4)).tolist()
def render(pic,i,j):
 start,k,a,rate,z,Z,x,y,X,Y,mode=ed[j]
 last=ed[j+1][0] if j<len(ed)-1 else end
 t=i/FPS;v=(i-start)/(last-start);local=(i-start)/FPS
 u=camera.curve(k,t,v,mode)
 paperShot=src[k].suffix=='.png'
 matte=camera.aperture(t)
 m=fads(t,shake)*.64;mux=sin(t*110.2+.5)+.32*cos(t*166.5);muy=cos(t*126.76)+.46*sin(t*85)
 z=z+(Z-z)*u + .0025*m
 angle=m*.019*cos(t*57)
 spin,gain=camera.bias(k,v,t);angle+=spin;z+=gain
 if k=='Title':
  z=.887+.319*exp(-local*11)+.036*(1-v)
  angle*=.42
 if k=='Alarm':z+=.021*fads(t,[(18.28,1,.1),(18.86,1,.1),(19.31,1,.1),(19.65,1,.1)])
 h,w=pic.shape[:2]
 ax=x+(X-x)*u+m*mux/(W*z);ay=y+(Y-y)*u+m*muy/(H*z)
 if k=='Title':ay=.50+.01*smooth(local*2)
 mag=max(W/w,(H-2*matte)/h)*z
 # Avoid the burned-in weapon label in the historic 16:10 inspection captures.
 if k in ('inspect','spear','star'):ay=min(ay,.852-(H*.5-matte)/(h*mag))
 rx=(W*.5+abs(sin(radians(angle)))*H/2)/(w*mag);ry=(H*.5-matte+abs(sin(radians(angle)))*W/2)/(h*mag)
 ax=min(1-rx,max(rx,ax));ay=min(1-ry,max(ry,ay))
 if k=='Title':ax=.5;ay=.547
 mat=cv.getRotationMatrix2D((ax*w,ay*h),angle,mag);mat[:,2]+=(W/2-ax*w,H/2-ay*h)
 if k=='Title':
  # A diffusion of the surrounding colour extends the painting outside the lettering.
  maskW=(np.minimum(np.arange(W),np.arange(W)[::-1])+1.)/W
  maskH=(np.minimum(np.arange(H),np.arange(H)[::-1])+1.)/H
  padX=max(0,0.5-z*.5);padY=max(0,0.5-z*.45)
  inside=np.minimum(np.clip((maskW-padX)/.022,0,1)[None,:],np.clip((maskH-padY)/.046,0,1)[:,None])
  canvas=cv.warpAffine(pic,mat,(W,H),flags=cv.INTER_LINEAR,borderMode=cv.BORDER_REFLECT_101)
  y=cv.GaussianBlur(cv.resize(canvas,(240,135),interpolation=cv.INTER_AREA),(21,21),5)
  mat8=cv.cvtColor(np.uint8(255*inside),cv.COLOR_GRAY2BGR)
  img=cv.add(cv.multiply(canvas,mat8,scale=1/255),cv.multiply(cv.resize(y,(W,H)),cv.bitwise_not(mat8),scale=.70/255))
 else:img=cv.warpAffine(pic,mat,(W,H),flags=cv.INTER_LINEAR,borderMode=cv.BORDER_REFLECT_101)
 camera.optics(img,k,t,u,v,local)
 camera.filter(img,k,t,u,a,matte)
 if k=='Title':
  # Leave the title itself untouched, darken the two strips behind the end type.
  a1=np.interp(np.arange(1080),[0,405,637,790,940,1080],[.4,1,1,.56,.36,.18])
  edge=(np.clip((1-abs(np.linspace(-1,1,W)))*6.7,0,1))**1.6
  edge=np.minimum(edge[None,:],(np.clip((1-abs(np.linspace(-1,1,H)))*4.75,0,1))[:,None])
  cv.multiply(img,np.broadcast_to((edge*a1[:,None])[:,:,None].astype('f'),img.shape).copy(),img,dtype=cv.CV_8U)
 luminance=fads(t,flash)*.73
 if luminance>.001:
  img=cv.addWeighted(img,1-luminance,img,0,luminance*241)

 decorate(img,t,k)
 if matte:img[:matte]=0;img[-matte:]=0
 heat(img,t);subtitle(img,t);closing(img,t)
 op=min(smooth((t+.02)/.393),smooth((58.76-t)/.65))
 if 44.25<t<44.87:op*=.14+.86*smooth(abs(t-44.6)/.275)
 if 3.95<t<4.58:op*=.1+.9*smooth(abs(t-4.39)/.256)
 if op<1:cv.convertScaleAbs(img,img,alpha=op)
 return img
def renderAll(qc=False,idx=None):
 process=None
 if not qc:
  args=[ff,'-v','error','-y','-f','rawvideo','-pixel_format','bgr24','-s','1920x1080','-r','30','-i','-','-an','-pix_fmt','yuv420p','-vf','scale=out_color_matrix=bt709:out_range=tv:flags=bicubic','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-c:v','libx264','-preset','veryfast','-threads','5','-g','60','-crf','14','-movflags','+faststart','picture.mp4']
  process=sp.Popen(args,stdin=sp.PIPE)
 else:
  snaps=[]
 start_time=time.time()
 for j,(s,k,a,rate,*_) in enumerate(ed):
  if idx and j not in idx:continue
  last=ed[j+1][0] if j<len(ed)-1 else end
  count=last-s
  p=str(src[k]); cel=src[k].suffix=='.png'
  if cel:pic=cv.imread(p)
  else:
   c=cv.VideoCapture(p,cv.CAP_FFMPEG,[cv.CAP_PROP_N_THREADS,2]);fps=c.get(5);frames=round(c.get(7));assert frames>1,p
   assert round((a+rate*(count-1)/FPS)*fps)<frames+1,(j,k,a,rate,count,frames)
   cur=round(fps*a)-1
   if cur>0:c.set(1,cur+1)
   else:cur=-1
  for i in ([s+round(.54*(count-1))] if qc else range(s,last)):
   if not cel:
    ix=min(frames-1,round(fps*(a+(i-s)*rate/FPS)))
    while cur<ix:
     assert c.grab(),(j,k,cur,ix)
     cur+=1
    ok,pic=c.retrieve();assert ok
   img=render(pic,i,j)
   if qc:
    sm=cv.resize(img,(328,184),interpolation=cv.INTER_AREA)
    if k in ('Title','Alarm','Locked','Question','cinerain','cinepuddle','cinesunway','cinedeity','cinefireball'):cv.imwrite('check-'+k+'.jpg',cv.resize(img,(1024,576),interpolation=cv.INTER_AREA))
    sm=cv.copyMakeBorder(sm,0,18,0,0,cv.BORDER_CONSTANT)
    cv.putText(sm,'%d  %.2f  %s'%(j,i/30,k),(5,198),cv.FONT_HERSHEY_SIMPLEX,.43,(180,220,255),1,cv.LINE_AA)
    snaps.append(sm)
   else:process.stdin.write(img.data)
  if not cel:c.release()
  print(j,k,round(time.time()-start_time,1),flush=True)
 if not qc:
  process.stdin.close();assert process.wait()==0
 else:
  for j in range(0,len(snaps),16):
   group=snaps[j:j+16]
   while len(group)%4:group.append(np.zeros_like(group[0]))
   cv.imwrite('cut%d.jpg'%(j//16),np.vstack([np.hstack(group[t:t+4]) for t in range(0,len(group),4)]))
if __name__=='__main__':renderAll('check' in sys.argv)
