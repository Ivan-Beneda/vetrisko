Shader "Vetrisko/KilnLight"
{
    Properties
    {
        _Ink ("Light", Color) = (1,.52,.1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Name "Twilight bloom"
            Tags { "LightMode"="UniversalForwardOnly" }
            ZWrite Off
            Cull Off
            Blend One One
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Ink;
            CBUFFER_END
            struct VertexData { float4 position : POSITION; };
            struct Data { float4 clip : SV_POSITION; half2 uv : TEXCOORD0; };
            Data Vertex(VertexData v)
            {
                Data o;
                o.clip=TransformObjectToHClip(v.position.xyz);
                o.uv=v.position.xy;
                return o;
            }
            half4 Fragment(Data i) : SV_Target
            {
                half r=saturate(1-dot(i.uv,i.uv));
                half k=r*r;
                half radial=k*k;
                half streak=pow(saturate(1-abs(i.uv.y)),39.0h)*k;
                return half4(_Ink.rgb*_Ink.a*(.46h*radial+.67h*radial*radial+.47h*streak),1);
            }
            ENDHLSL
        }
    }
}
