using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

// Selected CC0 meshes remain editable under Assets/Quaternius. Export one
// compact, vertex-painted bundle so no embedded FBX materials are needed in play.
public class PantryBaker : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if(!assetPath.StartsWith("Assets/Quaternius/"))return;
        var importer=(ModelImporter)assetImporter;
        importer.isReadable=true;
        importer.importAnimation=false;
        importer.importCameras=false;
        importer.importLights=false;
        importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
    }

    [MenuItem("Heat Royale/Rebuild market models")]
    public static void Bake()
    {
        var files=Directory.GetFiles("Assets/Quaternius","*.fbx",SearchOption.AllDirectories);
        System.Array.Sort(files,System.StringComparer.Ordinal);
        using(var w=new BinaryWriter(File.Create("Assets/Resources/Pantry.bytes")))
        {
            w.Write(files.Length);
            foreach(var file in files)
            {
                string name=Path.GetFileNameWithoutExtension(file);
                var src=AssetDatabase.LoadAssetAtPath<GameObject>(file);
                var pts=new List<Vector3>();var norms=new List<Vector3>();
                var cs=new List<Color32>();var tris=new List<int>();var colors=new HashSet<string>();
                foreach(var mf in src.GetComponentsInChildren<MeshFilter>(true))
                {
                    var mats=mf.GetComponent<MeshRenderer>().sharedMaterials;
                    var m=mf.sharedMesh; var p=m.vertices; var n=m.normals;
                    var tr=mf.transform.localToWorldMatrix;
                    var normal=tr.inverse.transpose;
                    for(int s=0;s<m.subMeshCount;s++)
                    {
                        var mat=mats[Mathf.Min(s,mats.Length-1)];
                        Color32 c=mat&&mat.HasProperty("_Color") ? mat.color : Color.white;
                        colors.Add(ColorUtility.ToHtmlStringRGB(c));
                        var indices=m.GetTriangles(s);var ids=new Dictionary<int,int>();
                        for(int j=0;j<indices.Length;j++)
                        {
                            int ix=indices[tr.determinant<0?(j%3==0?j:(j%3==1?j+1:j-1)):j];
                            if(!ids.TryGetValue(ix,out int id))
                            {
                                id=pts.Count; ids.Add(ix,id);pts.Add(tr.MultiplyPoint3x4(p[ix]));
                                norms.Add(normal.MultiplyVector(n[ix]).normalized);cs.Add(c);
                            }
                            tris.Add(id);
                        }
                    }
                }
                if(pts.Count<3)throw new System.Exception("No geometry in "+file);
                Bounds b=new Bounds(pts[0],Vector3.zero);foreach(var v in pts)b.Encapsulate(v);
                var offset=b.center-Vector3.up*b.extents.y;
                float length=Mathf.Max(b.size.x,b.size.y,b.size.z);
                w.Write(name);w.Write(pts.Count);w.Write(tris.Count);
                for(int j=0;j<pts.Count;j++)
                {
                    var pt=(pts[j]-offset)/length; var norm=norms[j];var c=cs[j];
                    w.Write(pt.x);w.Write(pt.y);w.Write(pt.z);w.Write(norm.x);w.Write(norm.y);w.Write(norm.z);
                    w.Write(c.r);w.Write(c.g);w.Write(c.b);
                }
                foreach(var id in tris)w.Write(id);
                Debug.Log("PANTRY "+name+" size "+(b.size/length)+" verts="+pts.Count+" colors="+string.Join(",",colors));
            }
        }
        AssetDatabase.Refresh();
    }
}
