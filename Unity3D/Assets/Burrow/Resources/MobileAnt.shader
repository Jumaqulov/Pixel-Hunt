Shader "PixelHunt/MobileAnt"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "DisableBatching"="True" }
        CGINCLUDE
        #include "UnityCG.cginc"
        float4 _PixelHuntMarch;
        struct inputData { float4 vertex : POSITION; float3 normal : NORMAL; float3 weights : TEXCOORD0; };

        // Keep each shadow in step with its tripod and the paused clock.
        float4 stridePosition(inputData v)
        {
            v.vertex.z += v.weights.y * _PixelHuntMarch.x;
            v.vertex.y += max(0, v.weights.y * _PixelHuntMarch.y) + v.weights.z * _PixelHuntMarch.z;
            return v.vertex;
        }
        ENDCG

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            half4 _Paint[8];
            struct outputData { float4 pos : SV_POSITION; half3 rgb : COLOR0; };

            outputData vert(inputData v)
            {
                outputData o;
                o.pos = UnityObjectToClipPos(stridePosition(v));
                half3 normal = UnityObjectToWorldNormal(v.normal);
                half diffuse = saturate(dot(normal,half3(.45,.74,-.5)));
                half shine = pow(saturate(dot(normal,half3(.26,.965,-.03))),24);
                o.rgb = _Paint[(int)v.weights.x].rgb * (.36 + .80*diffuse) + .13*shine;
                return o;
            }

            half4 frag(outputData i) : SV_Target { return half4(i.rgb,1); }
            ENDCG
        }

        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            CGPROGRAM
            #pragma vertex shadowVert
            #pragma fragment shadowFrag
            #pragma multi_compile_shadowcaster

            struct shadowData { V2F_SHADOW_CASTER; };
            shadowData shadowVert(inputData v)
            {
                shadowData o;
                v.vertex = stridePosition(v);
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }
            float4 shadowFrag(shadowData i) : SV_Target { SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
}
