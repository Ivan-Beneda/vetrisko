Shader "Vetrisko/Facet"
{
    Properties
    {
        _Tint ("Varnish", Color) = (1,1,1,1)
        _Glow ("Unlit mix", Range(0,1)) = 0
        _Wind ("Breeze", Float) = 0
        _Cut ("Camera cutaway", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            float _Glow, _Wind, _Cut;
        CBUFFER_END
        float4 _VetriskoFocus;
        struct Shape
        {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            half4 color : COLOR;
            float2 uv : TEXCOORD0;
            float2 treeBase : TEXCOORD1;
        };
        float3 Breathe(Shape v)
        {
            float3 p=TransformObjectToWorld(v.vertex.xyz);
            float beat=dot(p.xz,float2(.4,.13)) + _Time.y*1.95;
            p.xz+=float2(.85,.21)*_Wind*v.uv.y*(sin(beat)+.34*sin(beat*2.7));
            return p;
        }
        ENDHLSL
        Pass
        {
            Name "Woodcut"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            struct Brush
            {
                float4 clip : SV_POSITION;
                float3 pos : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half3 color : TEXCOORD2;
                half fade : TEXCOORD3;
            };
            Brush Vert(Shape v)
            {
                Brush o;
                o.pos=Breathe(v);
                o.clip=TransformWorldToHClip(o.pos);
                o.normal=TransformObjectToWorldNormal(v.normal);
                o.fade=_Cut;
                if(_Cut<-1.5 && _VetriskoFocus.w>0)
                {
                    float2 rayToHero=_VetriskoFocus.xz-_WorldSpaceCameraPos.xz;
                    float t=dot(v.treeBase-_WorldSpaceCameraPos.xz,rayToHero)/max(dot(rayToHero,rayToHero),.001);
                    float d=distance(v.treeBase,_WorldSpaceCameraPos.xz+saturate(t)*rayToHero);
                    o.fade=(t<1.10 && t>-.4)?saturate((3.15-d)*1.03):0;
                }
                #if defined(UNITY_COLORSPACE_GAMMA)
                    o.color=v.color.rgb*_Tint.rgb;
                #else
                    o.color=SRGBToLinear(v.color.rgb)*_Tint.rgb;
                #endif
                return o;
            }
            half4 Frag(Brush i) : SV_Target
            {
                float cut=i.fade;
                if(cut<-.01 && _VetriskoFocus.w>0)
                {
                    float3 rayToActor=_VetriskoFocus.xyz-_WorldSpaceCameraPos;
                    float t=dot(i.pos-_WorldSpaceCameraPos,rayToActor)/max(dot(rayToActor,rayToActor),.001);
                    float d=distance(i.pos,_WorldSpaceCameraPos+t*rayToActor);
                    // A charging enemy keeps an outer silhouette while the hero remains readable.
                    if(cut>-.75)
                    {
                        if(t<.93 && t>0 && d<1.65)
                            cut=smoothstep(.03,.24,.93-t)*smoothstep(0,.68,1.65-d);
                    }
                    else if(cut<-1.25)
                    {
                        // Let the arch fall away close to the camera during the plate fight.
                        float close=1-smoothstep(2.4,4.7,length(i.pos-_WorldSpaceCameraPos));
                        float lane=saturate((3.42-d)*1.18)*saturate((1.025-t)*12.8);
                        cut=max(close,lane);
                    }
                    else if(t<.985 && t>0 && d<1.6) cut=saturate((1.6-d)*1.76);
                }
                if(cut>0.001)
                {
                    float dither=frac(dot(floor(i.clip.xy),float2(.75487766,.56984029)));
                    clip(dither-cut);
                }
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.pos,false),true,false);
                half3 n=normalize(i.normal);
                half dotSun=dot(n,sun.direction);
                half direct=saturate(dotSun*.88h+.14h)*sun.shadowAttenuation;
                half3 hemi=lerp(half3(.153,.113,.156),half3(.369,.398,.554),n.y*.5h+.5h);
                half3 rgb=i.color*(hemi+min(sun.color,half3(2.6,2.1,1.7))*.827h*direct);
                half rim=1-saturate(dot(n,normalize(GetWorldSpaceViewDir(i.pos))));
                rgb+=.157h*rim*rim*saturate(dotSun+.42h)*half3(1,.69,.32);
                rgb=lerp(rgb,i.color,_Glow);
                // The haze is strongest towards the sun. Near silhouettes stay crisp.
                float3 viewing=i.pos-_WorldSpaceCameraPos;
                float meters=length(viewing);
                float east=saturate(dot(viewing/max(.001,meters),sun.direction));
                float air=saturate((meters-9)*.00525);
                air*=.46+.54*smoothstep(21,106,meters);
                half3 mist=lerp(half3(.342,.317,.495),half3(.972,.461,.241),east*east);
                mist=lerp(mist,half3(.269,.237,.418),smoothstep(80,231,meters)*.55);
                rgb=lerp(rgb,mist,saturate(air*(1.15-.28*air)));
                return half4(BlendDistanceFog(rgb,i.clip),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "WindShadow"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            ZWrite On
            ZTest LEqual
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Cast
            #pragma fragment Silhouette
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 Cast(Shape v) : SV_POSITION
            {
                float3 world=Breathe(v);
                float3 n=TransformObjectToWorldNormal(v.normal);
                float3 offset=ApplyShadowBias(world,n,_LightDirection);
                return ApplyShadowClamping(TransformWorldToHClip(offset));
            }
            half4 Silhouette() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "WindDepth"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Depth
            #pragma fragment DepthColor
            float4 Depth(Shape v) : SV_POSITION { return TransformWorldToHClip(Breathe(v)); }
            half DepthColor(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
    }
}
