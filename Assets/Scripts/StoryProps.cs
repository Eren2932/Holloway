using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public static class StoryProps
    {
        public static Material Place(Transform site, SurfaceLibrary m, SoundBank bank,
            Chapter state, ChapterItem[] slots)
        {
            var brass = new Material(m.Ochre);
            brass.SetColor("_Glow",new Color(.33f,.19f,.035f));
            PaperModel.Place(site,state,slots,bank,m,0,new Vector3(-1.5f,.875f,-2.85f),-8);
            PaperModel.Place(site,state,slots,bank,m,1,new Vector3(-3.48f,.875f,5.97f),11);
            PaperModel.Place(site,state,slots,bank,m,2,new Vector3(5.4f,.875f,5.52f),-5);
            // Keep the key clear of both the paper hit box and the folder.
            var key = Node(site,"Б-02",new Vector3(-3.827f,.886f,5.853f),-18);
            var gold = new Material(m.Ochre);
            gold.SetColor("_Glow",new Color(.38f,.24f,.055f));
            Tube(key,"Bow",new Vector3(0,0,.046f),.039f,.016f,Vector3.zero,gold);
            Tube(key,"Inlay",new Vector3(0,.009f,.046f),.021f,.003f,Vector3.zero,m.Trim);
            Box(key,"Shaft",new Vector3(0,0,-.043f),new Vector3(.019f,.012f,.133f),gold);
            for (int i=0;i<3;i++) Box(key,"Bit",new Vector3(.011f,0,-.101f+.014f*i),new Vector3(.04f-.006f*i,.012f,.009f),gold);
            Box(key,"Enamel tag",new Vector3(0,0,.117f),new Vector3(.072f,.009f,.072f),m.Band);
            slots[(int)Item.Key] = ChapterItem.Bind(key,state,Item.Key,new Vector3(.203f,.105f,.316f),bank);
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
            // Supply LED is local. Interlock and recorder use the ready circuit.
            lamp = new Material(lamp);
            Box(site,"Interlock",new Vector3(11.87f,2.48f,10),new Vector3(.09f,.085f,.54f),lamp);
            var lift = Node(site,"Freight lift",new Vector3(16.35f,0,10),-90);
            foreach (int side in new[]{-1,1})
            {
                Box(lift,"Gate",new Vector3(.448f*side,1.18f,0),new Vector3(.885f,2.36f,.16f),m.Door,true);
                Box(lift,"Post",new Vector3(.93f*side,1.2f,0),new Vector3(.095f,2.4f,.29f),m.Trim,true);
                for (int i=0;i<5;i++) Box(lift,"Rib",new Vector3(side*(.11f+i*.156f),1.18f,.088f),new Vector3(.031f,2.31f,.03f),m.Rust);
            }
            LiftCall.Bind(lift,state,bank);
            Box(lift,"Header",new Vector3(0,2.45f,0),new Vector3(2,.16f,.27f),m.Trim);
            var log = Node(lift,"Recorder",new Vector3(.44f,1.34f,.177f));
            Box(log,"Body",Vector3.zero,new Vector3(.53f,.68f,.144f),m.Trim,true);
            Box(log,"Display",new Vector3(0,.09f,.078f),new Vector3(.45f,.29f,.019f),lamp);
            for (int i=0;i<4;i++) Box(log,"Record",new Vector3(-.046f,.18f-i*.056f,.092f),new Vector3(.28f,.019f,.013f),m.Trim);
            Box(log,"Play",new Vector3(0,-.18f,.095f),new Vector3(.13f,.064f,.06f),brass);
            slots[5] = ChapterItem.Bind(log,state,Item.Dispatch,new Vector3(.67f,.85f,.31f),bank);
            Markings.Place(site,m);
            return lamp;
        }
    }
}
