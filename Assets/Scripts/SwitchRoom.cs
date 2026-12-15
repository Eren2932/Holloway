using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public static class SwitchRoom
    {
        public static void Build(Transform site, SurfaceLibrary m, SoundBank bank, Chapter state, ChapterItem[] slots)
        {
            var t = Node(site,"Exchange",Vector3.zero);
            Ward.Beacon(t,m,new Vector3(8.8f,2,4.1f),-90);
            var lamp = new Material(m.Bulb);
            lamp.Emit(new Color(2.25f,.31f,.012f));
            for (int i=0;i<4;i++)
            {
                var rack = Node(t,"Patch bay",new Vector3(4.2f+i*1.23f,0,2.52f));
                Box(rack,"Cabinet",Vector3.up*1.14f,new Vector3(1.17f,2.28f,.72f),m.Trim,true);
                for (int j=0;j<7;j++)
                {
                    Box(rack,"Module",new Vector3(0,.27f+j*.29f,.373f),new Vector3(1,.26f,.05f),j==3?m.Door:m.Band);
                    Box(rack,"Slot",new Vector3(-.1f,.29f+j*.29f,.405f),new Vector3(.58f,.055f,.018f),m.Trim);
                    if ((i+2*j)%3==0) Box(rack,"Signal",new Vector3(.37f,.29f+j*.29f,.407f),new Vector3(.062f,.028f,.019f),lamp);
                }
                Tube(rack,"Feed",new Vector3(.34f,2.63f,0),.05f,.74f,Vector3.zero,m.Rust);
            }
            ServiceDetails.Rack(t,m,new Vector3(3.51f,0,7.05f),90);
            var panel = Node(t,"Line selector",new Vector3(8.68f,1.27f,4.1f),-90);
            Box(panel,"Enclosure",Vector3.zero,new Vector3(.94f,.94f,.4f),m.Door,true);
            Box(panel,"Insulator",new Vector3(0,0,.205f),new Vector3(.55f,.55f,.04f),m.Trim);
            Box(panel,"Status",new Vector3(0,.362f,.22f),new Vector3(.5f,.055f,.046f),lamp);
            var hub = Node(panel,"Transfer",Vector3.forward*.27f);
            var lever = Node(hub,"Throw",Vector3.zero);
            lever.localRotation = Quaternion.Euler(28,0,0);
            foreach(int sign in new[]{-1,1})
                Box(lever,"Contact",new Vector3(.154f*sign,0,.13f),new Vector3(.045f,.043f,.26f),m.Rust);
            Tube(lever,"Grip",Vector3.forward*.26f,.045f,.43f,new Vector3(0,0,90),m.Ochre);
            Hardware.Trunnion(hub,lever,m,.26f,.411f);
            slots[3] = ChapterItem.Bind(hub,state,Item.Line,new Vector3(1,1,.65f),bank,lever,lamp);
            for (int i=0;i<3;i++)
            {
                var crt = Node(t,"Monitor",new Vector3(4.92f+.51f*i,1.09f,5.94f));
                Box(crt,"Shell",Vector3.zero,new Vector3(.49f,.43f,.31f),m.Band,true);
                Box(crt,"Glass",Vector3.back*.165f,new Vector3(.41f,.34f,.04f),m.Trim);
                if (i==1) Box(crt,"Trace",Vector3.back*.19f,new Vector3(.34f,.008f,.01f),lamp);
            }
        }
    }
}
