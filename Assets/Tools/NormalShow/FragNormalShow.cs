using UnityEngine;

[ExecuteInEditMode]
public class FragNormalShow : MonoBehaviour
{
    Material material;
    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        Shader shader = Shader.Find("Hidden/FragNormalShow");
        if (shader != null && shader.isSupported)
        {
            material = new Material(shader);
        }
        else
        {
            Debug.LogError("FragNormalShow: Shader 'Hidden/FragNormalShow' not found or not supported!");
            enabled = false;
        }
    }

    void OnEnable()
    {
        if (cam == null)
        {
            cam = GetComponent<Camera>();
        }
    }

    void OnDisable()
    {
        if (material != null)
        {
            if (Application.isPlaying)
                Destroy(material);
            else
                DestroyImmediate(material);
            material = null;
        }
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            var spos = Vector2.Scale(Input.mousePosition, new Vector2(1.0f / Screen.width, 1.0f / Screen.height));
            Shader.SetGlobalVector("FragNormalMousePos", spos);
        }
    }

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (material != null && cam != null)
        {
            Shader.SetGlobalMatrix("MainVP", GL.GetGPUProjectionMatrix(cam.projectionMatrix, false) * cam.worldToCameraMatrix);
            Graphics.Blit(src, dest, material);
        }
        else
        {
            Graphics.Blit(src, dest);
        }
    }
}
