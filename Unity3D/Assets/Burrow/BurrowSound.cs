using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        private AudioSource music, finale;
        private readonly AudioSource[] cues = new AudioSource[6];
        private AudioClip lift, nest;
        private int nextVoice, liftNote, nestNote;
        private float duckUntil;
        private bool musicStarted, platformMuted;
        internal bool AudioSilenced => platformMuted || AdIsPlaying;
        private static readonly float[] Pitches = { 1f, 1.12246f, .94387f, 1f, 1.25992f };
        private static readonly float[] ThemeSfx = { 1f, 1.0293f, .97153f, 1.04427f, .9857f };
        private static readonly float[] ThemeFinale = { 1f, 1.0293f, .97153f, 1.05946f, 1f };

        private AudioSource Voice()
        {
            var source=gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.spatialBlend=0;
            return source;
        }

        private void SetupSound()
        {
            gladeCamera.gameObject.AddComponent<AudioListener>();
            music=Voice();
            music.clip=Resources.Load<AudioClip>("Sound/MapleWalk");
            music.loop=true;
            music.volume=0;
            finale=Voice();
            finale.clip=Resources.Load<AudioClip>("Sound/Postcard");
            lift=Resources.Load<AudioClip>("Sound/Lift");
            nest=Resources.Load<AudioClip>("Sound/Nest");
            for(int i=0;i<cues.Length;i++)cues[i]=Voice();
            platformMuted=CrazyPortal.IsPlatformMuted();
            ApplyMasterMute();
        }

        public void OnPlatformMuteChanged(int muted)
        {
            platformMuted=muted!=0;
            ApplyMasterMute();
        }

        internal void ApplyMasterMute()
        {
            bool silent=AudioSilenced;
            AudioListener.pause=silent;
            AudioListener.volume=silent?0f:1f;
            if(!silent)return;
            if(music!=null)music.volume=0f;
            if(finale!=null)finale.Stop();
            foreach(var voice in cues)if(voice!=null)voice.Stop();
        }

        private void UpdateSound()
        {
            // Web browsers unlock playback on interaction. Keep a single loop
            // across screens and levels, independent of the simulation speed.
            if(!musicStarted && !AudioSilenced && (Input.anyKeyDown || Input.touchCount>0 || Input.GetMouseButtonDown(0)))
            {
                musicStarted=true;
                music.Play();
            }
            if(AudioSilenced)
            {
                if(music!=null)music.volume=0f;
                return;
            }
            float duck=Time.unscaledTime<duckUntil && EffectsLevel>0 ? .29f : 1f;
            float target=Mathf.Max(0,MusicLevel)*.25f*.78f*duck;
            music.volume=Mathf.MoveTowards(music.volume,target,Time.unscaledDeltaTime*3);
        }

        private void SoundBead(bool arrival)
        {
            if(AudioSilenced || EffectsLevel<=0)return;
            // Reuse a bounded pool on busy 2x boards. Soften overlapping notes
            // without dropping individual pickups or changing the route timing.
            int busy=0;
            foreach(var voice in cues)if(voice.isPlaying)busy++;
            var source=cues[nextVoice];
            nextVoice=(nextVoice+1)%cues.Length;
            int theme = ((LevelIndex / 2) % ThemeSfx.Length + ThemeSfx.Length) % ThemeSfx.Length;
            source.clip=arrival?nest:lift;
            source.pitch=Pitches[(arrival?nestNote++:liftNote++)%Pitches.Length]*ThemeSfx[theme];
            source.volume=EffectsLevel*.25f*(arrival?.79f:.65f)/Mathf.Sqrt(1+busy*.65f);
            source.Play();
            if(!arrival || !Cleared)return;
            duckUntil=Time.unscaledTime+finale.clip.length;
            finale.pitch=ThemeFinale[theme];
            finale.volume=EffectsLevel*.25f;
            finale.Play();
        }

        private void SoundWaveUnlock()
        {
            if(AudioSilenced || EffectsLevel<=0 || nest==null)return;
            var source=cues[nextVoice];
            nextVoice=(nextVoice+1)%cues.Length;
            source.clip=nest;
            source.pitch=1.33484f;
            source.volume=EffectsLevel*.25f*.52f;
            source.Play();
        }

        private void AdjustEffects()
        {
            // A change is audible even from settings on the first visit.
            foreach(var voice in cues)voice.Stop();
            finale.Stop();
            duckUntil=0;
            if(AudioSilenced || EffectsLevel<=0)return;
            var preview=cues[0];
            preview.clip=nest;
            preview.pitch=1;
            preview.volume=EffectsLevel*.25f*.79f;
            preview.Play();
        }
    }
}
