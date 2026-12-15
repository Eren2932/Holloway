using UnityEngine;
using static Holloway.Parts;
using static Holloway.WetCoat;

namespace Holloway
{
    // Compact rig for the person who came through the door, not the voice on the lower line.
    sealed class Mori
    {
        readonly Transform body,chest,face,tile,mouth,eyes,legL,legR,sleeveL,sleeveR;
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        public Mori(Transform parent,SurfaceLibrary m,Material skin,Material blue)
        {
            body=Node(parent,"Aoi Mori",Vector3.zero);
            chest=Node(body,"Rescue coat",Vector3.zero);
            face=Node(chest,"Head",V(0,.667f,.041f));
            var coat=new Material(m.Canvas){color=new Color(.78f,.32f,.078f)};
            var hair=new Material(m.Rubber){color=new Color(.14f,.089f,.066f)};
            var lip=new Material(m.Canvas){color=new Color(.49f,.17f,.128f)};
            var cloth=new Material(m.Canvas){color=new Color(.17f,.27f,.32f)};
            Shape(chest,"Folds",V(0,.225f,0),V(.225f,.355f,.141f),coat);
            Shape(chest,"Flotation collar",V(0,.474f,-.057f),V(.246f,.131f,.164f),cloth);
            Tube(chest,"Neck",V(0,.53f,.013f),.064f,.16f,Vector3.zero,skin);
            Box(chest,"Binding",V(0,.274f,.133f),V(.027f,.482f,.021f),cloth);
            Shape(face,"Cheeks",Vector3.zero,V(.116f,.158f,.128f),skin);
            Shape(face,"Chin",V(0,-.073f,.011f),V(.088f,.087f,.102f),skin);
            Shape(face,"Bridge",V(0,-.015f,.126f),V(.017f,.038f,.022f),skin);
            Shape(face,"Hair",V(0,.048f,-.049f),V(.144f,.161f,.143f),hair);
            Shape(face,"Knot",V(.012f,.078f,-.181f),V(.074f,.071f,.071f),hair);
            Shape(face,"Tail",V(.054f,-.025f,-.167f),V(.046f,.123f,.048f),hair).localRotation=Quaternion.Euler(17,0,16);
            Tube(face,"Band",V(.029f,.035f,-.175f),.041f,.017f,Vector3.zero,m.Ochre);
            mouth=Shape(face,"Breath",V(0,-.071f,.117f),V(.03f,.006f,.006f),lip);
            eyes=Node(face,"Lids",Vector3.zero);
            for(int j=-1;j<=1;j+=2)
            {
                Shape(face,"Loose hair",V(.113f*j,.015f,.016f),V(.023f,.126f,.071f),hair);
                Shape(face,"Fringe",V(.066f*j,.112f,.076f),V(.082f,.065f,.054f),hair).localRotation=Quaternion.Euler(5,0,-26*j);
                Shape(face,"Brow",V(.044f*j,.032f,.116f),V(.035f,.005f,.005f),hair).localRotation=Quaternion.Euler(0,21*j,-11*j);
                Shape(eyes,"Eye",V(.045f*j,.001f,.118f),V(.023f,.009f,.006f),m.Paper).localRotation=Quaternion.Euler(0,22*j,0);
                Shape(eyes,"Iris",V(.042f*j,.001f,.125f),V(.009f,.009f,.004f),hair);
                var arm=Node(chest,"Sleeve",V(.215f*j,.446f,0));
                if (j<0) sleeveL=arm;else sleeveR=arm;
                Shape(arm,"Vinyl",V(0,-.225f,0),V(.087f,.293f,.097f),coat);
                Tube(arm,"Reflector",V(0,-.313f,0),.084f,.055f,Vector3.zero,m.Paper);
                Shape(arm,"Hand",V(0,-.552f,.033f),V(.05f,.092f,.037f),skin);
                Shape(arm,"Thumb",V(-.04f*j,-.53f,.054f),V(.02f,.038f,.024f),skin);
                Box(chest,"Reflector",V(.112f*j,.357f,.11f),V(.138f,.051f,.025f),m.Paper).localRotation=Quaternion.Euler(0,24*j,0);
                var leg=Node(body,"Knee",V(.103f*j,0,0));
                if (j<0) legL=leg;else legR=leg;
                Shape(leg,"Trouser",V(0,-.278f,0),V(.098f,.378f,.111f),cloth);
                if (j<0)
                {
                    Shape(leg,"Boot",V(0,-.639f,.005f),V(.093f,.188f,.098f),m.Rubber);
                    Shape(leg,"Heel",V(0,-.763f,.049f),V(.093f,.073f,.159f),m.Rubber);
                }
                else
                {
                    Shape(leg,"Scuffed knee",V(0,-.406f,.096f),V(.044f,.052f,.015f),lip);
                    Shape(leg,"Ankle",V(0,-.681f,0),V(.058f,.118f,.059f),skin);
                    Shape(leg,"Bare foot",V(0,-.789f,.06f),V(.057f,.046f,.109f),skin);
                    for(int k=0;k<5;k++) Shape(leg,"Toe",V(.021f*k-.04f,-.806f,.164f-k*.007f),V(.012f,.018f,.029f),skin);
                }
            }
            tile=Box(chest,"Ceramic",V(0,.579f,.502f),V(.294f,.147f,.022f),blue);
            tile.localRotation=Quaternion.Euler(14,0,-11);
            LightBake.NoCast(body);LightBake.Finish(body,true,tile,eyes,mouth,face,sleeveL,sleeveR,legL,legR,chest);
        }
        public void Brake(Vector3 grip,float weight)
        {
            Vector3 hand=new Vector3(0,-.552f,.033f);
            var local=sleeveL.parent.InverseTransformPoint(grip)-sleeveL.localPosition;
            var pose=sleeveL.localRotation;
            sleeveL.localRotation=Quaternion.Slerp(pose,Quaternion.FromToRotation(pose*hand,local)*pose,weight);
        }
        public void Pose(Vector3 pos,float yaw,float sit,float reach,float stride,bool shield,bool speak,float t)
        {
            body.localPosition=pos;
            body.localRotation=Quaternion.Euler(0,yaw,0);
            legL.localRotation=Quaternion.Euler(-58*sit+17*stride,0,0);
            legR.localRotation=Quaternion.Euler(-58*sit-17*stride-9*reach,0,0);
            chest.localRotation=Quaternion.Euler(7*sit+3+1.5f*Mathf.Sin(2.78f*t),0,2.8f*sit);
            face.localRotation=Quaternion.Euler(3+5*reach+1.7f*Mathf.Sin(t*2),7*Mathf.Sin(t*1.1f),-5);
            if (tile.gameObject.activeSelf!=shield) tile.gameObject.SetActive(shield);
            sleeveL.localRotation=Quaternion.Euler(shield?-102:-19*sit-72*reach-13*stride,0,shield?14:-7);
            sleeveR.localRotation=Quaternion.Euler(shield?-102:-32*sit+13*stride,0,shield?-14:7);
            eyes.localScale=V(1,Mathf.Repeat(t,3.82f)<.13f?.09f:1,1);
            mouth.localScale=V(1,speak?1.3f+.78f*Mathf.Sin(t*21):.62f,1);
        }
    }
}
