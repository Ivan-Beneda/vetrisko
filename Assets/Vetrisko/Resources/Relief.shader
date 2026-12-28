Shader "Vetrisko/Relief"
{
    Properties
    {
        _Paper ("Weather plate", 2D) = "gray" {}
        _Water ("Tide", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Water;
        CBUFFER_END
        ENDHLSL
        Pass
        {
            Name "Scree"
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
            TEXTURE2D(_Paper); SAMPLER(sampler_Paper);
            struct Plate
            {
                float4 clip : SV_POSITION;
                float3 pos : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half4 color : TEXCOORD2;
                half4 lane : TEXCOORD3;
            };
            Plate Vert(float4 vertex:POSITION, float3 normal:NORMAL, half4 color:COLOR, float4 lane:TEXCOORD0)
            {
                Plate o;
                o.pos=TransformObjectToWorld(vertex.xyz);
                o.clip=TransformWorldToHClip(o.pos);
                o.normal=TransformObjectToWorldNormal(normal);
                o.color=color;
                o.lane=lane;
                return o;
            }

            half3 Print(float2 p) { return SAMPLE_TEXTURE2D(_Paper,sampler_Paper,p).rgb; }
            half3 Soil(Plate i,Light sun)
            {
                // Three readings of one linear plate. Larger forms still read from the sail.
                float2 p=i.pos.xz;
                half3 wide=Print(p*.052);
                half3 mid=Print(float2(p.x*.101+p.y*.071,p.y*.101-p.x*.071));
                half3 small=Print(p*float2(.26,.39)+float2(.13,.74));
                half grain=(mid.r-.5h)*.59h+(small.r-.5h)*.29h+(wide.r-.5h)*.69h;
                half brush=(mid.g-.529h)*.29h+(small.g-.529h)*.145h;
                half crack=small.b-.544h;
                half scree=i.lane.z;
                half paving=i.lane.w;
                half turf=1-max(scree,paving);
                half3 soil=i.color.rgb+grain*lerp(half3(.42,.29,.12),half3(.21,.23,.27),scree);
                soil+=brush*turf;
                half split=smoothstep(.19h,.69h,wide.r*.63h+mid.r*.37h);
                soil+=lerp((mid.b-.55h)*(.083h+.21h*split)+crack*(.265h-.219h*split),crack*.044h,turf);
                // The path coordinate follows the same centre lines as the planting.
                half rough=grain*.72h+(small.g-.52h)*.35h;
                half d=i.lane.x+rough;
                half trail=1-smoothstep(1.09h,1.93h,d);
                half yard=i.lane.y;
                half track=i.lane.x+.18h*rough;
                half worn=1-smoothstep(.04h,.39h,abs(track-.846h));
                half groove=1-smoothstep(.035h,.159h,abs(track-.827h));
                half lip=1-smoothstep(.01h,.071h,abs(track-.995h));
                half twin=(1-yard)*(1-paving)*trail;
                half3 dust=lerp(half3(.736,.53,.321),half3(.758,.612,.462),scree);
                dust+=grain*.261h+crack*.127h+brush*.42h;
                dust+=twin*(worn*.047h-groove*.111h+lip*.058h)*(.56h+.69h*wide.r);
                half grass=(1-smoothstep(.025h,.437h,d))*twin*smoothstep(.33h,.83h,mid.r);
                dust=lerp(dust,soil,grass*.56h);
                soil=lerp(soil,dust,max(yard,trail));
                half3 stone=lerp(half3(.551,.448,.346),half3(.522,.542,.585),scree);
                stone+=grain*.19h+crack*.38h+(wide.b-.54h)*.091h;
                soil=lerp(soil,stone,paving);
                soil=saturate(soil*i.color.a);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    soil=SRGBToLinear(soil);
                #endif
                half3 n=normalize(i.normal);
                half direct=saturate(dot(n,sun.direction)*.896h+.158h+grain*.092h+crack*.08h)*sun.shadowAttenuation;
                half3 ambient=lerp(half3(.219,.238,.344),half3(.344,.413,.563),n.y*n.y);
                return soil*(ambient+min(sun.color,half3(2.6,2.1,1.7))*.84h*direct);
            }

            half3 Water(Plate i,Light sun,float3 ray)
            {
                float2 p=i.pos.xz;
                float t=_Time.y;
                float current=i.pos.y< -2.37?1.38:.284;
                float2 drift=float2(-current*t,.24*sin(t*.71+p.x*.72));
                half3 a=Print((p+drift)*float2(.042,.185));
                half3 b=Print((p+drift*.51)*float2(.09,.83)+float2(.01,t*.035));
                half3 c=Print((p.yx-drift.yx*.37)*float2(.37,.042));
                half glint=smoothstep(.49h,.66h,b.r*.57h+a.r*.28h+c.r*.23h);
                half3 surf=lerp(half3(.017,.119,.162),half3(.078,.39,.363),saturate(a.r*.91h+glint*.37h));
                half3 face=normalize(half3((a.r-.5)*.199,1,(b.r+c.r-1)*.43));
                half3 mirror=reflect(ray,face);
                half east=saturate(dot(mirror,sun.direction));
                half fresnel=pow(saturate(1+dot(ray,face)),3);
                half3 sky=lerp(half3(.333,.463,.558),half3(.901,.353,.176),east*east);
                surf=lerp(surf,sky,fresnel*.87h);
                surf+=half3(.21,.38,.35)*smoothstep(.644h,.83h,b.r)*glint;
                surf+=half3(1,.667,.278)*pow(east,143)*2.67h;
                return surf*(.517h+.483h*sun.shadowAttenuation);
            }

            half4 Frag(Plate i) : SV_Target
            {
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.pos,false),true,false);
                float3 viewing=i.pos-_WorldSpaceCameraPos;
                float meters=length(viewing);
                float3 ray=viewing/max(.001,meters);
                half3 rgb;
                UNITY_BRANCH if(_Water>.5)rgb=Water(i,sun,ray);
                else rgb=Soil(i,sun);
                float east=saturate(dot(ray,sun.direction));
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
            Name "ScreeDepth"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Depth
            #pragma fragment DepthColor
            float4 Depth(float4 vertex:POSITION) : SV_POSITION { return TransformObjectToHClip(vertex.xyz); }
            half DepthColor(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
    }
}
