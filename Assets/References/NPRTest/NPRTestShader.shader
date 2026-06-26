Shader "Custom/NPRTest"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _RampTex("Ramp Texture", 2D) = "white"{}
        _MetalTex("Metal Texture", 2D) = "white"{}
        _LightShadowMap("Shadow Texture", 2D) = "white"{}

        _MainColor("Main Color", Color) = (1,1,1,1)
        _ShadowColor("Shadow Color", Color) = (0.7,0.7,0.8,1)
        _ShadowRange("Shadow Range", Range(0,1)) = 0.5
        _ShadowSmooth("Shadow Smooth", Range(0,1)) = 0.2

        [Space(10)]
        _FaceShadowMap("Face ShadowMap", 2D) = "white"{}
        _FaceShadowMapPow("Face ShadowMap pow", Range(0.15,0.3)) = 0.15
        _FaceShadowOffset("Face ShadowOffset", Range(0,1)) = 0
        [Toggle(_IGNORE_LIGHT_Y)]_IgnoreLightY("Ignore Light Y", float) = 0

        [Space(10)]
        _SpecularGloss("Specular Gloss", Range(0,128)) = 32
        _SpecularColor("Specular Color", Color) = (1,1,1,1)

        [Space(10)]
        _RimColor("Rim Color", Color) = (1,1,1,1)
        _OffsetMul("Rim Width", Range(0,0.1)) = 0.012
        _Threshold("Depth Threshold", Range(0,1)) = 0.09

        [Space(10)]
        _OutLineWidth("Outline Width", Range(0,2)) = 0.24
        _OutLineColor("Outline Color", Color) = (0.5,0.5,0.5,1)
        _Factor("Outline Factor", Range(0,1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        LOD 100

        Pass
        {
            Name "FORWARD_BASE"
            Tags { "LightMode" = "ForwardBase" }
            Cull Back

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_fwdbase
            #pragma shader_feature _FACESHADOW_MAP
            #pragma shader_feature _IGNORE_LIGHT_Y

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _RampTex;
            sampler2D _MetalTex;
            sampler2D _FaceShadowMap;
            sampler2D _LightShadowMap;
            sampler2D _CameraDepthTexture;

            half _FaceShadowOffset;
            half _FaceShadowMapPow;

            half3 _MainColor;
            half3 _ShadowColor;
            half4 _RimColor;

            half _OffsetMul;
            half _Threshold;

            half _ShadowRange;
            half _ShadowSmooth;

            half _SpecularGloss;
            half4 _SpecularColor;

            struct a2v
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                float4 vertexColor : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                float3 positionVS : TEXCOORD3;
            };

            float4 TransformClipToViewPortPos(float4 positionCS)
            {
                float4 o = positionCS * 0.5f;
                o.xy = float2(o.x, o.y * _ProjectionParams.x) + o.w;
                o.zw = positionCS.zw;
                return o / o.w;
            }

            v2f vert(a2v v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.positionVS = UnityObjectToViewPos(v.vertex);
                return o;
            }

            half4 frag(v2f i) : SV_TARGET
            {
                half4 col = 1;
                half4 mainTex = tex2D(_MainTex, i.uv);
                half4 metalTex = tex2D(_MetalTex, i.uv);
                half4 LightMapShadow = tex2D(_LightShadowMap, i.uv);

                half3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos.xyz);
                half3 worldNormal = normalize(i.worldNormal);
                half3 worldLightDir = normalize(UnityWorldSpaceLightDir(i.worldPos));
                half halfLambert = dot(worldNormal, worldLightDir) * 0.5 + 0.5;

                float3 ramp = tex2D(_RampTex, float2(saturate(halfLambert - _ShadowRange), 0.5)).rgb;
                float3 rampStart = tex2D(_RampTex, float2(0,0)).rgb;
                half rampNum = smoothstep(0, _ShadowSmooth, halfLambert - _ShadowRange);
                half3 RampColor = lerp(rampStart, ramp, rampNum);

                half rampS = smoothstep(0, _ShadowSmooth, halfLambert - _ShadowRange);
                half3 ShallowShadowColor = lerp(_ShadowColor, _MainColor, rampS);

                half3 diffuse = RampColor;
                diffuse *= LightMapShadow.a == 0 ? 1 : ShallowShadowColor;
                diffuse *= mainTex.a == 0 ? 1 : mainTex.rgb;

                half3 halfDir = normalize(worldLightDir + viewDir);
                fixed3 specularColor = _SpecularColor.rgb * pow(max(0, dot(worldNormal, halfDir)), _SpecularGloss);
                fixed3 specular = metalTex.a == 0 ? 0 : specularColor * metalTex.rgb;

                float3 normalWS = i.worldNormal;
                float3 normalVS = mul((float3x3)UNITY_MATRIX_V, normalWS);
                float3 positionVS = i.positionVS;
                float3 samplePositionVS = float3(positionVS.xy + normalVS.xy * _OffsetMul, positionVS.z);
                float4 samplePositionCS = mul(UNITY_MATRIX_P, float4(samplePositionVS, 1.0));
                float4 samplePositionVP = TransformClipToViewPortPos(samplePositionCS);

                float depth = i.pos.z / i.pos.w;
                float linearEyeDepth = LinearEyeDepth(depth);
                float offsetDepth = UNITY_SAMPLE_DEPTH(tex2D(_CameraDepthTexture, samplePositionVP.xy));
                float linearEyeOffsetDepth = LinearEyeDepth(offsetDepth);
                float depthDiff = linearEyeOffsetDepth - linearEyeDepth;
                float rimIntensity = step(_Threshold, depthDiff);
                half3 rimColor = rimIntensity * _RimColor.rgb * _RimColor.a;

                #if defined (_FACESHADOW_MAP)
                    float lightDataLeft = tex2D(_FaceShadowMap, i.uv).r;
                    float lightDataRight = tex2D(_FaceShadowMap, float2(1 - i.uv.x, i.uv.y)).r;
                    float2 lightData = float2(lightDataRight, lightDataLeft);

                    float3 lightDirXZ = worldLightDir;
                    #if defined(_IGNORE_LIGHT_Y)
                        lightDirXZ.y = 0;
                        lightDirXZ = normalize(lightDirXZ);
                    #endif

                    float sinx = sin(_FaceShadowOffset);
                    float cosx = cos(_FaceShadowOffset);
                    float2x2 rotationOffset = float2x2(cosx, -sinx, sinx, cosx);
                    float2 lightDir2D = mul(rotationOffset, lightDirXZ.xz);
                    lightData = pow(abs(lightData), _FaceShadowMapPow);

                    float FrontL = dot(normalize(float3(0,0,1)), normalize(float3(lightDir2D, 0)));
                    float RightL = dot(normalize(float3(1,0,0)), normalize(float3(lightDir2D, 0)));
                    RightL = -(acos(RightL) / 3.14159265 - 0.5) * 2;
                    float lightAttenuation = (FrontL > 0) * min(
                        (lightData.r > RightL),
                        (lightData.g > -RightL)
                    );

                    half3 shadowedFace = mainTex.rgb * rampStart.rgb * _ShadowColor.rgb;
                    half3 litFace = mainTex.rgb * ramp.rgb * _MainColor.rgb;
                    col.rgb = lerp(shadowedFace, litFace, lightAttenuation);
                    col.rgb *= _LightColor0.rgb;
                #else
                    col.rgb = (diffuse + specular + rimColor) * _LightColor0.rgb;
                    col.a = mainTex.a;
                #endif

                return col;
            }
            ENDCG
        }

        Pass
        {
            Name "OUTLINE"
            Tags { "LightMode" = "ForwardBase" }
            Cull Front

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;

            half _OutLineWidth;
            half4 _OutLineColor;
            float _Factor;

            struct a2v
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                float4 vertColor : COLOR;
                float4 tangent : TANGENT;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 vertColor : TEXCOORD1;
            };

            v2f vert(a2v v)
            {
                v2f o;
                float3 pos = normalize(v.vertex.xyz);
                float3 normal = v.normal;
                float D = dot(pos, normal);
                pos *= sign(D);
                pos = lerp(normal, pos, _Factor);
                v.vertex.xyz += pos * _OutLineWidth * 0.01;

                o.pos = UnityObjectToClipPos(v.vertex);
                o.vertColor = v.vertColor.rgb;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_TARGET
            {
                fixed4 texCol = tex2D(_MainTex, i.uv);
                return fixed4(_OutLineColor.rgb * texCol.rgb * i.vertColor, _OutLineColor.a);
            }
            ENDCG
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Shadowvert
            #pragma fragment ShadowFrag
            #include "UnityCG.cginc"

            struct VertexData {
                float4 position : POSITION;
            };

            float4 Shadowvert(VertexData v) : SV_POSITION{
                return UnityObjectToClipPos(v.position);
            }

            half4 ShadowFrag() : SV_TARGET{
                return 0;
            }
            ENDCG
        }
    }
    Fallback "VertexLit"
    CustomEditor "NPRShaderGUI"
}
