from edit import *
import numpy as np,ctypes as ct,sys,functools
sys.path.append(str(base/'work/still07/detect/lib/python3.11/site-packages'))
import cv2 as cv
from scipy.interpolate import PchipInterpolator
lib=ct.CDLL(str(Path(__file__).with_name('colour.dylib').resolve()))
lib.develop.argtypes=[ct.c_void_p]*6+[ct.c_int]*4+[ct.c_float]*5
lib.develop.restype=None
grain=np.clip(np.random.default_rng(555).normal(0,47,(512,1024)),-127,127).astype('int8')
b,g,r=np.mgrid[0:257:8,0:257:8,0:257:8].astype('f')/255
lum=.215*r+.702*g+.083*b
mx=np.maximum.reduce([r,g,b])
mn=np.minimum.reduce([r,g,b])
def S(x):
 x=np.clip(x,0,1);return x*x*(3-2*x)
def cube(k):
 # Shadow separation, skin key, density, and headroom for highlights.
 attrs={
 'Rain':  ([5,15,41,85,137,197,229,247],.89,.88,1.10),
 'Art':   ([5,14,40,86,135,197,230,248],.90,.78,.96),
 'Dusk':  ([6,17,47,96,146,203,230,247],.88,1.09,1.11),
 'Street':([5,13,33,73,116,176,217,246],.85,1.10,1.05),
 'Ritual':([5,13,34,76,127,192,227,247],.93,.95,1.0),
 'Solar': ([4,13,36,82,132,197,234,250],1.,1.10,.85),
 'Ice':   ([5,13,36,76,125,186,225,249],.93,.66,1.34),
 'End':   ([3,15,44,95,141,201,235,252],.94,.65,.58)}
 pts,sat,sun,shade=attrs[k]
 y=lum
 sh=np.exp(-((y-.214)/.236)**2)*shade
 hot=S((y-.31)*1.75)*sun
 dens=mx-mn
 to=PchipInterpolator(np.array([0,24,54,94,139,190,225,255])/255,pts)
 skin=S((r-g+.01)*7)*S((g-b+.03)*8)*S((r-.18)*3)*S((.58-r+g)*5)
 green=S((g-r)*5)*S((g-b+.035)*6)
 blue=S((b-r)*5)*S((b-g+.04)*6)
 # Keep the eyes and the face out of the split tone.
 shadow=sh*(1-.83*skin)
 l=to(np.clip(y,0,1)) + (6 if k in ('Dusk','Art','Street','Rain') else 2)*skin
 sat=sat*(1-.12*green-.135*blue-.092*S((dens-.68)*4))* (1-.082*skin)
 # Deep reds, tarnished gold, petrol-blue shadow axis.
 rr=l+sat*(r-y)*256 -shadow*11.4+hot*10 + skin*3 
 gg=l+sat*(g-y)*256 +shadow*6.4+hot*.87 + (r-y)*9 +blue*7
 bb=l+sat*(b-y)*249 +shadow*13.2-hot*14 -skin*3+green*11
 if k in ('Rain','Ice'):
  gg+=blue*6;bb+=blue*7;rr-=blue*7
 if k in ('Solar','Dusk'):
  rr+=5*skin;gg+=5*skin;bb+=2*skin
 if k=='Street':
  rr+=5*hot;gg-=1*hot;bb-=6*hot
 st=np.stack((bb,gg,rr),-1)
 # Compress gamut onto the luminance axis to keep hue in overexposure.
 f=np.maximum(np.max(st,-1)-230,0.)
 st-=np.maximum(st-222,0.)**2/(np.maximum(st-222,0.)+46)
 st+=(f*.18)[...,None]
 st=np.maximum(st,[9.,6.,4.])+np.maximum(0,16-st)*.052
 return np.ascontiguousarray(np.concatenate([st,np.zeros((*sh.shape,1))],axis=-1),'f')
cubes={k:cube(k) for k in ['Rain','Art','Dusk','Street','Ritual','Solar','Ice','End']}
yy,xx=np.mgrid[0:270,0:480].astype('f')
xx=(xx+.5)/480;yy=(yy+.5)/270
def gaussian(x,y,sx,sy):return np.exp(-.5*(((xx-x)/sx)**2+((yy-y)/sy)**2))
def gaussian_blur(im,sigma,sy=None):
 return cv.GaussianBlur(im,(0,0),sigma,sigmaY=sy if sy else sigma)
def source_glow(img,kind,k,t,u,hotpoint):
 # Focus diffusion, a short warm halation and a long, low-level cylindrical lens streak.
 small=cv.resize(img,(480,270),interpolation=cv.INTER_AREA)
 blue,green,red=cv.split(small.astype('f'))
 energy=np.minimum(100, np.maximum(.47*red+.45*green+.08*blue-164,0)*.62+np.maximum(0,np.maximum(red,blue)-213)*.47)
 if kind in ('Art','Rain','End'):energy*=.54
 if kind=='Solar':energy*=1.08
 col=(small.astype('f')+np.float32([13,15,28]))*(1./255)
 core=(energy*.25+energy**2*.006)
 halation=gaussian_blur(col*core[:,:,None],2.25)
 near=gaussian_blur(col*core[:,:,None],6.5)
 far=cv.resize(gaussian_blur(cv.resize(near,(120,68),interpolation=cv.INTER_AREA),6),(480,270))
 il=np.power(np.maximum(energy-18.,0.)/50,1.43)
 beam=cv.resize(gaussian_blur(cv.resize(col*il[:,:,None],(120,270),interpolation=cv.INTER_AREA),13,1.36),(480,270))
 rays=beam*(31 if kind in ('Ritual','Solar','Ice') else 19)
 glaze=halation*np.float32([.12,.15,.33])+near*.42+far*.74+rays
 if hotpoint:
  x,y,w,intensity,r,g,b=hotpoint
  radius=gaussian(x,y,w,w*1.5)
  core=gaussian(x,y,w*.26,w*.39)
  # A soft shaft of light from the brightest side of the set.
  streak=gaussian(x,y,w*1.9,.0065)
  glaze+=np.float32([b,g,r])*(intensity*(.65*radius+.36*core+.146*streak))[:,:,None]
 return cv.resize(np.clip(glaze,0,254).astype('uint8'),(1920,1080))
def develop(img,k,kind,t,u,matte,fx,fy,focus,fall,exposure,hotpoint=None,aperture=.35,weight=.95,grainPower=1.25):
 n=round(t*30)
 glow=source_glow(img,kind,k,t,u,hotpoint)
 light=np.zeros((270,480,4),'f')
 radius=((xx-fx)/focus[0])**2+((yy-fy)/focus[1])**2
 light[:,:,0]=S((radius-.46)*.375)
 light[:,:,1]=(1+fall*(np.exp(-radius*.394)-.425))
 # Wide iris in dialogue, stop down for fast action and aim through the center.
 if aperture>.001:
  sm=cv.resize(img,(960,540),interpolation=cv.INTER_AREA)
  lens=cv.resize(gaussian_blur(sm,1.32 if aperture<.64 else 2.33),(1920,1080))
 else:lens=img
 lib.develop(*(arr.ctypes.data for arr in (img,cubes[kind],lens,glow,light,grain)),1920,1080,matte,n,exposure,aperture,.18 if kind=='Dusk' else .158,weight,grainPower)
 return img
