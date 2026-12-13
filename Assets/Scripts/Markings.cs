using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public static class Markings
    {
        // One atlas, generated offline. Front is local +Z, so U runs opposite local X.
        public static void Place(Transform site, SurfaceLibrary m)
        {
            var raw = Resources.Load<TextAsset>("Wayfinding");
            var atlas = new Texture2D(512,512,TextureFormat.RGBA32,true);
            var bytes = raw.bytes;
            var pixels = new Color32[512*512];
            for (int i=0,j=0;i<pixels.Length;i++,j+=3)
                pixels[i] = new Color32(bytes[j],bytes[j+1],bytes[j+2],255);
            atlas.SetPixels32(pixels);
            atlas.wrapMode = TextureWrapMode.Clamp;
            atlas.Apply(true,true);
            var paint = new Material(m.Wall) { mainTexture = atlas };
            Plate(site,paint,0,new Vector3(0,2.56f,-.107f),180);
            Plate(site,paint,1,new Vector3(-1.235f,1.64f,3.62f),90);
            Plate(site,paint,2,new Vector3(0,1.61f,11.235f),180);
            Plate(site,paint,3,new Vector3(16.215f,2.69f,10),-90);
            for (int i=0;i<3;i++)
                Box(site,"Threshold stripe",new Vector3(13.02f+i*.155f,.002f,10),new Vector3(.072f,.004f,1.65f),m.Ochre);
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
