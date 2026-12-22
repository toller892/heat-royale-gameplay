"""Cinema camera movement pass. Reuses the original edit, music and dialogue automation."""
from pathlib import Path
import numpy as np
from scipy import signal, ndimage
from scipy.io import wavfile
import runpy, os, sys, subprocess, contextlib, tempfile, re

here=Path(__file__).resolve().parent
src=here.parent.parent
unity=src.parent/'unity23'
ff=src/'bin/ffmpeg'
R=48000
N=int(58.8*R)
T=np.arange(N)/R
rng=np.random.default_rng(409)
amp=lambda x:10**(x/20)
db=lambda x:20*np.log10(np.maximum(abs(x),1e-10))
rms=lambda x:np.mean(np.square(x))**.5
norm=lambda z:z/(rms(z)+1e-10)
def frames(d):return int(round(d*R))
def trim(z,a,b):return z[frames(a):frames(b)]
def env(t,*points):return np.interp(t,points[::2],points[1::2])
def bp(x,low,high):
    return signal.sosfilt(signal.butter(2,[low,high],'bandpass',fs=R,output='sos'),x,axis=0)

def load_stems():
    # Render the existing mix in a temp directory so the original master cannot change.
    r,ref=wavfile.read(src/'master.wav')
    assert r==R and ref.shape==(N,2)
    os.environ.update(BASE=str(src.parent.parent),U=str(unity),PROJ=str(unity/'HeatRoyale'),
                      D=str(src),FF=str(ff),O=str(here))
    sys.path.insert(0,str(src))
    sys.dont_write_bytecode=True
    with tempfile.TemporaryDirectory(dir=here) as tmp:
        with contextlib.chdir(tmp), open(here/'stems.log','w') as log, contextlib.redirect_stdout(log):
            Path('sfx.wav').symlink_to(src/'sfx.wav')
            sys.argv=[str(src/'mix.py'),'.93']
            stems=runpy.run_path(str(src/'mix.py'))
    delta=np.max(abs(stems['out']-ref))
    assert delta<3e-6, f'Original master changed: difference {delta}'
    print('Rebuilt original max absolute error',delta,flush=True)
    return ref,stems['m'],stems['s'],stems['v'],stems['duck'],stems['gain']
ref,music,fx,vocal,duck,oldgain=load_stems()
space=np.zeros_like(fx,dtype='d')
texture=fx.mean(1)
def lay(a,x):
    i=frames(a);space[i:i+len(x)]+=x

def flight(at,d,gain,x0,dx,z0,dz,y,kind='wind',edge=.7):
    """Binaural near pass with retarded sample lookup, moving occlusion and early reflections.
    d seconds, x/z trajectory in metres, at = closest transit beat. g in dB RMS at apex.
    """
    n=frames(d)
    t=np.arange(n)/R
    q=t/d
    u=t-.53*d
    x=x0+dx*u
    z=z0+dz*u
    dist=np.sqrt(x*x+z*z+y*y)
    # Recover source timing for a moving virtual emitter. Stereo ear spacing 17.4 cm.
    az=x/dist
    near=(dist.min()/dist)**.67
    fg=np.exp(-((q-.53)/.29)**2)
    window=near*(.38+.62*fg)*np.sin(np.pi*q)**.64
    a=at-.53*d
    pre=.135
    b=np.arange(n+frames(.25))/R-pre
    def randband(l,h):return norm(bp(rng.normal(size=len(b)),l,h))
    # Fine real game particles behind the aerodynamic noise, material changes per pass.
    layer={'wind':(10.39,11.89,.98),'shell':(11.785,12.153,1.08),
           'flare':(28.61,30.84,.81),'ash':(33.89,34.98,.91),
           'plasma':(36.25,37.53,.85)}
    sa,sb,rate=layer[kind]
    grain=trim(texture,sa,sb)
    # Mirror rather than hard-repeat the grain boundary.
    period=len(grain)-1
    index=period-np.abs(np.mod(b*R*rate+period*.1,2*period)-period)
    foley=np.interp(index,np.arange(len(grain)),grain)
    if kind=='wind':
        body=.67*randband(105,343)+.27*randband(380,1190)
        bite=.26*randband(2100,8050)+.43*norm(bp(foley,820,6800))
    if kind=='shell':
        body=.44*randband(270,670)
        bite=.8*norm(bp(foley,1200,10800))+.3*randband(3400,12700)
    if kind=='flare':
        body=.67*randband(70,212)+.32*norm(bp(foley,315,1120))
        bite=.46*randband(2070,6830)+.20*randband(7100,12800)
    if kind=='ash':
        body=.65*randband(154,487)+.25*norm(bp(foley,700,1250))
        bite=.47*randband(1260,4910)+.36*randband(7230,11880)
    if kind=='plasma':
        body=.81*randband(115,390)+.23*randband(470,1050)
        bite=.42*norm(bp(foley,1130,7500))+.29*randband(1830,9830)
    result=np.zeros((n,2))
    body=norm(body)
    for j,sign in enumerate([-1,1]):
        radius=np.sqrt((x-sign*.087)**2+z*z+y*y)
        seek=t-(radius-dist.min())/343
        damp=1-.73*np.maximum(0,-az*sign)
        pan=np.sqrt(.5+.43*az*sign)
        dry=np.interp(seek,b,body)*(.66+.34*damp)
        bright=np.interp(seek,b,bite)*damp*edge
        result[:,j]=(dry+bright)*pan*window
    # Distant reflected energy is restricted to the upper mids so it cannot smear bass.
    central=result.mean(1)
    for j,delay in enumerate([.021,.033]):
        echo=bp(central,460,4100)
        result[frames(delay):,j]+=.13*echo[:-frames(delay)]
    result*=amp(gain)/(np.max(np.sqrt(ndimage.uniform_filter1d(np.mean(result**2,axis=1),frames(min(.044,d*.2))).clip(0)))+1e-9)
    result[-200:]*=np.linspace(1,0,200)[:,None]
    lay(a,result)

