using UnityEngine;
using UnityEditor;

public class NPRShaderGUI : ShaderGUI
{
    Material target;
    MaterialEditor materialEditor;
    MaterialProperty[] properties;

    public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
        this.target = materialEditor.target as Material;
        this.materialEditor = materialEditor;
        this.properties = properties;
        DoMain();
    }

    void DoMain()
    {
        GUILayout.Label("Main Maps", EditorStyles.boldLabel);
        MaterialProperty mainTex = FindProperty("_MainTex");
        materialEditor.TexturePropertySingleLine(MakeLabel(mainTex, "Albedo(RGB)"), mainTex, FindProperty("_MainColor"));
        materialEditor.TextureScaleOffsetProperty(mainTex);
        DoRamp();
        DoMetal();
        DoLightMapShadow();
        DoFaceShadow();
        DoSpecular();
        DoShadow();
        DoRimColor();
        DoOutLine();

        GUILayout.Space(10);
        materialEditor.RenderQueueField();
        materialEditor.EnableInstancingField();
        materialEditor.DoubleSidedGIField();
    }

    void DoRamp()
    {
        GUILayout.Space(10);
        GUILayout.Label("Ramp Maps", EditorStyles.boldLabel);
        MaterialProperty RampMap = FindProperty("_RampTex");
        materialEditor.TexturePropertySingleLine(MakeLabel(RampMap, "RampMap"), RampMap);
    }

    void DoMetal()
    {
        GUILayout.Space(10);
        GUILayout.Label("Metal Maps", EditorStyles.boldLabel);
        MaterialProperty MetalMaps = FindProperty("_MetalTex");
        materialEditor.TexturePropertySingleLine(MakeLabel(MetalMaps, "MetalMap(RGB=Color, A=Mask)"), MetalMaps);
    }

    void DoRimColor()
    {
        GUILayout.Space(10);
        GUILayout.Label("Rim Control (Depth-based)", EditorStyles.boldLabel);

        MaterialProperty RimColor = FindProperty("_RimColor");
        materialEditor.ColorProperty(RimColor, "RimColor");

        MaterialProperty OffsetMul = FindProperty("_OffsetMul");
        materialEditor.RangeProperty(OffsetMul, "Rim Width");

        MaterialProperty Threshold = FindProperty("_Threshold");
        materialEditor.RangeProperty(Threshold, "Depth Threshold");

        MaterialProperty RimSmooth = FindProperty("_RimSmooth");
        if (HasProperty("_RimSmooth"))
            materialEditor.RangeProperty(RimSmooth, "Rim Smooth");
    }

    void DoOutLine()
    {
        GUILayout.Space(10);
        GUILayout.Label("OutLine Control", EditorStyles.boldLabel);

        MaterialProperty OutLineWidth = FindProperty("_OutLineWidth");
        materialEditor.RangeProperty(OutLineWidth, "OutLineWidth");

        MaterialProperty OutLineColor = FindProperty("_OutLineColor");
        materialEditor.ColorProperty(OutLineColor, "OutLineColor");

        if (HasProperty("_Factor"))
        {
            MaterialProperty Factor = FindProperty("_Factor");
            materialEditor.RangeProperty(Factor, "Normal/Vertex Factor");
        }
    }

    void DoSpecular()
    {
        GUILayout.Space(10);
        GUILayout.Label("Specular Control", EditorStyles.boldLabel);

        MaterialProperty SpecularColor = FindProperty("_SpecularColor");
        materialEditor.ColorProperty(SpecularColor, "SpecularColor");

        MaterialProperty SpecularGloss = FindProperty("_SpecularGloss");
        materialEditor.RangeProperty(SpecularGloss, "SpecularGloss");
    }

    void DoShadow()
    {
        GUILayout.Space(10);
        GUILayout.Label("Shadow Control", EditorStyles.boldLabel);

        MaterialProperty ShadowColor = FindProperty("_ShadowColor");
        materialEditor.ColorProperty(ShadowColor, "ShadowColor");

        MaterialProperty ShadowRange = FindProperty("_ShadowRange");
        materialEditor.RangeProperty(ShadowRange, "ShadowRange");

        MaterialProperty ShadowSmooth = FindProperty("_ShadowSmooth");
        materialEditor.RangeProperty(ShadowSmooth, "ShadowSmooth");
    }

    void DoFaceShadow()
    {
        GUILayout.Space(10);
        GUILayout.Label("FaceShadowMap", EditorStyles.boldLabel);
        MaterialProperty map = FindProperty("_FaceShadowMap");
        EditorGUI.BeginChangeCheck();
        materialEditor.TexturePropertySingleLine(
            MakeLabel(map, "FaceShadow SDF Map"), map,
            map.textureValue ? FindProperty("_FaceShadowOffset") : null
            );
        if (map.textureValue)
        {
            MaterialProperty FaceShadowMapPow = FindProperty("_FaceShadowMapPow");
            materialEditor.RangeProperty(FaceShadowMapPow, "Shadow Power");

            if (HasProperty("_IgnoreLightY"))
            {
                MaterialProperty WhetherFixLight = FindProperty("_IgnoreLightY");
                materialEditor.FloatProperty(WhetherFixLight, "Fix Light Y");
            }
        }
        if (EditorGUI.EndChangeCheck())
        {
            RecordAction("Face Shadow Map");
            SetKeyword("_FACESHADOW_MAP", map.textureValue);
        }
    }

    void DoLightMapShadow()
    {
        GUILayout.Space(10);
        GUILayout.Label("LightShadow", EditorStyles.boldLabel);
        MaterialProperty map = FindProperty("_LightShadowMap");
        materialEditor.TexturePropertySingleLine(MakeLabel(map, "Shadow Mask (G=threshold, A=mask)"), map);
    }

    MaterialProperty FindProperty(string name)
    {
        return FindProperty(name, properties);
    }

    MaterialProperty FindProperty(string name, bool propertyIsMandatory)
    {
        return FindProperty(name, properties, propertyIsMandatory);
    }

    bool HasProperty(string name)
    {
        for (int i = 0; i < properties.Length; i++)
        {
            if (properties[i].name == name)
                return true;
        }
        return false;
    }

    static GUIContent staticLabel = new GUIContent();
    static GUIContent MakeLabel(string text, string tooltip = null)
    {
        staticLabel.text = text;
        staticLabel.tooltip = tooltip;
        return staticLabel;
    }

    static GUIContent MakeLabel(MaterialProperty property, string tooltip = null)
    {
        staticLabel.text = property.displayName;
        staticLabel.tooltip = tooltip;
        return staticLabel;
    }

    void SetKeyword(string keyword, bool state)
    {
        foreach (Material m in materialEditor.targets)
        {
            if (state)
                m.EnableKeyword(keyword);
            else
                m.DisableKeyword(keyword);
        }
    }

    void RecordAction(string label)
    {
        materialEditor.RegisterPropertyChangeUndo(label);
    }
}
