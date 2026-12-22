using System;
using UnityEngine;

namespace HeatRoyale
{
    // Two studio signatures and a rising front of hot air. Generated once at startup.
    internal static class BootChimes
    {
        const int Rate = 48000;

        public static AudioClip Create(int index)
        {
            if (index < 0 || index > 2) throw new ArgumentOutOfRangeException(nameof(index));
            bool summer = index == 1;
            bool lobby = index == 2;
            int frames = lobby ? 52800 : summer ? 117600 : 68160;
            float[] samples = new float[frames * 2];
            if (lobby)
            {
                // The burst peaks at 420 ms. Leave headroom for the music
                // fade and resolve into the original D-major lobby motif.
                Ignition(samples, 420, .62f, .85f, .66f, 73.416, 2207);
                Pluck(samples, 777, 62, .089f, .24f);
                Mode(samples, 799, 880, .043f, .12f, .011, 10);
                Mode(samples, 809, 1174.66, .031f, -.18f, .009, 8);
            }
            else if (summer)
            {
                // A brushed D6/9 strum, with a short high answer.
                Pluck(samples,  28, 50, .139f,  .00f);
                Pluck(samples,  56, 57, .096f, -.34f);
                Pluck(samples,  77, 66, .105f,  .23f);
                Pluck(samples,  95, 71, .080f, -.15f);
                Pluck(samples, 112, 76, .106f,  .39f);
                Pluck(samples, 322, 78, .130f, -.24f);
                Pluck(samples, 468, 69, .100f, -.27f);
                Pluck(samples, 490, 74, .155f,  .13f);
                // The visual timeline leads audio by 75 ms. Fire and glints
                // therefore land at 0.720 and 1.350 seconds on screen.
                Ignition(samples, 645, 1.15f, .62f, .36f, 73.416, 2206);
                Mode(samples, 645, 146.835, .106f, .00f, .012, 3.3);
                Mode(samples, 652, 440.0, .054f, .18f, .033, 2.7);
                Mode(samples, 675, 739.99, .047f, -.28f, .045, 3.1);
                Drop(samples, 645, 696, .060f, -.32f);
                Drop(samples, 701, 1147, .043f, .43f);
                Drop(samples, 794, 1390, .032f, -.52f);
                Drop(samples, 903, 1088, .026f, .58f);
                Mode(samples, 1212, 880.0, .032f, -.48f, .006, 6.3);
                Mode(samples, 1275, 1174.66, .057f, .07f, .005, 4.4);
                Mode(samples, 1307, 1760, .025f, .48f, .004, 6.9);
                Mode(samples, 1313, 293.665, .034f, -.07f, .035, 3.6);
            }
            else
            {
                Ignition(samples, 347, .97f, .35f, .41f, 82.407, 2205);
                // Rounded A-major pickup with a bright glass overtone.
                Pulse(samples,  18, 69, .142f, -.31f);
                Pulse(samples, 145, 76, .134f,  .30f);
                Pulse(samples, 333, 57, .104f,  .00f);
                Pulse(samples, 339, 73, .120f, -.11f);
                Pulse(samples, 354, 81, .080f,  .21f);
            }
            float peak = 0f;
            for (int i = 0; i < frames; ++i)
            {
                int left = 2 * i, right = left + 1;
                if (i >= 2711) samples[left]  += .17f * samples[right - 5422];
                if (i >= 3701) samples[right] += .16f * samples[left - 7402];
                float tail = Mathf.Clamp01((frames - 1 - i) / (Rate * .135f));
                float fade = tail * tail * (3f - 2f * tail);
                samples[left] *= fade;
                samples[right] *= fade;
                peak = Math.Max(peak, Math.Max(Math.Abs(samples[left]), Math.Abs(samples[right])));
            }
            float trim = Math.Min(1f, (lobby ? .36f : summer ? .37f : .32f) / Math.Max(.001f, peak));
            for (int i = 0; i < samples.Length; ++i) samples[i] *= trim;
            var clip = AudioClip.Create(lobby ? "Lobby heat front" : summer ? "Tony@Summer" : "FeedMob", frames, 2, Rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        static float Ease(float u)
        {
            u = Mathf.Clamp01(u);
            return u * u * (3f - 2f * u);
        }

        // A moving pressure front. Band-pass the same noise into a low
        // turbulent bed and a narrowing hot edge, then drop the pitch of
        // the impact into a chord tone. No mixer state or gameplay RNG.
        static void Ignition(float[] pcm, int impactMs, float tail, float gain, float width, double key, int seed)
        {
            var rng = new System.Random(seed);
            float crest=impactMs*.001f;
            float body=0, bottom=0, hiss=0, upper=0, smoke=0, flame=0;
            float spark=0,pan=0,next=.037f;
            double phase=0, step=2*Math.PI*key/Rate;
            for(int i=0;i<pcm.Length/2;i++){
                float t=(float)i/Rate,d=t-crest;
                if(d>=tail)break;
                float lift=Ease(t/crest);
                float decay=Ease(1-d/tail);
                float rush=Ease(1+d/(crest*.86f))*decay*decay;
                float edge=Ease(1+d/(crest*.41f))*Ease(1-d/(tail*.28f));
                float rand=(float)rng.NextDouble()*2-1;
                // The hiss glides upward and quickly falls back. Roll off
                // the pressure bed below 45 Hz to leave room for the impact.
                body+=(.018f+.037f*lift+.02f*edge)*(rand-body);
                smoke+=.046f*(body-smoke);
                bottom+=.006f*(smoke-bottom);
                hiss+=(.074f+.37f*edge)*(rand-hiss);
                upper+=.138f*(hiss-upper);
                flame+=.0031f*(rand-flame);
                if(t>=next){
                    spark=.046f+.079f*(float)rng.NextDouble();
                    pan=.68f*((float)rng.NextDouble()*2-1);
                    next=t+.012f+.086f*(float)rng.NextDouble();
                }
                spark*=.991f;
                float crackle=spark*(rand-hiss)*Ease(t/.109f)*decay*(.58f+.42f*edge);
                float air=(smoke-bottom)*rush*(.93f+Math.Min(.5f,Math.Abs(flame)*8))
                    +(body-smoke)*rush*.37f+(hiss-upper)*(.076f*rush+.117f*edge);
                float breath=width*(2*Ease(.51f+.66f*d/crest)-1);
                float thud=0;
                if(d>=0&&d<.395f){
                    float turn=Ease(1-d/.078f);
                    phase+=step*(1+1.91*turn*turn);
                    float hit=Ease(d/.006f)*Ease(1-d/.395f);
                    thud=.146f*hit*hit*(float)(Math.Sin(phase)+.26*Math.Sin(phase*2.01));
                }
                pcm[2*i]+=gain*(air*(1-breath)+crackle*(1-pan)+thud);
                pcm[2*i+1]+=gain*(air*(1+breath)+crackle*(1+pan)+thud);
            }
        }

        // An air bubble rises in pitch very quickly after breaking the surface.
        static void Drop(float[] pcm, int ms, double hz, float gain, float pan)
        {
            int start = ms * (Rate / 1000);
            double angle = 0, inc = 2 * Math.PI * hz / Rate;
            for (int i = 0; i < Rate / 8 && i + start < pcm.Length / 2; ++i)
            {
                float t = (float)i / Rate;
                angle += inc * (.69 + .4 * Ease(t / .027f));
                float x = gain * Ease(t / .002f) * (float)(Math.Sin(angle) * Math.Exp(-55 * t));
                pcm[(i + start) * 2]     += x * (1 - pan);
                pcm[(i + start) * 2 + 1] += x * (1 + pan);
            }
        }

        static void Pulse(float[] pcm, int ms, int key, float gain, float pan)
        {
            double hz = 440 * Math.Pow(2, (key - 69) / 12d);
            Mode(pcm, ms, hz,         gain,        pan,  .011, 4.55);
            Mode(pcm, ms, hz * 2.003, gain * .17f, -pan, .006, 8.5);
            Mode(pcm, ms, hz * 3.022, gain * .06f,  pan, .004, 19);
        }

        static void Pluck(float[] pcm, int ms, int key, float gain, float pan)
        {
            double hz = 440 * Math.Pow(2, (key - 69) / 12d);
            Mode(pcm, ms, hz,         gain,        pan,  .003, 3.95);
            Mode(pcm, ms, hz * 2.001, gain * .35f, pan,  .002, 9);
            Mode(pcm, ms, hz * 3.009, gain * .19f, -pan, .002, 14);
            Mode(pcm, ms, hz * 4.22,  gain * .09f, pan,  .001, 38);
        }

        // Damped sinusoid. One recurrence per partial keeps startup work small.
        static void Mode(float[] pcm, int ms, double hz, float gain, float pan,
                         double attack, double fall)
        {
            double angle = 2 * Math.PI * hz / Rate, r = Math.Exp(-fall / Rate);
            double a = 2 * r * Math.Cos(angle), b = r * r;
            double previous = -Math.Sin(angle) / r, current = 0;
            double ramp = 1 / (attack * Rate);
            int first = ms * (Rate / 1000);
            for (int i = first; i < pcm.Length / 2; ++i)
            {
                float x = (float)(current * Math.Min(1, (i - first) * ramp)) * gain;
                pcm[2 * i]     += x * (1 - pan);
                pcm[2 * i + 1] += x * (1 + pan);
                double next = a * current - b * previous;
                previous = current;
                current = next;
            }
        }
    }
}
