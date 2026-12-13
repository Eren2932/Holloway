using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public static class ServiceDetails
    {
        public static void Dress(Transform root, SurfaceLibrary m)
        {
            var bench = Node(root,"Inspection bench",new Vector3(-1.39f,0,-2.39f));
            Box(bench,"Top",new Vector3(0,.83f,0),new Vector3(1.94f,.08f,.8f),m.Door,true);
            foreach (int x in new[]{-1,1})
            foreach (int z in new[]{-1,1})
                Box(bench,"Angle steel",new Vector3(.86f*x,.4f,.31f*z),new Vector3(.065f,.8f,.065f),m.Rust,true);
            Box(bench,"Apron",new Vector3(0,.724f,0),new Vector3(1.8f,.14f,.7f),m.Trim);
            for (int i=0; i<3; ++i)
                Box(bench,"Dust cover",new Vector3(-.56f,.889f+i*.038f,-.06f),new Vector3(.48f,.037f,.31f),i==1?m.Trim:m.Ceiling)
                    .localRotation = Quaternion.Euler(0,i*7,0);
            Rack(root,m,new Vector3(2.29f,0,-2.5f),-90);
            Rack(root,m,new Vector3(-5.4f,0,4.33f),90);
            Rack(root,m,new Vector3(-3.4f,0,7),180);
            Ducts(root,m,new Vector3(0,0,.15f),0,10.9f);
            Ducts(root,m,new Vector3(1.38f,0,10),90,10.4f);
            Ducts(root,m,new Vector3(-3.55f,0,2.72f),0,4.52f);
            Grille(root,m,new Vector3(1.238f,1.84f,2.35f),-90);
            Grille(root,m,new Vector3(4.3f,.57f,11.235f),180);
            Grille(root,m,new Vector3(-1.233f,.53f,8.6f),90);
            for (int j=0;j<3;j++)
            {
                var tank = Node(root,"Oil drum",new Vector3(-4.32f+j*.78f,0,3.1f));
                Tube(tank,"Barrel",Vector3.up*.465f,.326f,.93f,Vector3.zero,m.Door,true);
                for (int i=0;i<4;i++)
                    Tube(tank,"Rim",Vector3.up*(.025f+.293f*i),.339f,.038f,Vector3.zero,m.Rust);
                Tube(tank,"Plug",new Vector3(.19f,.94f,.08f),.038f,.022f,Vector3.zero,m.Trim);
            }
            var drain = Node(root,"Drain",new Vector3(.53f,.003f,6.75f));
            Box(drain,"Sump",Vector3.zero,new Vector3(.46f,.005f,.46f),m.Trim);
            for (int i=-5;i<=5;i++)
                Box(drain,"Slat",new Vector3(.04f*i,.006f,0),new Vector3(.017f,.009f,.435f),m.Rust);
            var box = Node(root,"Junction",new Vector3(9.64f,1.44f,8.84f));
            Box(box,"Cabinet",Vector3.zero,new Vector3(.69f,.94f,.2f),m.Door,true);
            Box(box,"Cover",new Vector3(0,0,.106f),new Vector3(.61f,.84f,.025f),m.Ceiling);
            for (int k=0;k<4;++k)
            {
                Tube(box,"Cable",new Vector3(-.2f+.105f*k,1,0),.024f,1.07f,Vector3.zero,m.Trim);
                Box(box,"Louvers",new Vector3(0,.29f-.047f*k,.13f),new Vector3(.41f,.02f,.025f),m.Trim);
            }
        }

        static void Grille(Transform root, SurfaceLibrary m, Vector3 pos, float yaw)
        {
            var g = Node(root,"Return air",pos,yaw);
            Box(g,"Frame",Vector3.zero,new Vector3(.88f,.53f,.043f),m.Trim);
            for (int i=-4;i<=4;i++)
                Box(g,"Blade",new Vector3(0,.051f*i,.031f),new Vector3(.79f,.028f,.052f),m.Rust)
                    .localRotation = Quaternion.Euler(23,0,0);
        }

        static void Ducts(Transform root, SurfaceLibrary m, Vector3 start, float yaw, float length)
        {
            var t = Node(root,"Pipe run",start,yaw);
            for (int i=0;i<2;i++)
            {
                float x = .81f+.23f*i;
                Tube(t,"Pipe",new Vector3(x,2.57f,length*.5f),.055f+.022f*i,length,new Vector3(90,0,0),i==0?m.Rust:m.Band);
                for (float z=.91f;z<length;z+=2.06f)
                {
                    Tube(t,"Coupler",new Vector3(x,2.57f,z),.078f+.022f*i,.073f,new Vector3(90,0,0),m.Trim);
                    Box(t,"Hanger",new Vector3(x,2.735f,z),new Vector3(.031f,.36f,.045f),m.Rust);
                    if (i==0) Box(t,"Beam",new Vector3(0,2.89f,z),new Vector3(2.54f,.22f,.19f),m.Ceiling);
                }
            }
        }

        static void Rack(Transform root, SurfaceLibrary m, Vector3 pos, float yaw)
        {
            var t = Node(root,"Stores",pos,yaw);
            foreach (int side in new[]{-1,1})
            foreach (int back in new[]{-1,1})
                Box(t,"Rail",new Vector3(.97f*side,1,.28f*back),new Vector3(.05f,2,.054f),m.Rust,true);
            for (int i=0;i<4;i++)
            {
                float y = .21f+.55f*i;
                Box(t,"Shelf",new Vector3(0,y,0),new Vector3(2,.043f,.6f),m.Trim,true);
                for (int j=0;j<3;j++)
                {
                    if ((i+j)%4==0) continue;
                    float h = .21f+.053f*((i*3+j)%5);
                    var bin = Node(t,"Bin",new Vector3(-.61f+.62f*j,y+.024f,.01f),i*3-j*4);
                    Box(bin,"Case",Vector3.up*h*.5f,new Vector3(.51f,h,.43f),i%2==0?m.Band:m.Ceiling);
                    Box(bin,"Label",new Vector3(0,h*.64f,.218f),new Vector3(.22f,.074f,.009f),m.Wall);
                    Box(bin,"Pull",new Vector3(0,h*.33f,.229f),new Vector3(.112f,.026f,.034f),m.Rust);
                }
            }
        }
    }
}
