using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public static class Ward
    {
        public static Transform Build(Transform site, SurfaceLibrary m)
        {
            var t = Node(site,"Infirmary",Vector3.zero);
            var bed = Node(t,"Trolley",new Vector3(-3.36f,0,-4.57f),-6);
            Box(bed,"Frame",Vector3.up*.52f,new Vector3(1.01f,.13f,2.19f),m.Trim,true);
            Box(bed,"Vinyl",Vector3.up*.68f,new Vector3(.96f,.20f,2.13f),m.Band);
            Box(bed,"Pillow",new Vector3(.04f,.84f,-.72f),new Vector3(.76f,.13f,.47f),m.Canvas).localRotation=Quaternion.Euler(-6,7,0);
            for (int i=0;i<6;i++)
                Box(bed,"Pleat",new Vector3(.02f,.79f,.26f+.14f*i),new Vector3(.97f,.04f+i*.006f,.16f),m.Canvas).localRotation=Quaternion.Euler(i%2==0?8:-7,0,0);
            foreach (int s in new[]{-1,1})
            {
                for (int j=-1;j<=1;j+=2)
                {
                    var at = new Vector3(.44f*s,0,.98f*j);
                    Tube(bed,"Castor",at+Vector3.up*.087f,.087f,.05f,new Vector3(0,0,90),m.Trim);
                    Tube(bed,"Leg",at+Vector3.up*.54f,.027f,.82f,Vector3.zero,m.Rust);
                }
                Tube(bed,"Guard",new Vector3(0,.94f,.98f*s),.027f,.9f,new Vector3(0,0,90),m.Rust);
            }
            var stand = Node(t,"IV stand",new Vector3(-3.96f,0,-2.95f));
            Tube(stand,"Pole",Vector3.up,.019f,2,Vector3.zero,m.Rust);
            Tube(stand,"Base",Vector3.up*.04f,.21f,.08f,Vector3.zero,m.Trim);
            Tube(stand,"Hook",Vector3.up*2,.014f,.44f,new Vector3(0,0,90),m.Rust);
            Box(stand,"Saline",new Vector3(.15f,1.86f,0),new Vector3(.135f,.26f,.065f),m.Wall);
            Tube(stand,"Line",new Vector3(.15f,1.23f,0),.005f,1,Vector3.zero,m.Trim);
            ServiceDetails.Rack(t,m,new Vector3(-3.04f,0,-.55f),180);
            // Opaque folded privacy screen. One continuous collision shape.
            var rail = Node(t,"Privacy rail",new Vector3(1.34f,0,-5.03f));
            var hull = rail.gameObject.AddComponent<BoxCollider>();
            hull.center = Vector3.up*1.2f;
            hull.size = new Vector3(.16f,2.4f,3.74f);
            Tube(rail,"Rail",Vector3.up*2.34f,.03f,3.78f,new Vector3(90,0,0),m.Rust);
            for (int i=0;i<24;i++)
            {
                float z = -1.78f+i*.155f;
                var fold = Node(rail,"Fold",new Vector3(0,0,z),i%2==0?29:-29);
                Box(fold,"Canvas",new Vector3(0,1.22f,0),new Vector3(.025f,2.14f,.185f),m.Canvas);
                Box(fold,"Hem",new Vector3(0,.23f,0),new Vector3(.03f,.04f,.185f),m.Trim);
                Tube(fold,"Tab",new Vector3(0,2.31f,0),.012f,.11f,Vector3.zero,m.Ochre);
            }
            for (int i=0;i<3;i++)
            {
                var locker = Node(t,"Locker",new Vector3(3.52f,0,-.69f-i*.68f),-90);
                Box(locker,"Steel",Vector3.up*1.03f,new Vector3(.64f,2.06f,.61f),m.Door,true);
                for (int j=0;j<5;j++) Box(locker,"Air",new Vector3(0,1.86f-j*.045f,.31f),new Vector3(.36f,.022f,.023f),m.Trim);
                Box(locker,"Pull",new Vector3(.2f,1,.33f),new Vector3(.046f,.2f,.065f),m.Rust);
            }
            var shelf = Node(t,"Charging shelf",new Vector3(2.76f,0,-6.44f),180);
            Box(shelf,"Top",Vector3.up*.83f,new Vector3(1.96f,.08f,.77f),m.Wood,true);
            Box(shelf,"Cupboard",Vector3.up*.4f,new Vector3(1.86f,.8f,.69f),m.Door,true);
            for (int i=-1;i<2;i++)
            {
                Box(shelf,"Drawer",new Vector3(i*.6f,.47f,-.35f),new Vector3(.574f,.54f,.033f),m.Band);
                Box(shelf,"Handle",new Vector3(i*.6f,.65f,-.38f),new Vector3(.18f,.026f,.048f),m.Rust);
                Tube(shelf,"Cell",new Vector3(.56f+i*.095f,.945f,.14f),.037f,.15f,Vector3.zero,m.Ochre);
            }
            Beacon(t,m,new Vector3(2.76f,1.85f,-6.8f),0);
            return shelf;
        }

        public static void Beacon(Transform t, SurfaceLibrary m, Vector3 pos, float yaw)
        {
            var baseT = Node(t,"Emergency light",pos,yaw);
            var red = new Material(m.Bulb);
            red.SetColor("_Glow",new Color(.96f,.082f,.018f));
            Box(baseT,"Mount",Vector3.zero,new Vector3(.48f,.21f,.12f),m.Trim);
            Box(baseT,"Glass",Vector3.forward*.071f,new Vector3(.41f,.13f,.072f),red);
            for (int i=-2;i<=2;i++) Box(baseT,"Cage",new Vector3(i*.08f,0,.114f),new Vector3(.012f,.188f,.015f),m.Rust);
        }
    }
}
