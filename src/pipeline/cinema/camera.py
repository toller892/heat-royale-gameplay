import film as color
from film import *
PI=pi
def smooth(a):
 a=max(0., min(1.,a));return a*a*(3-2*a)
def key(t,*pairs):return float(np.interp(t,pairs[::2],pairs[1::2]))
def lens(k,t,u,a):
 # The optical axis, focus radius and key are set per shot. The background loses focus first.
 mode='Street'; fx=.5;fy=.48;rad=(.35,.38);fall=.14;exp=1.;light=None;blur=.24;fl=1.04
 if k in ('Title',):
  return 'End',.5,.5,(.47,.5),0,1.025,None,0,.68
 if k in ('Question','Drop','Ripple','Awake','Release','Promise','Eclipse','Alarm','Sun','StartingLine','Breathe','Oath','Resolve','Drive','Fight','Locked'):
  mode='Art'
  rad=(.29,.37);fall=.15;blur=.33;exp=1.0
  if k in ('Drop','Awake','Ripple'):mode='Rain'
  if k=='Drop':
   fx=.5;fy=.58;rad=(.148,.235);blur=.84;fall=.26
   light=(.39+u*.17,.19,.21,29, .35,.78,1)
  if k=='Question':
   fx=.544;fy=.38;rad=(.188,.241);blur=.78
   light=(.9,.37-.16*u,.245,33, 1,.54,.23);exp=1.02
  if k=='Eclipse':
   blur=.18;fl=.78;exp=1.13
   light=(.61,.38,.21,9+13*u,1,.2,.06)
  if k=='Sun':light=(.53,.3,.3,44,1,.41,.085);exp=.92
  if k=='StartingLine':rad=(.25,.39);blur=.48;light=(.685,.19,.174,48,1,.68,.29)
  if k=='Alarm':fx=.369;rad=(.23,.42);light=(.345,.485,.2,17,1,.2,.025);fall=.16
  if k=='Locked':fx=.525;fy=.399;blur=.47;light=(.39,.55,.18,27,1,.33,.025)
  if k=='Fight':fx=.36;light=(.73,.32,.18,37,1,.51,.20)
  if k=='Drive':fx=.61;light=(.91,.19,.22,33,1,.52,.12)
  if k in ('Breathe','Oath','Resolve'):
   rad=(.215,.196);blur=.6;fy=.47
   light=(.8,.12,.25,39,1,.46,.25)
  if k=='Promise':fx=.341;fy=.353;light=(.565,.505,.19,57,1,.52,.16);blur=.24
  if k=='Awake':fx=.556;fy=.405;rad=(.2,.22);blur=.68;light=(.02,.12,.24,35,.25,.79,1)
  if k=='Ripple':blur=.5;light=(.49,.315,.2,16,.19,.75,1)
 elif k in ('cinerain','cinelantern','cinequay','cinepuddle'):
  mode='Rain';fall=.13;fl=1.02
  if k in ('cinerain','cinelantern'):
   exp=1.07;fx=.50;fy=.64-.14*u;rad=(.44,.42);blur=.14
   light=(.50,.32+.08*u,.24,22,1,.58,.24)
  elif k=='cinepuddle':
   exp=1.03;fx=.50;fy=.68-.22*u;rad=(.46,.44);blur=.10
   light=(.50,.38-.10*u,.26,18,.38,.78,1)
  else:
   exp=1.04;fx=.48;fy=.60-.12*u;rad=(.44,.42);blur=.14
 elif k in ('inspect','star','spear'):
  mode='Ice' if k=='inspect' and a<36 else 'Ritual'
  rad=(.31,.351);blur=.38;exp=1.;fall=.25
  if k=='star':light=(.5,.34,.14,32,1,.55,.08)
  if k=='spear':light=(.51,.34,.22,26,1,.47,.084)
 elif any(b in k.lower() for b in ['solar','apollo','sun','flare','oracle','meteor','firefall','throw','spear','star','plunge','cinedive','cinefall','cinecraft','cenith','cinedrop','cinesky','god','comet','flight','zenith','corona','helios']) or (27.6<=t<31.07 or 32.7<=t<38.4):
  mode='Solar';exp=.983;blur=.09;fall=.07;rad=(.4,.44);fl=1.08
  if t<31.07:
   light=(.51,.3-.12*u,.27,23*smooth((t-28.38)*6),1,.42,.068)
  elif t>37.30:light=(.51,.67,.26,39*smooth((t-37.3)*9),1,.38,.066)
 elif 8<=t<14.4 or k=='hero':
  mode='Dusk';exp=1.045;rad=(.29,.39);blur=.42;fall=.137;fl=1.
  if t<10.4:
   fx=.504;fy=.52;rad=(.36,.38);blur=.32
   light=(.19+.18*u,.135+.13*u,.25,44*smooth((u-.16)*2.41),1,.59,.216)
  elif t<12:
   fx=.49-.018*u;fy=.47;rad=(.28,.36);blur=.42
   light=(.24-.31*u,.27,.23,40,1,.59,.31)
  elif t<12.8:
   fx=.54-.115*u;fy=.39+.02*u;rad=(.17,.275);blur=.92;exp=1.013
   light=(.97-.17*u,.166,.215,59,1,.66,.33)
  elif t<13.6:
   fx=.44-.05*u;fy=.40;rad=(.21,.277);blur=.822;exp=1.04
   light=(.03,.13,.22,31,1,.61,.23)
  elif t<14.4:
   fx=.461+.035*u;fy=.475;rad=(.164,.286);blur=.882;exp=1.047
   light=(.26+.14*u,.218,.25,42+20*u,1,.59,.294)
  else:
   fx=.424;fy=.497;rad=(.267,.351);blur=.723;light=(.087,.199,.21,34,1,.58,.22)
 elif k in ('iceFull','stormFull','tidalFull','cinethunder','cinefrost'):
  mode='Ice';blur=.067;fall=.13
 elif k in ('plumeFull','wingsFX','dragonFull','bladeFull','punch','cinedragon','cinebreach'):
  mode='Ritual';blur=.06;exp=.975;fall=.072
  if k=='wingsFX':rad=(.274,.453);blur=.21
  if k in ('punch','cinebreach'):light=(.52,.51,.241,46*smooth(u*2),1,.42,.122)
 else:
  mode='Street';fall=.122;exp=.985
  if k in ('cinerush','cineassault','cinetracer'):rad=(.36,.38);blur=.18
  if k=='fruit':rad=(.292,.336);blur=.424
  if k.startswith('rock'):fx=.614;fy=.431;rad=(.27,.36);blur=.61
 return mode,fx,fy,rad,fall,exp,light,blur,fl
