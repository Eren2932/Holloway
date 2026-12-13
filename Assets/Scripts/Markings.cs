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
            Plate(site,extra,0,new Vector3(1.234f,1.65f,5.37f),-90);
            Plate(site,extra,0,new Vector3(5.85f,1.65f,8.77f),0);
            Plate(site,extra,1,new Vector3(8.885f,1.68f,5.27f),-90);
            Plate(site,paint,0,new Vector3(0,2.56f,-.107f),180);
            Plate(site,paint,1,new Vector3(-1.235f,1.64f,3.62f),90);
            Plate(site,paint,2,new Vector3(0,1.61f,11.235f),180);
            Plate(site,paint,3,new Vector3(16.215f,2.69f,10),-90);
            for (int i=0;i<3;i++)
                Box(site,"Threshold stripe",new Vector3(13.02f+i*.155f,.002f,10),new Vector3(.072f,.004f,1.65f),m.Ochre);
        }

        public static Texture2D Load(string key, int width)
        {
            var texture = new Texture2D(width,512,TextureFormat.RGBA32,true);
            var bytes = Resources.Load<TextAsset>(key).bytes;
            var pixels = new Color32[width*512];
            for (int i=0,j=0;i<pixels.Length;i++,j+=3)
                pixels[i] = new Color32(bytes[j],bytes[j+1],bytes[j+2],255);
            texture.SetPixels32(pixels);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.Apply(true,true);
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
