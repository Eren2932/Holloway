using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public static class Markings
    {
        // Two atlases, generated offline. Front is local +Z, so U runs opposite local X.
        public static void Place(Transform site, SurfaceLibrary m)
        {
            var paint = new Material(m.Wall) { mainTexture = Load("Wayfinding",512) };
            var extra = new Material(m.Wall) { mainTexture = Load("Stations",512) };
            paint.SetColor("_Glow",new Color(.048f,.046f,.034f));
            extra.SetColor("_Glow",new Color(.048f,.046f,.034f));
            Plate(site,extra,2,new Vector3(11.879f,2.728f,10),-90);
            Plate(site,extra,3,new Vector3(2.76f,1.48f,-6.875f),0);
            Plate(site,extra,0,new Vector3(1.234f,1.65f,5.37f),-90);
            Plate(site,extra,0,new Vector3(5.85f,1.65f,8.77f),0);
            Plate(site,extra,1,new Vector3(8.885f,1.68f,5.27f),-90);
            Plate(site,paint,0,new Vector3(0,2.56f,-.107f),180);
            Plate(site,paint,1,new Vector3(-1.235f,1.64f,3.62f),90);
            Plate(site,paint,2,new Vector3(0,1.61f,11.235f),180);
            Plate(site,paint,3,new Vector3(16.215f,2.69f,10),-90);
            // Narrow, interrupted painted guide, never a physics step.
            Box(site,"Route",new Vector3(.934f,.0015f,4.75f),new Vector3(.052f,.003f,7.84f),m.Ochre);
            Box(site,"Turn",new Vector3(1.1f,.0015f,8.931f),new Vector3(.052f,.003f,.63f),m.Ochre).localRotation=Quaternion.Euler(0,38,0);
            Box(site,"Route",new Vector3(6.52f,.0015f,9.18f),new Vector3(10.46f,.003f,.052f),m.Ochre);
            for (int i=0;i<3;i++)
                Box(site,"Threshold stripe",new Vector3(13.02f+i*.155f,.002f,10),new Vector3(.072f,.004f,1.65f),m.Ochre);
        }

        public static Texture2D Load(string key, int width)
        {
            var texture = new Texture2D(width,512,TextureFormat.RGB24,false);
            var bytes = Resources.Load<TextAsset>(key).bytes;
            texture.LoadRawTextureData(bytes);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.Apply(false,true);
            return texture;
        }

        static void Plate(Transform site, Material paint, int row, Vector3 point, float yaw)
        {
            var plaque = Box(site,"Enamel",point,new Vector3(1.14f,.285f,.021f),paint);
            plaque.localRotation = Quaternion.Euler(0,yaw,0);
            var mesh = plaque.GetComponent<MeshFilter>().sharedMesh;
            var vertices = mesh.vertices;
            var uv = new Vector2[vertices.Length];
            for (int i=0;i<uv.Length;i++)
                uv[i] = new Vector2(.5f-vertices[i].x*.858f,(3.5f-row+vertices[i].y*3.36f)*.25f);
            mesh.uv = uv;
        }
    }
}