def filter(img,k,t,u,a,matte):
 mode,fx,fy,rad,fall,ex,light,blur,fl=lens(k,t,u,a)
 return color.develop(img,k,mode,t,u,matte,fx,fy,rad,fall,ex,light,blur,fl)
def aperture(t):
 # Expand up and down for the mythic sequence, maintain full horizontal FOV for each screen effect.
 return round(136*(1-smooth((t-22.46)/1.38)+smooth((t-41.6)/.8)) + 54*(1-smooth((t-.02)/1.35)) -136*smooth((t-52.2)/1.12))
def curve(k,t,v,mode):
 if mode=='snap':return 1-(1-v)**3.23
 if mode=='fast':return v*(.15+.85*v**1.43)
 if k in ('Question','Awake','Breathe'):return .33*v+.67*smooth(v)
 if k in ('Drop','Promise','Eclipse'):return v*.65+.35*(1-(1-v)**2.48)
 return .51*v+.49*smooth(v)
def bias(k,v,t):
 # Angular momentum settles on cuts. Small lead on the dramatic axis, no constant shake.
 drift=0;spin=0;gain=0
 if k=='Drop':spin=-2.05*(1-v)**1.5
 if k=='Question':spin=.48*(1-v)
 if k=='Eclipse':spin=-.95*(1-v)
 if k=='Sun':spin=-1.47*(1-v)**1.9
 if k=='StartingLine':spin=-.96*v*v
 if k=='Alarm':spin=-4.28*(1-v)+.62*v
 if k=='Locked':spin=1.72*(1-v)**1.8
 if k=='inspect':spin=2.55*(1-v)**1.72-1.49*v*v
 if k=='spear':spin=-2.93*(1-v)**2
 if k=='star':spin=3.87*(1-v)**1.94
 if k=='Resolve':spin=-1.36*(1-v)
 if k=='Drive':spin=2.3*v*v
 if k=='Fight':spin=1.85*(1-v)
 if k=='Breathe':spin=-1.85*(1-v)
 gain=abs(spin)*.01017
 return spin,gain
def optics(img,k,t,u,v,dt):
 # A lens pull from defocus at the macro and memory reveals only.
 rack=0
 if k=='Drop':rack=1-smooth((dt-.025)/.64)
 if k=='Awake':rack=.74*(1-smooth(dt/.39))
 if k=='Resolve':rack=.35*(1-smooth(dt/.29))
 if k=='Breathe':rack=.73*(1-smooth(dt/.46))
 if k=='Eclipse':rack=.7*(1-smooth(dt/.33))
 if k=='Question':rack=.35*(1-smooth(dt/.25))
 if k in ('cinerain','cinepuddle'):rack=.38*(1-smooth(dt/.34))
 if rack>.007:
  small=cv.resize(img,(960,540),interpolation=cv.INTER_AREA)
  radius=1+int(rack*11)
  small=cv.GaussianBlur(small,(radius*2+1,radius*2+1),.66*radius)
  cv.addWeighted(img,1-smooth(rack*2.75),cv.resize(small,(1920,1080)),smooth(rack*2.75),0,img)
