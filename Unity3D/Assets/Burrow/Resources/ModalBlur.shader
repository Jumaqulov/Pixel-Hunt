Shader "PixelHunt/ModalBlur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Fog { Mode Off }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _BlurDir;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 d1 = _BlurDir.xy * 1.38461538;
                float2 d2 = _BlurDir.xy * 3.23076923;
                float3 sum = tex2D(_MainTex, i.uv).rgb * 0.22702703;
                sum += tex2D(_MainTex, i.uv + d1).rgb * 0.31621622;
                sum += tex2D(_MainTex, i.uv - d1).rgb * 0.31621622;
                sum += tex2D(_MainTex, i.uv + d2).rgb * 0.07027027;
                sum += tex2D(_MainTex, i.uv - d2).rgb * 0.07027027;
                return fixed4(sum, 1.0);
            }
            ENDCG
        }
    }
}
