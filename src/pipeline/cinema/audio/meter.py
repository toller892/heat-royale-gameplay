from scipy.io.wavfile import read
import numpy as np
import sys
r,y=read(sys.argv[1]);y=y.astype(float)
print(y.shape,y.min(),y.max())
for a,b in [(0,3.75),(3.83,4.4),(4.4,5),(5,8),(8,9.3),(9.3,10.4),(10.4,12),(12,14.4),(14.4,17.8),(17.8,19.98),(19.98,20.8),(20.8,23.9),(23.98,26.4),(26.4,27.6),(27.6,28.45),(28.45,30.93),(31,32.7),(32.7,33.65),(33.65,35.1),(35.1,36.1),(36.1,37.45),(37.45,38.4),(38.4,41.6),(41.6,42.4),(42.4,43.9),(43.9,44.2),(44.34,44.53),(44.55,46),(46.3,50.3),(50.5,51.7),(51.7,53.23),(53.33,55.1),(55.1,58.8)]:
 t=y[round(a*r):round(b*r)]
 mono=t.mean(1)
 db=lambda x:10*np.log10(x+1e-11)
 F=np.mean(np.abs(np.fft.rfft(t,axis=0))**2,axis=1)
 f=np.fft.rfftfreq(len(t),1/r)
 bands=np.array([np.sum(F[(f>=p)&(f<q)]) for p,q in [(0,90),(90,160),(160,350),(350,1200),(1200,4000),(4000,16000)]])
 print('%5.2f–%5.2f rms %5.1f peak %5.1f mono %5.1f corr %6.2f |'%(a,b,db(np.mean(t*t)),db(np.max(t*t)),db(np.mean(mono**2)),np.corrcoef(t.T)[0,1]),' '.join('%4.1f'%float(k*100/bands.sum()) for k in bands))
