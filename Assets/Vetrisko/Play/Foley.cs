using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    public sealed partial class Journey
    {
        internal float Music {get;private set;}=.72f;
        internal float Effects {get;private set;}=.86f;
        internal void MixMusic(float level){Music=Clamp01(level);}
        internal void MixEffects(float level){Effects=Clamp01(level);}
        Foley foley;
        partial void StartSound()
        {
            foley=new Foley(transform);
            Feedback+=Sound;
        }
        void Sound(Signal cue) => foley.Play(cue,State.Flight?.Position??State.Pos,Effects);
        partial void MusicStep(float dt) => foley.Update(State,Current,dt,Music,Effects);
        partial void TearDownSound()
        {
            Feedback-=Sound;
            foley?.Dispose();
        }
    }

    // Sound recordings and all transients stay local. Impact noise and bell resonances are generated once.
    internal sealed class Foley : IDisposable
    {
        readonly AudioSource[] score=new AudioSource[4];
        readonly AudioSource[] voices=new AudioSource[12];
        readonly AudioClip[] clips;
        readonly AudioSource wing,furnace;
        readonly AudioClip[] bells=new AudioClip[4];
        readonly double[] last;
        readonly System.Random noise=new System.Random(76331);
        readonly Transform root;
        int previous=-1,voice;
        float hold;
        const int SampleRate=32000;
        AudioSource Add(string name)
        {
            var a=Ground.Node(name,root).gameObject.AddComponent<AudioSource>();
            a.playOnAwake=false;
            a.volume=0;
            a.spatialBlend=0;
            return a;
        }
        public Foley(Transform parent)
        {
            root=Ground.Node("Soundscape",parent);
            wing=Add("Wind under the sail");wing.loop=true;
            furnace=Add("Glass bellows");furnace.loop=true;
            string[] names={"the-grove","the-ridge","the-stag","free-wind"};
            for(int i=0;i<4;i++)
            {
                var a=Add(names[i]);
                a.clip=Resources.Load<AudioClip>("Score/"+names[i]);
                a.loop=i!=3;
                score[i]=a;
                bells[i]=Synthesize(Cue.Bell,i);
            }
            for(int i=0;i<voices.Length;i++)voices[i]=Add("Impact");
            int n=Enum.GetValues(typeof(Cue)).Length;
            clips=new AudioClip[n];
            last=new double[n];
            for(int i=1;i<n;i++)
            {
                if(i!=(int)Cue.Bell) clips[i]=Synthesize((Cue)i,0);
                last[i]=-1;
            }
        }
        public void Update(Adventure state,Panel screen,float dt,float volume,float effects)
        {
            Kiln(state,screen==Panel.Walk,dt,effects);
            var air=state.Flight;
            bool flying=screen==Panel.Soaring&&air!=null;
            float speed=flying?Clamp01(air.Speed/15):0;
            if(flying)
            {
                if(!wing.clip)wing.clip=Slipstream();
                if(!wing.isPlaying&&effects>0)wing.Play();
                wing.panStereo=Clamp(air.Sway*.012f,-.21f,.21f);
                wing.pitch=.74f+.54f*speed;
            }
            wing.volume=MoveTowards(wing.volume,(flying?.105f+.38f*speed:0)*effects,dt*1.72f);
            if(wing.isPlaying&&wing.volume<.001f&&(!flying||effects<=0))wing.Stop();
            if(state.Battling) hold=3.1f;
            else hold=Max(0,hold-dt);
            int next=screen==Panel.Cover?0:screen==Panel.Finale?3:hold>0?2:
                Abs(state.Pos.X)<29&&state.Pos.Z<15?0:1;
            if(previous!=next)
            {
                if(next==3 || !score[next].isPlaying)score[next].Play();
                previous=next;
            }
            float dip=screen==Panel.Walk||screen==Panel.Cover||screen==Panel.Finale||screen==Panel.Lantern||flying?1:.53f;
            for(int i=0;i<score.Length;i++)
            {
                var a=score[i];
                float target=i==next?volume*(i==2?.4f:i==3?.76f:.54f)*dip:0;
                a.volume=MoveTowards(a.volume,target,dt*(i==3?.87f:.34f));
                if(a.isPlaying && a.volume<.001f&&i!=next)a.Stop();
            }
        }
        public void Play(Signal s,V listener,float level)
        {
            if(level<=0 || s.Sound==Cue.Info) return;
            int id=(int)s.Sound;
            if(Time.unscaledTimeAsDouble-last[id]<(s.Sound==Cue.Step?.107:.035))return;
            last[id]=Time.unscaledTimeAsDouble;
            float distance=V.Dist(s.Pos,listener);
            float gain=Clamp01(1-distance/27);
            if(gain<=.02f)return;
            var a=voices[voice++%voices.Length];
            a.clip=s.Sound==Cue.Bell?bells[Clamp(s.Amount,0,3)]:clips[id];
            a.volume=Min(1,level*gain*(s.Sound switch{
                Cue.Step=>.164f,Cue.Pulse=>.25f,Cue.Arrow=>.34f,Cue.Take=>.392f,Cue.Hit=>.52f,
                Cue.Blade=>.44f,Cue.Howl=>.39f,_=>.63f
            }));
            a.pitch=s.Sound==Cue.Bell?1:1+(float)noise.NextDouble()*.106f-.053f;
            if(s.Sound==Cue.Scald)a.pitch=s.Amount switch
            {
                (int)Hazard.Wave=>.77f,(int)Hazard.Fork=>1.22f,_=>1
            };
            a.panStereo=s.Sound==Cue.Prism?s.Amount*.46f:Clamp((s.Pos.X-listener.X)*.041f,-.41f,.41f);
            a.Play();
        }
        AudioClip Synthesize(Cue c,int bell)
        {
            float duration=c switch {
                Cue.Cup=>.41f,Cue.Dip=>1.51f,Cue.Axle=>1.07f,
                Cue.Prism=>.78f,Cue.Scald=>.87f,Cue.Flow=>.72f,Cue.Fracture=>.84f,
                Cue.Bell=>1.48f,Cue.Blast=>1.08f,Cue.Knock=>.66f,Cue.Howl=>.904f,
                Cue.Defeat=>1.402f,Cue.Warp=>1.083f,Cue.Upgrade=>.733f,Cue.Victory=>1.28f,
                Cue.Heal=>.65f,Cue.Clear=>.83f,Cue.Step=>.137f,Cue.Hit=>.213f,_=>.392f
            };
            var pcm=new float[(int)(SampleRate*duration)];
            float low=0,lastNoise=0,phase=0;
            for(int i=0;i<pcm.Length;i++)
            {
                float t=i/(float)SampleRate,u=t/duration;
                float air=(float)(noise.NextDouble()*2-1);
                low=Lerp(low,air,.085f);
                float sh=air-lastNoise;lastNoise=air;
                float wave;
                switch(c)
                {
                    case Cue.Cup:
                        float china=t*2*PI*(1694-76*u);
                        wave=(.184f*Sin(china)+.084f*Sin(china*1.35f)+.063f*Sin(china*2.569f)
                            +sh*.37f*Exp(-161*t))*Exp(-8.8f*u);
                        break;
                    case Cue.Dip:
                        float stream=.75f+.21f*Sin(28*u)*Sin(134*u)+.13f*Cos(15*u);
                        float eddy=Sin(PI*Pow(u,.484f))*(1-u*.77f)*stream;
                        phase+=2*PI*(186+279*Sin(17*u)*Sin(17*u))/SampleRate;
                        wave=(low*1.147f+.032f*sh+.035f*Sin(phase))*eddy;
                        break;
                    case Cue.Axle:
                        float axle=Sin(PI*Pow(u,.768f));
                        float grit=Exp(-55*Repeat(t+.183f,.234f));
                        phase+=2*PI*(122+73*axle+13*Sin(26*u)+low*11)/SampleRate;
                        wave=((.067f*Sin(phase)+.064f*Sin(2.83f*phase)+low*.89f)*axle
                            +(sh*.136f+.18f*Sin(phase*.47f))*grit)*(1-u*.79f);
                        break;
                    case Cue.Prism:
                        // A fingertip catching the edge of a thick, irregular pane.
                        float ping=2*PI*t*(1423-13*u);
                        wave=(.39f*Sin(ping)+.148f*Sin(ping*1.787f)*Exp(-3*u)+.094f*Sin(ping*3.18f)
                            +sh*.226f*Exp(-82*t))*Exp(-5.3f*u);
                        break;
                    case Cue.Flow:
                        phase+=2*PI*(146+112*u+32*Sin(u*19))/SampleRate;
                        wave=(1.61f*low+.119f*Sin(phase)+sh*.076f)*Sin(PI*Sqrt(u))*(1-u*.74f);
                        break;
                    case Cue.Scald:
                        phase+=2*PI*(83+33*u+13*Sin(u*35))/SampleRate;
                        float burst=1-.47f*Abs(Sin(11*u+u*u*5));
                        wave=(low*1.83f+.185f*Sin(phase)+.093f*sh)*burst*Sin(PI*Pow(u,.76f));
                        break;
                    case Cue.Fracture:
                        float splinter=2*PI*t*(2321-152*u);
                        float scatter=Abs(Sin(35*u)*Sin(86*u))+.21f;
                        phase+=2*PI*(57+83*Exp(-t*15))/SampleRate;
                        wave=(.51f*Sin(phase)+low*1.48f)*Exp(-7*u)
                            +scatter*(.202f*Sin(splinter)+.153f*Sin(splinter*1.556f)+.198f*sh)*Exp(-4.4f*u);
                        break;
                    case Cue.Knock:case Cue.Hit:case Cue.Crack:case Cue.Hurt:case Cue.Step:
                        float thud=c==Cue.Step?112:c==Cue.Knock?74:184;
                        phase+=thud*(1+2*Exp(-t*58))*2*PI/SampleRate;
                        wave=(.62f*Sin(phase)+low*1.72f+air*Exp(-81*t)*.58f)*Exp(-7*u);break;
                    case Cue.Bell:case Cue.Parry:case Cue.Block:case Cue.Drop:case Cue.Take:case Cue.Task:
                        float hz=c==Cue.Bell?BellPitch(bell):c==Cue.Take?1120:c==Cue.Drop?620:c==Cue.Block?311:734;
                        float x=t*hz*2*PI;
                        wave=(.422f*Sin(x)+.223f*Sin(2.716f*x)*Exp(-7*u)+.134f*Sin(4.202f*x)*Exp(-11*u)
                            +sh*.171f*Exp(-130*t))*Exp(-4.3f*u);break;
                    case Cue.Blade:case Cue.Arrow:case Cue.Rush:case Cue.Miss:case Cue.Blast:
                        phase+=2*PI*(81+168*(1-u))/SampleRate;
                        wave=(low*(c==Cue.Blast?2.36f:1.75f)+sh*.085f+(c==Cue.Blast?Sin(phase)*.31f:0))
                            *Sin(PI*Sqrt(u))*(1-u);break;
                    case Cue.Pulse:case Cue.Howl:case Cue.Defeat:
                        phase+=2*PI*(c==Cue.Pulse?210+u*291:c==Cue.Howl?151+Sin(u*PI)*131:227-u*188)/SampleRate;
                        wave=(Sin(phase)*.324f+Sin(phase*1.047f)*.171f+low*.934f)*Sin(PI*Sqrt(u));break;
                    default:
                        phase+=2*PI*(277+u*(c==Cue.Heal?771:556))/SampleRate;
                        wave=(Sin(phase)*.291f+Sin(phase*2.091f)*.136f+low*.551f)*Sin(u*PI)*(1-u);break;
                }
                pcm[i]=Clamp(wave*Min(1,t*640)*Min(1,(1-u)*30),-.88f,.88f);
            }
            AudioClip clip=AudioClip.Create(c.ToString(),pcm.Length,1,SampleRate,false);
            clip.SetData(pcm,0);
            return clip;
        }
        // Breath through a cracked bellows and intermittent catches in the
        // pulley. A seeded noise source keeps this loop independent of combat,
        // which also makes each Windows capture reproducible.
        static AudioClip Bellows()
        {
            const int count=SampleRate*3,fade=SampleRate/3;
            var raw=new float[count+fade];
            var stream=new System.Random(61191);
            float air=0,dust=0,rattle=0,roar=0,strike=0;
            for(int i=0;i<raw.Length;i++)
            {
                float n=(float)stream.NextDouble()*2-1;
                float slow=(float)stream.NextDouble()*2-1;
                air+=(n-air)*.117f;
                dust+=(n-dust)*.29f;
                roar+=(air-roar)*.026f;
                if(stream.NextDouble()<.00043)strike=(float)stream.NextDouble()*.35f;
                strike*=.9965f;
                rattle+=(slow-rattle)*.43f;
                float grit=strike*(rattle-air);
                float rise=.69f+.31f*Sin(i*.000151f+2.7f*Sin(i*.00021f));
                raw[i]=Clamp((1.67f*roar+.55f*air+.31f*(dust-air))*rise+grit,-.82f,.82f);
            }
            var loop=new float[count];
            for(int i=0;i<count;i++)loop[i]=i<fade?Lerp(raw[i+count],raw[i],SmoothStep(0,1,(float)i/fade)):raw[i];
            var sound=AudioClip.Create("Glass furnace",count,1,SampleRate,false);
            sound.SetData(loop,0);
            return sound;
        }

        void Kiln(Adventure state,bool walking,float dt,float effects)
        {
            var g=walking?state.Refraction:null;
            if(g==null&&!furnace.isPlaying)return;
            if(g!=null)
            {
                if(!furnace.clip)furnace.clip=Bellows();
                if(!furnace.isPlaying&&effects>0)furnace.Play();
                furnace.panStereo=Clamp(g.Rail*.43f,-.41f,.41f);
                furnace.pitch=MoveTowards(furnace.pitch,
                    g.Frail?.75f:g.Attached?.95f+.22f*g.Fill+.14f*g.Warning:.83f,dt*1.93f);
            }
            float strength=g==null?0:g.Waiting?.12f:g.Frail?.21f:.23f+.16f*g.Fill+.112f*g.Warning;
            furnace.volume=MoveTowards(furnace.volume,strength*effects,dt*1.6f);
            if(furnace.isPlaying&&furnace.volume<.001f&&(g==null||effects<=0))furnace.Stop();
        }

        // Two moving averages of the same noise make the cloth hiss and the
        // lower buffeting. The crossfade spans the same samples at both ends.
        static AudioClip Slipstream()
        {
            const int count=SampleRate*4,overlap=SampleRate/2;
            var raw=new float[count+overlap];
            var stream=new System.Random(27389);
            float low=0,mid=0,pressure=0;
            for(int i=0;i<raw.Length;i++)
            {
                float n=(float)stream.NextDouble()*2-1;
                low+=(n-low)*.043f;
                mid+=(n-mid)*.224f;
                pressure+=((float)stream.NextDouble()-.5f-pressure)*.00047f;
                float air=Clamp(.74f+pressure*16,.43f,1.27f);
                raw[i]=Clamp((1.37f*low+.39f*(mid-low))*air,-.86f,.86f);
            }
            var loop=new float[count];
            for(int i=0;i<count;i++)loop[i]=i<overlap?Lerp(raw[i+count],raw[i],SmoothStep(0,1,(float)i/overlap)):raw[i];
            var clip=AudioClip.Create("Canvas in the wind",count,1,SampleRate,false);
            clip.SetData(loop,0);
            return clip;
        }

        static float BellPitch(int index) => index switch {0=>391,1=>477,2=>593,_=>730};
        public void Dispose()
        {
            if(furnace){furnace.Stop();if(furnace.clip)UnityEngine.Object.Destroy(furnace.clip);}
            if(wing){wing.Stop();if(wing.clip)UnityEngine.Object.Destroy(wing.clip);}
            foreach(var v in voices)if(v)v.Stop();
            foreach(var c in clips)if(c)UnityEngine.Object.Destroy(c);
            foreach(var c in bells)if(c)UnityEngine.Object.Destroy(c);
        }
    }
}
