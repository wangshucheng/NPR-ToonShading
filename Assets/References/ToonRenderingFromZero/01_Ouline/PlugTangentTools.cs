using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlugTangentTools
{
    [MenuItem("Tools/模型平均法线写入切线数据")]
    public static void WriteAverageNormalToTangentTools()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("请先选择一个模型物体！");
            return;
        }

        MeshFilter[] meshFilters = Selection.activeGameObject.GetComponentsInChildren<MeshFilter>();
        foreach (var meshFilter in meshFilters)
        {
            if (meshFilter.sharedMesh != null)
            {
                Mesh mesh = meshFilter.sharedMesh;
                WriteAverageNormalToTangent(mesh);
                EditorUtility.SetDirty(mesh);
            }
        }

        SkinnedMeshRenderer[] skinMeshRenders = Selection.activeGameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (var skinMeshRender in skinMeshRenders)
        {
            if (skinMeshRender.sharedMesh != null)
            {
                Mesh mesh = skinMeshRender.sharedMesh;
                WriteAverageNormalToTangent(mesh);
                EditorUtility.SetDirty(mesh);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("平均法线写入切线数据完成！");
    }

    private static void WriteAverageNormalToTangent(Mesh mesh)
    {
        var averageNormalHash = new Dictionary<Vector3, Vector3>();

        for (var j = 0; j < mesh.vertexCount; j++)
        {
            Vector3 vertex = mesh.vertices[j];
            if (!averageNormalHash.ContainsKey(vertex))
            {
                averageNormalHash.Add(vertex, mesh.normals[j]);
            }
            else
            {
                averageNormalHash[vertex] =
                    (averageNormalHash[vertex] + mesh.normals[j]).normalized;
            }
        }

        var averageNormals = new Vector3[mesh.vertexCount];
        for (var j = 0; j < mesh.vertexCount; j++)
        {
            averageNormals[j] = averageNormalHash[mesh.vertices[j]];
        }

        var tangents = new Vector4[mesh.vertexCount];
        for (var j = 0; j < mesh.vertexCount; j++)
        {
            tangents[j] = new Vector4(averageNormals[j].x, averageNormals[j].y, averageNormals[j].z, 0);
        }
        mesh.tangents = tangents;
    }
}
