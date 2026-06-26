using UnityEngine;

public class ModelTBNShow : MonoBehaviour
{
    [Range(0f, 10f)]
    public float tbnLen = 0.1f;
    [Range(0, 1000)]
    public int maxShowNum = 100;
    public bool showNormal = true;
    public bool showTangent = true;
    public bool showBiTangent = true;

    MeshFilter meshFilter;
    Mesh sharedMesh;

    Matrix4x4 localToWorld;
    Matrix4x4 localToWorldInverseTranspose;

    Vector3[] vertices;
    Vector3[] normals;
    Vector4[] tangents;
    Vector3[] biTangents;
    Vector3[] tangentsData;
    bool dataDirty = true;

    private void OnValidate()
    {
        dataDirty = true;
    }

    void CacheMeshData()
    {
        if (meshFilter == null)
        {
            meshFilter = GetComponent<MeshFilter>();
        }
        if (meshFilter == null)
        {
            return;
        }

        Mesh newMesh = meshFilter.sharedMesh;
        if (newMesh != sharedMesh || vertices == null)
        {
            sharedMesh = newMesh;
            dataDirty = true;
        }

        if (sharedMesh == null)
        {
            vertices = null;
            normals = null;
            tangents = null;
            biTangents = null;
            tangentsData = null;
            return;
        }

        if (dataDirty)
        {
            vertices = sharedMesh.vertices;
            normals = sharedMesh.normals;
            tangents = sharedMesh.tangents;

            int tangentsLen = (tangents != null ? tangents.Length : 0);
            biTangents = new Vector3[tangentsLen];
            tangentsData = new Vector3[tangentsLen];

            if (normals != null && tangents != null)
            {
                for (int i = 0; i < tangentsLen && i < normals.Length; i++)
                {
                    tangentsData[i].x = tangents[i].x;
                    tangentsData[i].y = tangents[i].y;
                    tangentsData[i].z = tangents[i].z;
                    biTangents[i] = Vector3.Cross(normals[i], tangentsData[i]) * tangents[i].w;
                }
            }
            dataDirty = false;
        }
    }

    private void OnDrawGizmos()
    {
        CacheMeshData();

        if (vertices == null || normals == null)
        {
            return;
        }

        localToWorld = meshFilter.transform.localToWorldMatrix;
        localToWorldInverseTranspose = localToWorld.inverse.transpose;

        if (showNormal) DrawVectors(vertices, normals, ref localToWorld, ref localToWorldInverseTranspose, Color.red, tbnLen);
        if (showTangent && tangentsData != null) DrawVectors(vertices, tangentsData, ref localToWorld, ref localToWorld, Color.green, tbnLen);
        if (showBiTangent && biTangents != null) DrawVectors(vertices, biTangents, ref localToWorld, ref localToWorld, Color.blue, tbnLen);
    }

    void DrawVectors(Vector3[] vertexs, Vector3[] vectors, ref Matrix4x4 vertexMatrix, ref Matrix4x4 vectorMatrix, Color color, float vectorLen)
    {
        Gizmos.color = color;
        int len = (vertexs == null || vectors == null ? 0 : vertexs.Length);
        len = Mathf.Min(len, maxShowNum, vectors.Length);

        for (int i = 0; i < len; i++)
        {
            Vector3 vertexData = vertexMatrix.MultiplyPoint(vertexs[i]);
            Vector3 vectorData = vectorMatrix.MultiplyVector(vectors[i]);
            if (vectorData.sqrMagnitude > 0.0001f)
            {
                vectorData.Normalize();
                Gizmos.DrawLine(vertexData, vertexData + vectorData * vectorLen);
            }
        }
    }
}
