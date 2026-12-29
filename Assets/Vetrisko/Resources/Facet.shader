Shader "Vetrisko/Facet"
{
    Properties
    {
        _Tint ("Varnish", Color) = (1,1,1,1)
        _Glow ("Unlit mix", Range(0,1)) = 0
        _Wind ("Breeze", Float) = 0
        _Cut ("Camera cutaway", Range(0,1)) = 0
        _Cull ("Face culling", Float) = 2
        _Study ("Reflected light", Float) = 0
        _Paper ("Surface plate", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Cull [_Cull]
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            float _Glow, _Wind, _Cut, _Cull;
            float _Study;
        CBUFFER_END
        float4 _VetriskoFocus;
        TEXTURE2D(_Paper); SAMPLER(sampler_Paper);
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
            float beat=dot(p.xz,float2(.53,.19)) + _Time.y*1.86;
            beat+=.64*sin(.34*p.z-.13*p.x+_Time.y*.76);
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
                half leaf : TEXCOORD4;
            };
            Brush Vert(Shape v)
            {
                Brush o;
                o.pos=Breathe(v);
                o.clip=TransformWorldToHClip(o.pos);
                o.normal=TransformObjectToWorldNormal(v.normal);
                o.fade=_Cut;
                o.leaf=_Cull<1?v.uv.x:0;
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
                // Transmitted light through leaves and a warm edge against the sky.
                if(i.leaf>.5)
                {
                    half light=saturate(dot(normalize(i.pos-_WorldSpaceCameraPos),sun.direction));
                    half hot=light*light*light*light*(.27h+.73h*sun.shadowAttenuation);
                    rgb+=i.color*half3(.24,.21,.17)+half3(.209,.112,.018)*hot;
                }
                if(_Study>1.5h)
                {
                    half3 view=normalize(GetWorldSpaceViewDir(i.pos));
                    half3 reflectSky=reflect(-view,n);
                    half edge=rim*rim*(.25h+.75h*rim);
                    half3 chrome=lerp(half3(.13,.21,.33),half3(.92,.44,.17),
                        smoothstep(-.36h,.47h,reflectSky.y));
                    half3 polish=normalize(view+normalize(half3(.4,.63,-.52)));
                    half light=saturate(dot(polish,n));
                    half gloss=pow(light,34.0h)+.21h*pow(light,7.0h);
                    half hot=saturate(i.color.r*.91h-i.color.b*.77h);
                    half wet=saturate(i.color.b*.93h+i.color.g*.62h-i.color.r);
                    rgb=rgb*.84h+i.color*(.236h+.54h*hot);
                    rgb+=chrome*(.036h+.28h*edge)+half3(1,.795,.546)*gloss*.43h;
                    rgb+=i.color*wet*half3(.27,.56,.71)*(.46h+edge);
                    // Lit panes and exposed inner ribs override the glass tint.
                    if(_Study>2.5h)
                    {
                        half3 lit=_Study<3.5h?half3(1,.196,.034):half3(.068,.695,.826);
                        half value=saturate(dot(i.color,half3(.38,.47,.29)));
                        rgb=lerp(lit*(.48h+.72h*value),half3(1,.95,.62),saturate(gloss+.45h*edge));
                    }
                }
                else if(_Study>.5h)
                {
                    // A soft key from the player's side. It lifts a face in shade
                    // but retains the direction of the evening sun and the brim shadow.
                    half3 view=normalize(GetWorldSpaceViewDir(i.pos));
                    half3 bounce=normalize(view+half3(.321,.524,.071));
                    half plane=saturate(dot(n,bounce));
                    half3 warm=i.color*(half3(.38,.343,.412)+half3(.705,.679,.573)*plane);
                    rgb=lerp(rgb,warm,.59h);
                }
                else if(_Study<-.5h)
                {
                    float horiz=abs(n.x)>abs(n.z)?i.pos.z:i.pos.x;
                    float2 grain=float2(horiz,i.pos.y+.176*i.pos.z);
                    half3 timber=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,grain*float2(.091,.727)).rgb;
                    half3 slates=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,i.pos.xz*.281).rgb;
                    half shingles=smoothstep(.35h,.72h,n.y);
                    half wear=(timber.r-.5h)*.283h+(timber.g-.53h)*.248h;
                    rgb*=1+lerp(wear,wear*.49h+(slates.b-.54h)*.241h,shingles);
                }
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
