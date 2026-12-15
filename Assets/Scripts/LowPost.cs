using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        Transform rollingGrip,postLever,brakeGrip;
        readonly Transform[] inspectionCovers=new Transform[3],relayLamps=new Transform[3];
        readonly AudioSource[] drives=new AudioSource[3];
        float haulClock,strokeTime;
        int lifted;
        bool postStarted;
        const float AtLever=7.22f, Stroke=1.38f;
        void BuildPost(Transform run)
        {
            PoolLight(run,5.28f,2.55f,2.35f);
            Box(run,"Brass quadrant",V(4.355f,1.28f,2.12f),V(.041f,.62f,.175f),m.Rust);
            Box(run,"Travel",V(4.379f,1.28f,2.12f),V(.018f,.43f,.035f),m.Rubber);
            postLever=Node(run,"Ratchet",V(4.52f,1.39f,2.12f));
            Tube(postLever,"Stem",V(-.067f,0,0),.027f,.18f,V(0,0,90),m.Trim);
            Tube(postLever,"Grip",Vector3.zero,.029f,.225f,Vector3.zero,m.Ochre);
            for(int i=0;i<3;i++)
            {
                float z=2.39f+.19f*i;
                Tube(run,"Recess",V(4.35f,1.573f,z),.079f,.045f,V(0,0,90),m.Rubber);
                relayLamps[i]=Tube(run,"Contact",V(4.377f,1.573f,z),.054f,.016f,V(0,0,90),m.Bulb);
            }
        }
        void BuildScreens()
        {
            inspectionCovers[0]=wardScreen;
            for(int i=1;i<=2;i++)
            {
                float x=i==1?-4.39f:.77f;
                Box(pit,"Silt",V(x,1.08f,12.385f),V(2.12f,.99f,.053f),m.Rubber);
                for(int j=-1;j<=1;j+=2)
                {
                    Box(pit,"Guide",V(x+j*1.088f,1.51f,12.254f),V(.074f,2.013f,.13f),m.Trim);
                    Box(pit,"Frame",V(x,1.08f+j*.49f,12.28f),V(2.13f,.06f,.111f),m.Trim);
                }
                // Two disconnected glimpses; not yet the stairway revealed on the return.
                Tube(pit,"Cut rail",V(x-.34f,1.05f,12.305f),.052f,1.24f,V(0,0,62),blueTile);
                Tube(pit,"Old cut",V(x+.217f,.756f,12.305f),.054f,.025f,V(0,0,62),m.Rust);
                var panel=inspectionCovers[i]=Node(pit,"Blind",V(x,1.08f,12.16f));
                Box(panel,"Screen",Vector3.zero,V(2.105f,1.04f,.066f),m.Door);
                for(int j=-2;j<=2;j++) Box(panel,"Rib",V(.42f*j,0,-.045f),V(.038f,.987f,.047f),m.Rust);
                Box(panel,"Lip",V(0,-.49f,-.051f),V(2.105f,.052f,.078f),m.Ochre);
            }
            for(int i=0;i<3;i++) drives[i]=foley.Source(inspectionCovers[i],true);
        }
        int ScreensDue() => From(Beat.Flex)?3:From(Beat.Sounding)?2:From(Beat.WardBack)?1:0;
        void TickPost(float dt)
        {
            if (dt<=0) return;
            if (p.Step==Beat.Grating) haulClock=p.Age;
            else haulClock=Mathf.Min(AtLever,Mathf.Max(1.65f,haulClock+dt));
            if (haulClock<AtLever || lifted>=ScreensDue()) return;
            float old=strokeTime;strokeTime+=dt;
            if (old<.26f && strokeTime>=.26f) drives[lifted].PlayOneShot(foley.Hinge,.52f);
            if (strokeTime>=Stroke)
            {
                drives[lifted].PlayOneShot(foley.Lock,.64f);
                lifted++;strokeTime=0;
            }
        }
        void PosePost()
        {
            // On a cold load Apply precedes the first world tick. Restore the result, not the noises.
            if (!postStarted)
            {
                postStarted=true;
                if (From(Beat.BackRun)) { haulClock=AtLever;lifted=ScreensDue(); }
            }
            float pull=Ease(0,.39f,strokeTime)*(1-Ease(.77f,1.2f,strokeTime));
            postLever.localPosition=V(4.52f,1.39f-.226f*pull,2.12f);
            for(int i=0;i<3;i++)
            {
                float open=lifted>i?1:lifted==i?Ease(.26f,Stroke,strokeTime):0;
                Show(relayLamps[i],lifted>i);
                var panel=inspectionCovers[i];var at=panel.localPosition;
                at.y=i==0?-4.06f+1.19f*open:1.08f+1.03f*open;
                panel.localPosition=at;
            }
        }
        static float Pace(float u) => 4*u*(1-u);
        void StaffRoute(float t,float travel)
        {
            float first=Ease(0,2.12f,t),across=Ease(2.12f,4.59f,t),approach=Ease(4.59f,6,t);
            float lead=haulClock;
            float back=Ease(2.04f,3.52f,lead),into=Ease(3.52f,5.1f,lead),post=Ease(5.1f,7.03f,lead);
            float yaw=Mathf.Lerp(260,180,Ease(0,.44f,t))+90*(Ease(1.77f,2.36f,t)-Ease(4.34f,4.84f,t))
                -90*(Ease(1.74f,2.23f,lead)-Ease(3.18f,3.83f,lead))+90*Ease(4.78f,5.45f,lead);
            keeper.transform.localPosition=V(11.57f-3.625f*across-2.15f*travel+1.76f*back-2.702f*post,0,
                9.6f-3.35f*first-1.76f*approach-2.015f*into);
            keeper.transform.localRotation=Quaternion.Euler(0,yaw,0);
            float distance=3.35f*first+3.625f*across+1.76f*approach+2.15f*travel+1.76f*back+2.015f*into+2.702f*post;
            float stride=Pace(first)+Pace(across)+Pace(approach)+Pace(travel)+Pace(back)+Pace(into)+Pace(post);
            float grip=Ease(5.61f,6,t)*(1-Ease(1.65f,1.99f,lead))+Ease(6.77f,AtLever,lead);
            keeper.Service(lead<4?rollingGrip.position:postLever.position,grip,distance,Mathf.Clamp01(1.6f*stride),lead<=1.65f && travel>0?1:0);
        }
    }
}
