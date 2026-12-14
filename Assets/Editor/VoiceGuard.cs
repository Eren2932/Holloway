using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Holloway.Editor
{
    public static class VoiceGuard
    {
        [MenuItem("Holloway/Check Russian voices")]
        public static void Verify()
        {
            const string root="Assets/Resources/";
            var sheet=AssetDatabase.LoadAssetAtPath<TextAsset>(root+VoiceTrack.Index+".txt");
            if (!sheet) throw new BuildFailedException("RU voice index missing. Use the rendered Holloway_src.zip, not the template.");
            var names=new HashSet<string>(); var captions=new HashSet<string>();
            int wake=0,talk=0,notice=0;
            foreach (string row in sheet.text.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(row)) continue;
                string[] c=row.TrimEnd('\r').Split('\t');
                if (c.Length!=5 || !names.Add(c[0]) || !captions.Add(c[4]) || string.IsNullOrWhiteSpace(c[4]))
                    throw new BuildFailedException("Bad or duplicate RU voice row: "+row);
                var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(root+VoiceTrack.Folder+"/"+c[0]+".wav");
                if (!clip || clip.channels!=1 || clip.length<.27f || clip.length>18 || clip.frequency<16000)
                    throw new BuildFailedException("Missing/invalid speech: "+c[0]);
                float slot=float.Parse(c[2],CultureInfo.InvariantCulture),gap=float.Parse(c[3],CultureInfo.InvariantCulture);
                if (c[1]=="W") wake++; else if (c[1]=="D") talk++; else if (c[1]=="N") notice++;
                if (c[1]!="N" && (slot<=.08f || (slot-.08f)/VoiceTrack.Rate(slot,gap,c[4].Length,clip.length)<clip.length+.12f))
                    throw new BuildFailedException("Short slot: "+c[0]);
            }
            if (names.Count!=VoiceTrack.Required || wake!=4 || talk!=34 || notice!=29)
                throw new BuildFailedException("Incomplete RU voice track: "+names.Count);
            Debug.Log("[Holloway] RU: 4 wake, 34 dialogue, 29 reactions");
        }
    }
}