def thrust(a,d,gain,f0,f1,rise=.55):
    # Low central pressure as the camera accelerates. Slight inharmonic grit gives
    # audibility on laptop speakers without a musical pitch of its own.
    t=np.arange(frames(d))/R
    u=t/d
    f=f0+(f1-f0)*u
    p=np.cumsum(f)*2*np.pi/R
    sig=.57*np.sin(p)+.23*np.sin(2.06*p)+.13*np.sin(3.04*p)
    sig+=.42*norm(bp(rng.normal(size=len(t)),46,122))
    v=np.sin(np.pi*np.clip(np.where(u<rise,.5*u/rise,.5+.5*(u-rise)/(1-rise)),0,1))**1.6
    lay(a,(v*sig*amp(gain))[:,None])

# Sprint. Two pillars close to ground, then the in-camera outfit moves past us.
flight(8.22,.615,-25,-.45,1.2,0,11,.62,'wind',1.34)
thrust(8.054,.897,-23.2,93,54,.46)
flight(8.86,.61,-24,.65,-.6,0,14,.45,'wind',1.47)
thrust(9.14,.56,-24,55,86,.58)
flight(9.47,.60,-24.7,-.48,7.8,0,8,.42,'wind',1.0)
flight(10.432,.48,-23,.51,-5.8,0,9,.43,'wind',1.1)
flight(10.824,.33,-27,-.31,-1.7,0,10,.69,'wind',1.32)
flight(11.413,.52,-26,.63,-12,0,7,.42,'wind',1.2)
thrust(10.271,1.56,-26,68,49,.21)

# Three barrel cut-ins, brief sweeping near-ear reflections, no added trigger.
for k,(a,p) in enumerate([(12.,1),(12.8,-1),(13.6,1)]):
    flight(a-.061,.303+.026*k,-24.1-k*.42,.14*p,-6.2*p,0,4.8,.37,'shell',1.28)
    flight(a+(.152,.207,.259)[k],.46,-26.0-k*.45,-.29*p,-10*p,0,8,.56,'wind',1.3)
    thrust(a-.109,.284,-23.8,102-7*k,58,.414)
    # Close early reflections move outward from the barrel between muzzle and fast push-in.
    b=a+.021
    shots=trim(texture,a,a+.34)
    tail=bp(shots,1170,8610)
    u=np.arange(len(shots))/R
    wet=norm(tail)*np.exp(-4.7*u)*amp(-30.-k*.5)
    for j in (0,1):
        lag=.021+.018*j
        fade=np.sin(.785+(.59*p*(2*j-1))*np.tanh(13*u-1.38))
        i=frames(b+lag)
        space[i:i+len(wet),j]+=wet*fade


# Speed through solar particles, suck down into vacuum and push through the corona.
flight(27.74,.51,-26,.05,11,0,15,.62,'flare',1.28)
flight(28.086,.295,-23.6,-.13,-11,0,23,.77,'ash',1.42)
thrust(27.66,.565,-21,46,95,.79)
# Leave 28.24–28.44 free for the star reveal.
flight(28.719,.493,-24.6,.23,19,0,27,.66,'flare',1.32)
flight(29.324,1.07,-24.6,-.54,-8.6,0,19,1.87,'flare',1.5)
flight(29.865,.77,-27.1,.03,21,0,29,1.04,'ash',1.27)
flight(30.552,.82,-26.8,.53,-8,0,17,.76,'flare',1.12)
thrust(28.756,1.84,-24.5,72,44,.39)

