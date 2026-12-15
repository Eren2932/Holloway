using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.AssetImporters;
using UnityEditor.Build;
using UnityEngine;

namespace Holloway.Editor
{
    // Native sub-assets, not generated files in Library or a post-build copy. Reimportable
    // in Cloud with only Assets/Packages/ProjectSettings and no external DCC or Python.
    [ScriptedImporter(2,"sato")]
    public sealed class SatoImporter : ScriptedImporter
    {
        const string Finish="Assets/Resources/Finishes/Sato.mat";
        static Vector3 Read3(BinaryReader r) => new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        static SkeletonBone Rest(Transform t) => new SkeletonBone { name=t.name,position=t.localPosition,
            rotation=t.localRotation,scale=Vector3.one };
        public override void OnImportAsset(AssetImportContext ctx)
        {
            ctx.DependsOnArtifact(Finish);
            using var stream=File.OpenRead(ctx.assetPath);
            using var r=new BinaryReader(stream);
            if (new string(r.ReadChars(4))!="SAT1") throw new InvalidDataException("Sato: source revision");
            var root=new GameObject("Sato");
            int count=r.ReadInt32();
            if (count!=21) throw new InvalidDataException("Sato: skeleton");
            var bones=new Transform[count];var bind=new Matrix4x4[count];
            var skeleton=new SkeletonBone[count+1];skeleton[0]=Rest(root.transform);
            var human=new HumanBone[count];
            for(int i=0;i<count;i++)
            {
                string key=r.ReadString();int parent=r.ReadInt32();var centre=Read3(r);
                var t=new GameObject(key).transform;
                t.SetParent(parent<0 ? root.transform : bones[parent],false);t.position=centre;
                bones[i]=t;bind[i]=t.worldToLocalMatrix;skeleton[i+1]=Rest(t);
                var role=(HumanBodyBones)Enum.Parse(typeof(HumanBodyBones),key);
                human[i]=new HumanBone { boneName=key,humanName=HumanTrait.BoneName[(int)role],
                    limit=new HumanLimit { useDefaultValues=true } };
            }
            int n=r.ReadInt32(),indices=r.ReadInt32();
            if (n<1 || n>65534 || indices<3 || indices%3!=0 || indices>30000) throw new InvalidDataException("Sato: topology");
            var v=new Vector3[n];var uv=new Vector2[n];var weights=new BoneWeight[n];var triangles=new int[indices];
            var blink=new Vector3[n];var jaw=new Vector3[n];
            for(int i=0;i<n;i++)
            {
                v[i]=Read3(r);uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                int a=r.ReadByte(),b=r.ReadByte();float w=r.ReadSingle();
                if (w>.5f) { int swap=a;a=b;b=swap;w=1-w; }
                weights[i]=new BoneWeight {boneIndex0=a,boneIndex1=b,weight0=1-w,weight1=w};
                blink[i]=Vector3.up*r.ReadSingle();jaw[i]=Vector3.up*r.ReadSingle();
            }
            for(int i=0;i<indices;i++) triangles[i]=r.ReadUInt16();
            if (stream.Position!=stream.Length) throw new InvalidDataException("Sato: trailing data");
            var mesh=new Mesh { name="Sato / shift coat",vertices=v,uv=uv,triangles=triangles,bindposes=bind,boneWeights=weights };
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            mesh.AddBlendShapeFrame("Blink",100,blink,null,null);mesh.AddBlendShapeFrame("Speech",100,jaw,null,null);
            var avatar=AvatarBuilder.BuildHumanAvatar(root,new HumanDescription { human=human,skeleton=skeleton,
                upperArmTwist=.5f,lowerArmTwist=.5f,upperLegTwist=.5f,lowerLegTwist=.5f,armStretch=.05f,legStretch=.05f });
            if (!avatar || !avatar.isHuman || !avatar.isValid) throw new InvalidDataException("Sato: invalid Humanoid T-pose");
            avatar.name="SatoAvatar";
            var skin=root.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=mesh;skin.bones=bones;skin.rootBone=bones[0];skin.quality=SkinQuality.Bone2;
            skin.localBounds=new Bounds(new Vector3(0,0,.12f),new Vector3(1.92f,2.2f,1.25f));
            skin.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Finish);
            if (!skin.sharedMaterial) throw new InvalidDataException("Sato: no coat material");
            var animator=root.AddComponent<Animator>();animator.avatar=avatar;animator.applyRootMotion=false;
            animator.runtimeAnimatorController=Controller(ctx);
            root.AddComponent<SatoPerformance>();
            ctx.AddObjectToAsset("geometry",mesh);ctx.AddObjectToAsset("humanoid",avatar);
            ctx.AddObjectToAsset("keeper",root);ctx.SetMainObject(root);
        }
        static AnimationClip Motion(string name,int mode)
        {
            // Muscle curves share this model's Avatar; hand contacts are constrained after
            // Mecanim. All tracks meet at the same value with zero slope across the seam.
            float duration=new[]{4.8f,2.65f,3.6f,5.4f}[mode];
            var clip=new AnimationClip { name=name,frameRate=30,legacy=false };
            void Track(string property,params float[] values)
            {
                var keys=new Keyframe[values.Length];
                for(int i=0;i<keys.Length;i++) keys[i]=new Keyframe(i*duration/(keys.Length-1),values[i],0,0);
                Type type=property=="gesture" ? typeof(SatoPerformance) : typeof(Animator);
                AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("",type,property),new AnimationCurve(keys));
            }
            float emphasis=mode==1 ? .10f : mode==2 ? -.105f : .018f;
            Track("Spine Front-Back",.03f,.03f+emphasis*.43f,.03f);
            Track("Chest Front-Back",.01f,-.046f,.01f);
            Track("Chest Twist Left-Right",0,emphasis,0);
            Track("Spine Left-Right",-.015f,.02f,-.015f);
            Track("Head Nod Down-Up",0,mode==1?-.14f:-.03f,.037f,mode==2?-.109f:-.028f,0);
            Track("Head Turn Left-Right",0,mode==3?.28f:emphasis,mode==3?-.22f:-emphasis*.42f,0);
            if (mode==1) Track("gesture",.05f,.97f,.68f,.25f,.05f);
            else if (mode==2) Track("gesture",.04f,-.46f,-.14f,-.84f,.04f);
            else Track("gesture",0,.025f,0);
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=true;
            settings.startTime=0;settings.stopTime=duration;
            AnimationUtility.SetAnimationClipSettings(clip,settings);
            return clip;
        }
        static AnimatorController Controller(AssetImportContext ctx)
        {
            var controller=new AnimatorController {name="Sato_Animator"};
            controller.AddParameter("IsTalking",AnimatorControllerParameterType.Bool);
            controller.AddParameter("TalkVariant",AnimatorControllerParameterType.Int);
            controller.AddParameter("LookAround",AnimatorControllerParameterType.Bool);
            var machine=new AnimatorStateMachine { name="Base Layer" };
            controller.AddLayer(new AnimatorControllerLayer {name=machine.name,stateMachine=machine,syncedLayerIndex=-1,defaultWeight=1,iKPass=true});
            var names=new[]{"Idle","Talking_1","Talking_2","LookAround"};var states=new AnimatorState[4];
            for(int i=0;i<4;i++)
            {
                var clip=Motion(names[i],i);var state=machine.AddState(names[i],new Vector3(300+265*(i%2),80+160*(i/2),0));
                state.motion=clip;states[i]=state;ctx.AddObjectToAsset("motion/"+i,clip);
            }
            machine.defaultState=states[0];
            for(int i=0;i<4;i++) for(int j=0;j<4;j++)
            {
                if (i==j || (j==3 && i!=0)) continue;
                var edge=states[i].AddTransition(states[j]);edge.hasExitTime=false;edge.hasFixedDuration=true;edge.duration=.25f;
                bool speech=j==1 || j==2;
                edge.AddCondition(speech?AnimatorConditionMode.If:AnimatorConditionMode.IfNot,0,"IsTalking");
                if (speech) edge.AddCondition(AnimatorConditionMode.Equals,j-1,"TalkVariant");
                else if (i==3 || j==3) edge.AddCondition(j==3?AnimatorConditionMode.If:AnimatorConditionMode.IfNot,0,"LookAround");
                ctx.AddObjectToAsset("transition/"+i+"/"+j,edge);
            }
            for (int i=0;i<4;i++) ctx.AddObjectToAsset("state/"+i,states[i]);
            ctx.AddObjectToAsset("machine",machine);ctx.AddObjectToAsset("controller",controller);
            return controller;
        }
        [MenuItem("Holloway/Validate Sato rig")]
        public static void Validate()
        {
            var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Keeper/Sato.sato");
            if (!model) throw new BuildFailedException("Sato model did not import");
            var a=model.GetComponent<Animator>();var body=model.GetComponent<SkinnedMeshRenderer>();
            if (!a || !a.avatar || !a.avatar.isValid || !a.avatar.isHuman || !model.GetComponent<SatoPerformance>() ||
                !body || !body.rootBone || body.bones.Length!=21 || body.bones.Any(b=>!b) || !body.sharedMaterial ||
                !body.sharedMesh || body.sharedMesh.blendShapeCount!=2 || body.sharedMesh.GetBlendShapeIndex("Blink")!=0 ||
                body.sharedMesh.GetBlendShapeIndex("Speech")!=1 || body.sharedMesh.GetIndexCount(0)>30000)
                throw new BuildFailedException("Sato rig or surface is incomplete");
            var ac=a.runtimeAnimatorController as AnimatorController;
            if (!ac || ac.layers.Length!=1 || !ac.layers[0].iKPass || !ac.layers[0].stateMachine || ac.layers[0].stateMachine.states.Length!=4 ||
                ac.animationClips.Length!=4 || ac.animationClips.Any(c=>!c || !c.humanMotion || !c.isLooping || c.length<2) ||
                ac.layers[0].stateMachine.states.Sum(x=>x.state.transitions.Length)!=10)
                throw new BuildFailedException("Sato_Animator: check transitions or Humanoid clips");
            var machine=ac.layers[0].stateMachine;
            if (!machine.defaultState || machine.defaultState.name!="Idle" ||
                !ac.parameters.Any(p=>p.name=="IsTalking" && p.type==AnimatorControllerParameterType.Bool) ||
                !ac.parameters.Any(p=>p.name=="TalkVariant" && p.type==AnimatorControllerParameterType.Int) ||
                !ac.parameters.Any(p=>p.name=="LookAround" && p.type==AnimatorControllerParameterType.Bool) ||
                machine.states.SelectMany(x=>x.state.transitions).Any(t=>!t || !t.destinationState || t.hasExitTime ||
                    !t.hasFixedDuration || !Mathf.Approximately(t.duration,.25f)))
                throw new BuildFailedException("Sato_Animator: parameters or blend timings");
            Debug.Log("[Holloway] Sato Humanoid, four motions, IK, two facial shapes OK");
        }
    }
}
