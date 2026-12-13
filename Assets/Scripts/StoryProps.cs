using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public static class StoryProps
    {
        public static void Place(Transform site, Transform bench, SurfaceLibrary m, SoundBank bank,
            Chapter state, ChapterItem[] slots)
        {
            var paper = new Material(m.Wall) { color = new Color(1.52f,1.46f,1.31f) };
            paper.SetColor("_Glow",new Color(.13f,.115f,.087f));
            var brass = new Material(m.Ochre);
            brass.SetColor("_Glow",new Color(.33f,.19f,.035f));
            for (int i=0;i<3;i++)
            {
                var sheet = Node(bench,"Paper "+(i+1),new Vector3(-.70f+i*.395f,.875f,i == 2 ? .16f : .088f),i == 1 ? -7 : 5);
                Box(sheet,"Folded sheet",Vector3.zero,new Vector3(.268f,.01f,.34f),paper);
                Box(sheet,"Registry",new Vector3(-.049f,.006f,.124f),new Vector3(.124f,.002f,.022f),i==1?m.Rust:m.Trim);
                for (int line=0;line<9;line++)
                {
                    float len = .214f-.017f*((line+i*2)%4);
                    Box(sheet,"Ink",new Vector3(-.105f+len*.5f,.006f,.077f-line*.022f),new Vector3(len,.002f,.006f),m.Trim);
                }
                Box(sheet,"Stamp",new Vector3(.07f,.006f,-.128f),new Vector3(.067f,.002f,.03f),m.Rust);
                slots[i] = ChapterItem.Bind(sheet,state,(Item)i,new Vector3(.32f,.05f,.375f),bank);
            }
            var key = Node(bench,"Brass key",new Vector3(-.1f,.886f,-.242f),-9);
            Box(key,"Tag",new Vector3(-.081f,0,0),new Vector3(.095f,.013f,.077f),brass);
            Tube(key,"Bow",new Vector3(-.034f,.005f,0),.038f,.015f,Vector3.zero,m.Rust);
            Tube(key,"Slot",new Vector3(-.038f,.013f,0),.016f,.003f,Vector3.zero,m.Trim);
            Box(key,"Shaft",new Vector3(.05f,0,0),new Vector3(.149f,.021f,.018f),brass);
            for (int i=0;i<2;i++) Box(key,"Bit",new Vector3(.083f+i*.032f,0,-.017f),new Vector3(.017f,.018f,.038f),brass);
            slots[3] = ChapterItem.Bind(key,state,Item.Key,new Vector3(.36f,.095f,.214f),bank);

            var lamp = new Material(m.Bulb);
            lamp.SetColor("_Glow",new Color(.84f,.115f,.018f));
            var box = Node(site,"Emergency supply",new Vector3(-5.75f,1.42f,5.82f),90);
            Box(box,"Cabinet",Vector3.zero,new Vector3(.76f,.96f,.2f),m.Door,true);
            Box(box,"Face",new Vector3(0,0,.115f),new Vector3(.7f,.88f,.034f),m.Ceiling);
            for (int i=0;i<4;i++)
            {
                Tube(box,"Cable",new Vector3(-.21f+.11f*i,1,.02f),.021f,1.1f,Vector3.zero,m.Trim);
                Box(box,"Cooling slot",new Vector3(0,.35f-.041f*i,.14f),new Vector3(.37f,.017f,.022f),m.Trim);
            }
            Box(box,"Power",new Vector3(0,.12f,.15f),new Vector3(.24f,.049f,.036f),lamp);
            Box(box,"Insulator",new Vector3(0,-.116f,.145f),new Vector3(.29f,.29f,.054f),m.Trim);
            var control = Node(box,"Breaker",new Vector3(0,-.092f,.18f));
            var lever = Node(control,"Rocker",Vector3.zero);
            lever.localRotation = Quaternion.Euler(38,0,0);
            Box(lever,"Stem",new Vector3(0,0,.095f),new Vector3(.049f,.048f,.19f),m.Rust);
            Box(lever,"Grip",new Vector3(0,0,.19f),new Vector3(.285f,.06f,.075f),brass);
            slots[4] = ChapterItem.Bind(control,state,Item.Breaker,new Vector3(.76f,1.13f,.32f),bank,lever,lamp);
            // Shared material changes in place, including the statically batched threshold light.
            Box(site,"Interlock",new Vector3(11.87f,2.48f,10),new Vector3(.09f,.085f,.54f),lamp);
            var lift = Node(site,"Freight lift",new Vector3(16.35f,0,10),-90);
            foreach (int side in new[]{-1,1})
            {
                Box(lift,"Gate",new Vector3(.448f*side,1.18f,0),new Vector3(.885f,2.36f,.16f),m.Door,true);
                Box(lift,"Post",new Vector3(.93f*side,1.2f,0),new Vector3(.095f,2.4f,.29f),m.Trim,true);
                for (int i=0;i<5;i++) Box(lift,"Rib",new Vector3(side*(.11f+i*.156f),1.18f,.088f),new Vector3(.031f,2.31f,.03f),m.Rust);
            }
            Box(lift,"Header",new Vector3(0,2.45f,0),new Vector3(2,.16f,.27f),m.Trim);
            var log = Node(lift,"Recorder",new Vector3(.44f,1.34f,.177f));
            Box(log,"Body",Vector3.zero,new Vector3(.53f,.68f,.144f),m.Trim,true);
            Box(log,"Display",new Vector3(0,.09f,.078f),new Vector3(.45f,.29f,.019f),lamp);
            for (int i=0;i<4;i++) Box(log,"Record",new Vector3(-.046f,.18f-i*.056f,.092f),new Vector3(.28f,.019f,.013f),m.Trim);
            Box(log,"Play",new Vector3(0,-.18f,.095f),new Vector3(.13f,.064f,.06f),brass);
            slots[5] = ChapterItem.Bind(log,state,Item.Dispatch,new Vector3(.62f,.77f,.28f),bank);
            Markings.Place(site,m);
        }
    }
}
