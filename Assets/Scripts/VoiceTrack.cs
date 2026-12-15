using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Holloway
{
    // Dialogue is a single foreground bus, not a sound attached to a landing that can be unloaded.
    // Use the displayed line (including punctuation) as a key. A changed/unknown caption stays silent.
    public sealed class VoiceTrack
    {
        public const string Folder="VoiceRU", Index="VoiceIndex";
        public const int Required=67;
        readonly AudioSource speaker;
        readonly Dictionary<string,Take> lines=new Dictionary<string,Take>(StringComparer.Ordinal);
        readonly Dictionary<string,float> repeats=new Dictionary<string,float>();
        sealed class Take
        {
            public AudioClip Clip;
            public string Group;
            public float Rate;
        }
        string last, group;
        bool held;
        float pace=1, clock;
        // In the subtitle edition use the cue end. With a take, stop when actual audio ends.
        public bool DialogueActive => group=="D" && (last==null || !lines.TryGetValue(last,out var take) || take.Group!="D" || Talking);
        public bool Talking => !held && speaker.isPlaying;
        // Optional takes run at their own pitch, not the stretched story rate.
        public float SatoPhase(Passage story)
        {
            if (group=="D" && last==story.Text && Talking)
            {
                var clip=speaker.clip;
                if (clip && clip.samples>0) return Mathf.Clamp01((float)speaker.timeSamples/clip.samples);
            }
            return story.SatoPhase();
        }

        // Only the local story clock changes. Samples always play at their recorded pitch and speed.
        public static float Rate(float slot,float gap,int letters,float length)
        {
            if (slot<=0) return 1;
            float target=gap>0 ? Mathf.Max(Mathf.Min(slot,Mathf.Max(1.58f,letters/14f)),length+gap) : Mathf.Max(slot,length+.26f);
            // Entering from a fast cue can consume up to 1.55 * .05 seconds before LateUpdate plays us.
            // Keep an actual 150 ms clearance even on the first frame of a much longer performance.
            float safe=(slot-.08f)/(length+.15f);
            return Mathf.Min(safe,Mathf.Min(1.55f,slot/target));
        }
        public VoiceTrack(Transform root,SoundBank sound)
        {
            speaker=sound.Source(Parts.Node(root,"Speech RU",Vector3.zero),false);
            speaker.priority=8;
            var index=Resources.Load<TextAsset>(Index);
            if (!index) return;
            foreach (string row in index.text.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(row)) continue;
                string[] c=row.TrimEnd('\r').Split('\t');
                if (c.Length!=5 || !float.TryParse(c[2],NumberStyles.Float,CultureInfo.InvariantCulture,out float slot) ||
                    !float.TryParse(c[3],NumberStyles.Float,CultureInfo.InvariantCulture,out float gap)) continue;
                var clip=Resources.Load<AudioClip>(Folder+"/"+c[0]);
                if (clip && !lines.ContainsKey(c[4])) lines.Add(c[4],new Take { Clip=clip,Group=c[1],Rate=Rate(slot,gap,c[4].Length,clip.length) });
            }
            if (lines.Count!=Required) Debug.LogWarning("[Holloway] RU voice lines loaded: "+lines.Count+"/"+Required);
        }
        public float Delta(string current,float dt)
        {
            return current!=null && current==last && group!="N" ? dt*pace : dt;
        }
        public void Sync(Chapter state,ChapterHud hud,bool blocked,float dt)
        {
            // System pause is handled separately by AudioListener.pause. The reader and panorama
            // freeze the story clock but do not freeze the room tone. Never restart a held take.
            if (blocked)
            {
                if (!held && speaker.isPlaying) { speaker.Pause(); held=true; }
                return;
            }
            clock+=dt;
            string kind=hud.Intro ? "W" : !string.IsNullOrEmpty(state.Next.Text) ? "D" : "N";
            string line=kind=="W" ? hud.WakeLine : kind=="D" ? state.Next.Text : state.Remaining>0 ? state.Notice : null;
            if (line==last && group==kind)
            {
                if (held) { speaker.UnPause(); held=false; }
                return;
            }
            speaker.Stop(); held=false; pace=1; last=line; group=kind;
            if (string.IsNullOrEmpty(line) || !lines.TryGetValue(line,out var take) || take.Group!=kind) return;
            if (kind=="N")
            {
                if (repeats.TryGetValue(line,out float until) && clock<until) return;
                repeats[line]=clock+take.Clip.length+3;
                state.KeepNotice(take.Clip.length+.22f);
            }
            speaker.clip=take.Clip;
            speaker.volume=kind=="N" ? .78f : .94f;
            speaker.Play();
            pace=take.Rate;
        }
    }
}
