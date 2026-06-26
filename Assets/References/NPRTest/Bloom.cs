using UnityEngine;

[ExecuteInEditMode, ImageEffectAllowedInSceneView]
public class Bloom : MonoBehaviour
{
    [SerializeField] Shader bloomShader;

    [Range(0, 4)]
    public int iterations = 3;

    [Range(0.2f, 3.0f)]
    public float blurSpread = 0.6f;

    [Range(1, 8)]
    public int downSample = 2;

    [Range(0.0f, 4.0f)]
    public float luminanceThreshold = 0.6f;

    const string m_bloomShaderID = "Custom/Bloom";
    Material material;

    private void Awake()
    {
        if (bloomShader == null)
        {
            bloomShader = Shader.Find(m_bloomShaderID);
        }
        if (bloomShader != null && material == null)
        {
            material = new Material(bloomShader);
        }
    }

    private void OnEnable()
    {
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.depthTextureMode |= DepthTextureMode.Depth;
        }

        if (bloomShader == null)
        {
            bloomShader = Shader.Find(m_bloomShaderID);
        }
        if (bloomShader != null && material == null)
        {
            material = new Material(bloomShader);
        }
    }

    private void OnDisable()
    {
        if (material != null)
        {
            if (Application.isPlaying)
            {
                Destroy(material);
            }
            else
            {
                DestroyImmediate(material);
            }
            material = null;
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (material == null || bloomShader == null || !bloomShader.isSupported)
        {
            Graphics.Blit(source, destination);
            return;
        }

        material.SetFloat("_LuminanceThreshold", luminanceThreshold);

        int rtW = source.width / downSample;
        int rtH = source.height / downSample;

        RenderTexture buffer0 = RenderTexture.GetTemporary(rtW, rtH, 0);
        buffer0.filterMode = FilterMode.Bilinear;

        Graphics.Blit(source, buffer0, material, 0);

        for (int i = 0; i < iterations; i++)
        {
            material.SetFloat("_BlurSize", 1.0f + i * blurSpread);

            RenderTexture buffer1 = RenderTexture.GetTemporary(rtW, rtH, 0);

            Graphics.Blit(buffer0, buffer1, material, 1);
            RenderTexture.ReleaseTemporary(buffer0);
            buffer0 = buffer1;

            buffer1 = RenderTexture.GetTemporary(rtW, rtH, 0);
            Graphics.Blit(buffer0, buffer1, material, 2);
            RenderTexture.ReleaseTemporary(buffer0);
            buffer0 = buffer1;
        }

        material.SetTexture("_Bloom", buffer0);
        Graphics.Blit(source, destination, material, 3);

        RenderTexture.ReleaseTemporary(buffer0);
    }
}