# Orbit into Apollo, pause in front of the staff, follow the fireball to impact.
flight(32.91,.781,-24.7,.34,-20,0,13,1.58,'ash',1.43)
thrust(32.735,.877,-22.5,49,92,.73)
flight(33.496,.415,-26,-.54,8,0,11,.54,'plasma',1.39)
flight(33.96,.887,-25.3,.31,13,0,31,1.33,'flare',1.38)
flight(34.70,.536,-29.5,-1.15,3,0,18,1.13,'ash',1.07)
flight(35.77,.575,-28,.12,14,0,7,1.4,'plasma',1.26)
flight(36.24,.538,-23.7,-.59,-19,0,27,.82,'plasma',1.15)
flight(36.854,.85,-24.0,.48,14,0,16,1.6,'flare',1.15)
flight(37.334,.415,-22.9,-.28,-19,0,14,.94,'plasma',1.51)
thrust(36.72,.72,-20.6,109,42,.83)
flight(37.766,.593,-24.3,.56,13,0,17,1.2,'ash',1.3)
flight(37.941,.692,-27.3,-.9,-14,0,22,.88,'ash',1.27)
# Keep the dialogue and narration dry, and keep fast camera movement clear of the melody.
space*=1-.46*duck

def zero_band(x,lo,hi):
    return signal.sosfiltfilt(signal.butter(2,[lo,hi],'bandpass',fs=R,output='sos'),x,axis=0)
def stereo_cleanup(x):
    mid=.5*(x[:,0]+x[:,1])
    side=.5*(x[:,0]-x[:,1])
    # Sub-bass stays centred. A second, brief correction clears the wide orchestral run
    # between the final shot and the silence; leave its mid and transient levels intact.
    low=signal.sosfiltfilt(signal.butter(2,116,fs=R,output='sos'),side)
    side=side-.36*low
    side*=env(T,0,1,41.85,1,42.26,.88,43.77,.88,43.91,1)
    return np.column_stack((mid+side,mid-side))
focus=env(T,0,0,7.87,0,8.36,.45,9.56,1,14.38,1,14.47,0,27.4,0,27.62,1,30.83,1,
          31.08,0,32.54,0,32.70,1,38.36,1,38.59,0)
def master_input():
    # Use the same 27 Hz motor rumble filter and 70–139 Hz contour as the original.
    # Only the SFX bus gets a slight low-mid cut, and only for the travelling camera.
    x=fx.copy().astype('d')
    x+=space
    x-=.16*zero_band(x,161,465)*focus[:,None]
    x+=.069*zero_band(x,2500,8200)*focus[:,None]
    y=music+vocal+x
    y=signal.sosfilt(signal.butter(2,27,'highpass',fs=R,output='sos'),y,axis=0)*.93
    y+=.048*bp(y,70,139)
    return stereo_cleanup(y)
def limit(x,ceiling=-2.08):
    # Stereo linked. 11 ms advance, ~43 ms hold/release to preserve punch on back-to-back hits.
    cap=amp(ceiling)
    u=np.max(np.abs(x),axis=1)
    ahead=ndimage.maximum_filter1d(u,size=1001)
    slow=ndimage.maximum_filter1d(u,size=2351,origin=700)
    rapid=ndimage.uniform_filter1d(np.minimum(1,cap/(ahead+1.e-8)),size=941)
    glacial=ndimage.uniform_filter1d(np.minimum(1,cap/(slow+1.e-8)),size=1581)
    gain=np.minimum(rapid,glacial)
    return x*gain[:,None],gain
def measure(path):
    met=subprocess.run([str(ff),'-hide_banner','-nostdin','-i',str(path),'-af','ebur128=peak=true','-f','null','-'],capture_output=True,text=True,check=True).stderr.split('Summary:')[-1]
    def find(k):return float(re.search(k+r':\s*([-+.0-9]+)',met).group(1))
    return [find('I'),find('LRA'),find('Peak')]
def export():
    x=master_input()
    for start,end in [(8,9.3),(9.3,12),(12,14.4),(27.6,28.45),(28.45,31.06),(32.7,36.1),(36.1,37.45),(37.45,38.4)]:
        mov=trim(space,start,end)
        print('Travel layer %5.2f to %5.2f dB RMS / dB peak %5.1f, %5.1f' %(start,end,db(rms(mov)),db(abs(mov).max())))
    gain_db=0.
    with tempfile.TemporaryDirectory(dir=here) as tmpdir:
        tmp=Path(tmpdir)/'candidate.wav'
        for _ in range(3):
            out,g=limit(x*amp(gain_db))
            wavfile.write(tmp,R,out.astype('<f4'))
            lu,lra,peak=measure(tmp)
            print(f'gain {gain_db:.2f}, LUFS {lu:.1f}, range {lra:.1f}, peak {peak:.1f} dBTP, limiter max GR {db(g.min()):.1f}',flush=True)
            if abs(lu+14)<.051:break
            gain_db+=-14.-lu
        assert abs(lu+14)<.2 and peak<=-1.3 and out.shape==(N,2)
        for bit in (224,320):
            f=Path(tmpdir)/f'review{bit}.m4a'
            subprocess.run([str(ff),'-loglevel','error','-nostdin','-i',str(tmp),'-c:a','aac','-b:a',f'{bit}k',str(f)],check=True)
            print(f'AAC {bit} decoded LUFS, range, true peak',measure(f),flush=True)
        os.replace(tmp,here/'master.wav')
if __name__=='__main__':export()
