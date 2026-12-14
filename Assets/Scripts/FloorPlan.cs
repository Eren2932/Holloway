using System.Collections.Generic;
using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    // Coordinates are measured from the threshold. The corridor turns east at z=10.
    public sealed class FloorPlan
    {
        public readonly List<DoorInteractable> Doors = new List<DoorInteractable>();
        public DoorInteractable Entrance { get; private set; }
        public DoorInteractable Airlock { get; private set; }
        public readonly Transform Shelf;
        public readonly Material Indicator;
        public readonly ChapterItem[] Items = new ChapterItem[Chapter.Titles.Length];
        readonly Chapter chapter;
        readonly Transform root;
        readonly SurfaceLibrary m;
        readonly PlayerController player;
        readonly SoundBank audio;

        public FloorPlan(Transform root, SurfaceLibrary materials, PlayerController p, SoundBank sound, Chapter state)
        {
            this.root = root;
            chapter = state;
            m = materials;
            player = p;
            audio = sound;
            // One floor collider across the entire plan: no controller bumps on room seams.
            Box(root,"Subfloor",new Vector3(4.425f,-.1f,2),new Vector3(23.85f,.2f,21),m.Floor,true);
            // East edge x=16.33; keep 20 mm clear of the entire moving envelope.
            Box(root,"Soffit",new Vector3(4.415f,3.1f,2),new Vector3(23.83f,.2f,21),m.Ceiling,true);
            Wall(-4.5f,-7,4,-7);
            Wall(-4.5f,-7,-4.5f,0);
            Wall(4,-7,4,0);
            Wall(-4.5f,0,-.7f,0);
            Wall(.7f,0,4,0);
            Portal(0,0,0,false);
            Wall(-1.35f,0,-1.35f,4.3f);
            Wall(-1.35f,5.7f,-1.35f,11.35f);
            Wall(1.35f,0,1.35f,3);
            Wall(1.35f,4.6f,1.35f,8.65f);
            Wall(1.35f,3,3,3);
            Wall(1.35f,4.6f,3,4.6f);
            Wall(3,2,3,3);
            Wall(3,4.6f,3,8.65f);
            Wall(3,2,9,2);
            Wall(9,2,9,8.65f);
            Box(root,"Switch room lintel",new Vector3(1.35f,2.65f,3.8f),new Vector3(.19f,.7f,1.6f),m.Trim,true);
            Box(root,"Return lintel",new Vector3(7.4f,2.65f,8.65f),new Vector3(1.6f,.7f,.19f),m.Trim,true);
            // Open service bay. Only the start and terminal thresholds have leaves.
            Box(root,"Bay header",new Vector3(-1.35f,2.69f,5),new Vector3(.18f,.62f,1.4f),m.Wall,true);
            Wall(-5.95f,2.5f,-1.35f,2.5f);
            Wall(-5.95f,7.5f,-1.35f,7.5f);
            Wall(-5.95f,2.5f,-5.95f,7.5f);
            Wall(-1.35f,11.35f,12,11.35f);
            Wall(1.35f,8.65f,6.6f,8.65f);
            Wall(8.2f,8.65f,12,8.65f);
            Wall(12,8.65f,12,9.3f);
            Wall(12,10.7f,12,11.35f);
            Portal(12,10,90,true);
            Wall(12,8.65f,16.33f,8.65f);
            Wall(12,11.35f,16.33f,11.35f);
            // Full-height pockets behind the two jambs; the former end wall sealed the car.
            Box(root,"Crown",new Vector3(16.24f,2.7f,10),new Vector3(.18f,.6f,2.7f),m.Wall,true);
            ServiceDetails.Dress(root,m);
            Waterlines.Lower(root,m);
            Shelf = Ward.Build(root,m);
            SwitchRoom.Build(root,m,audio,chapter,Items);
            Indicator = StoryProps.Place(root,m,audio,chapter,Items);
        }

        void Wall(float x1, float z1, float x2, float z2)
        {
            float length = Mathf.Abs(x1-x2)+Mathf.Abs(z1-z2);
            var t = Node(root,"Partition",new Vector3((x1+x2)*.5f,0,(z1+z2)*.5f),x1==x2?90:0);
            Box(t,"Plaster",new Vector3(0,1.5f,0),new Vector3(length,3,.18f),m.Wall,true);
            Box(t,"Scuffed dado",new Vector3(0,.54f,0),new Vector3(length,1.08f,.19f),m.Tile);
            Box(t,"Stripe",new Vector3(0,1.105f,0),new Vector3(length,.037f,.193f),m.Ochre);
            Box(t,"Skirting",new Vector3(0,.073f,0),new Vector3(length,.146f,.213f),m.Trim);
            Box(t,"Cap",new Vector3(0,.15f,0),new Vector3(length,.017f,.228f),m.Rust);
            if (length>2.8f)
                Box(t,"Bumper",new Vector3(0,.854f,0),new Vector3(length-.13f,.058f,.21f),m.Trim);
            for (float x=-length*.5f+1.8f; x<length*.5f-.2f; x+=3.35f)
                Box(t,"Expansion joint",new Vector3(x,2.05f,0),new Vector3(.012f,1.85f,.184f),m.Ceiling);
        }

        void Portal(float x, float z, float yaw, bool terminal)
        {
            var t = Node(root,terminal?"Airlock":"Threshold",new Vector3(x,0,z),yaw);
            Box(t,"Lintel",new Vector3(0,2.65f,0),new Vector3(1.4f,.7f,.18f),m.Wall,true);
            Box(t,"Header",new Vector3(0,2.28f,0),new Vector3(1.42f,.064f,.237f),m.Trim,true);
            foreach (int sign in new[]{-1,1})
            {
                Box(t,"Jamb",new Vector3(.727f*sign,1.14f,0),new Vector3(.072f,2.28f,.19f),m.Trim,true);
                Box(t,"Seal",new Vector3((sign<0 ? -.671f : .649f),1.125f,0),
                    new Vector3(sign<0 ? .042f : .086f,2.248f,.036f),m.Trim);
                foreach (int side in new[]{-1,1})
                {
                    Box(t,"Casing",new Vector3(.757f*sign,1.14f,.11f*side),new Vector3(.12f,2.28f,.039f),m.Rust);
                    Box(t,"Strike stripe",new Vector3(.757f*sign,1.057f,.134f*side),new Vector3(.091f,.146f,.011f),m.Ochre);
                }
            }
            var door = DoorInteractable.Create(t,m,player,audio,chapter,terminal);
            Doors.Add(door);
            if (terminal) Airlock = door;
            else Entrance = door;
        }
    }
}
