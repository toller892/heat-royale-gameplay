using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        MeshRenderer arrivalRenderer;
        Mesh arrivalMesh;
        Material arrivalPaint;

        void BeginArrival()
        {
            if(!arrivalRenderer)
            {
                var obj=Art.Group(transform,"Market lights / starting marks").gameObject;
                obj.layer=10;
                arrivalMesh=new Mesh {name="Arrival ribbons"};
                arrivalPaint=new Material(Resources.Load<Shader>("Arrival"));
                obj.AddComponent<MeshFilter>().sharedMesh=arrivalMesh;
                arrivalRenderer=obj.AddComponent<MeshRenderer>();
                arrivalRenderer.shadowCastingMode=ShadowCastingMode.Off;
                arrivalRenderer.receiveShadows=false;
                arrivalRenderer.sharedMaterial=arrivalPaint;
            }
            BuildArrivalMarks();
            arrivalRenderer.enabled=true;
            StepArrival(0);
        }

        // Spawn anchors change with the district. Bake them at each landing
        // once, independently of the actors, so a moving runner leaves the light
        // behind. Each mark is a disc, two tapered spirals and a spray of glints.
        void BuildArrivalMarks()
        {
            var anchors=new List<Vector3>(3640);
            var attributes=new List<Vector4>(3640);
            var indices=new List<int>(8448);
            foreach(var runner in team)
            {
                Vector3 p=transform.InverseTransformPoint(runner.Pos)+Vector3.up*.014f;
                bool local=runner==hero;
                void Strip(int kind,float seed,int edges)
                {
                    int first=anchors.Count;
                    for(int n=0;n<=edges;n++)
                    {
                        for(int side=0;side<2;side++)
                        {
                            anchors.Add(p);
                            attributes.Add(new Vector4(n/(float)edges,side,kind+(local?4:0),seed));
                        }
                        if(n==edges)break;
                        int j=first+n*2;
                        indices.Add(j);indices.Add(j+1);indices.Add(j+2);
                        indices.Add(j+2);indices.Add(j+1);indices.Add(j+3);
                    }
                }
                Strip(0,0,1);
                Strip(1,0,32);Strip(1,1,32);
                for(int i=0;i<(local?18:9);i++)Strip(2,i,1);
                for(int i=0;i<(local?32:12);i++)Strip(3,i,1);
            }
            arrivalMesh.SetVertices(anchors);
            arrivalMesh.SetUVs(0,attributes);
            arrivalMesh.SetTriangles(indices,0);
            // The vertex shader moves each corner away from its anchor.
            var bounds=arrivalMesh.bounds;
            bounds.Expand(8f);arrivalMesh.bounds=bounds;
            arrivalMesh.UploadMeshData(false);
        }

        void StepArrival(float age)
        {
            if(!arrivalRenderer || !arrivalRenderer.enabled)return;
            if(age>=1.50f){StopArrival();return;}
            arrivalPaint.SetFloat("_Age",age);
        }
        void StopArrival()
        {
            if(arrivalRenderer)arrivalRenderer.enabled=false;
        }
        void DisposeArrival()
        {
            if(arrivalRenderer)Destroy(arrivalRenderer.gameObject);
            if(arrivalMesh)Destroy(arrivalMesh);
            if(arrivalPaint)Destroy(arrivalPaint);
        }
    }
}
