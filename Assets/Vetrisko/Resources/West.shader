Shader "Vetrisko/Western sky"
{
    Properties
    {
        _Drift("Cloud drift", Range(0, 1)) = 1
        _Haze("Distance", Color) = (1, .784, .62, 1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Haze;
                float _Drift;
            CBUFFER_END
            struct Sky { float4 clip:SV_POSITION; float3 ray:TEXCOORD0; };
            Sky Vert(float4 p:POSITION)
            {
                Sky o;
                o.clip=TransformObjectToHClip(p.xyz);
                o.ray=p.xyz;
                return o;
            }
            float RandomCell(float2 p)
            {
                float3 q=frac(p.xyx*.1031);
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            float Lace(float2 p)
            {
                float2 i=floor(p);
                float2 f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(RandomCell(i),RandomCell(i+float2(1,0)),f.x),
                            lerp(RandomCell(i+float2(0,1)),RandomCell(i+1),f.x),f.y);
            }
            half4 Frag(Sky o) : SV_Target
            {
                float3 r=normalize(o.ray);
                float3 sun=GetMainLight().direction;
                float d=saturate(dot(r,sun));
                float h=saturate(r.y);
                half3 col=lerp(_Haze.rgb,half3(.94,.348,.236),smoothstep(.015,.25,h));
                col=lerp(col,half3(.173,.193,.419),smoothstep(.164,.525,h));
                col=lerp(col,half3(.034,.125,.253),smoothstep(.395,.97,h));
                col=lerp(col,half3(.237,.312,.493),.31*(1-d));
                // Broad amber light along the horizon, then a clearly edged disc.
                col+=half3(.48,.241,.069)*pow(d,10);
                col+=half3(.63,.441,.112)*pow(d,145);
                float chord=distance(sun,r);
                col=lerp(col,half3(2.07,1.63,.852),1-smoothstep(.048,.051,chord));
                // Stretched layers break up at the edges like a screen print.
                float2 uv=r.xz/(.225+h);
                uv*=float2(1.63,4.23);
                uv.x+=.013*_Time.y*_Drift;
                float height=Lace(uv)*.76+Lace(uv*2.35+4)*.24;
                float layer=smoothstep(.09,.22,h)*(1-smoothstep(.76,.995,h));
                float cloud=smoothstep(.569,.586,height)*layer;
                half3 soft=lerp(half3(.35,.239,.371),half3(.98,.531,.39),d*d);
                half3 stripe=lerp(half3(.834,.467,.366),half3(1,.856,.479),d*d);
                half3 mass=lerp(stripe,soft,smoothstep(.598,.628,height));
                col=lerp(col,mass,cloud*.81);
                col+=half3(.084,.049,.015)*smoothstep(.55,.685,height)*layer;
                #if defined(UNITY_COLORSPACE_GAMMA)
                    col=LinearToSRGB(col);
                #endif
                return half4(col,1);
            }
            ENDHLSL
        }
    }
}
