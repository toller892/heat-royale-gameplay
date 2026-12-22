from pathlib import Path
import os,subprocess as sp,sys,re,concurrent.futures
from PIL import Image, ImageDraw, ImageFont
base=Path(os.environ['BASE']);o=base/'outputs';D=Path(os.environ['D']);ff=os.environ['FF']
names={'tower':'11/Gameplay','inspect':'11/Inspection','skills':'12/Mythic-Skills','mel':'13/Melaka-Gameplay-1080p60','sky':'17/Langkawi-17','open':'18.1/Four-Openings-18.1','sea':'18.1/Semporna-18.1','blade':'19/Rift-Keris-19','star':'20/Starfall-20','god':'21/Apollo-21','spear':'21/Inspection-21','heat':'22/Heat-Royale-22','maps':'22.1/Maps-and-Heat-22.1','zone':'22.2/Zone-Heat-22.2','god2':'23.3/Apollo-Preview/Apollo-Entrance','fight':'16/Langkawi-Sky-Bridge'}
src={k:o/('Heat-Royale-'+v+'.mp4') for k,v in names.items()};src.update({'river':o/'Scene-23.5/Melaka.mp4','intro':o/'Story-23.6/Heat-Royale-23.6-Full-Opening-B.mp4','story':o/'Story-23.6/Eleven-Seconds-of-Rain.mp4'})
def probe(s):
 r=sp.run([ff,'-hide_banner','-i',str(s)],capture_output=True,text=True).stderr
 m=re.search(r'Duration: (\d+):(\d+):([\d.]+)',r);t=int(m[2])*60+float(m[3])
 v=re.search(r' (\d{3,4})x(\d{3,4})[ ,]',r)
 return t,int(v[1]),int(v[2]),float(re.search(r'([\d.]+) fps',r)[1]),'Audio:' in r
def contact(k,src=src,interval=None,w=212,cols=5):
 p=src[k];t,x,y,fr,a=probe(p);iv=interval if interval else max(.25,t/24)
 h=int(w*y/x/2)*2
 raw=sp.check_output([ff,'-v','error','-threads','3','-i',str(p),'-an','-vf',f'fps=1/{iv},scale={w}:{h}:flags=area','-pix_fmt','rgb24','-f','rawvideo','-'])
 size=h*w*3;n=len(raw)//size
 out=Image.new('RGB',(w*cols,(h+15)*((n+cols-1)//cols)),(10,10,10));draw=ImageDraw.Draw(out)
 for i in range(n):
  pos=(w*(i%cols),(h+15)*(i//cols))
  out.paste(Image.frombytes('RGB',(w,h),raw[i*size:(i+1)*size]),pos)
  draw.text((pos[0]+3,pos[1]+h),f'{k} {(i+.5)*iv:.2f}',fill='white')
 out.save(D/(k+'.jpg'),quality=88)
 print(k,t,x,y,fr,a,flush=True)
if __name__=='__main__':
 with concurrent.futures.ThreadPoolExecutor(3) as pool:list(pool.map(contact,src))
