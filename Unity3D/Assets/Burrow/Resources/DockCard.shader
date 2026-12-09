Shader "PixelHunt/DockCard"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Radius ("Corner Radius", Float) = 0
        _Size ("Logical Size", Vector) = (1,1,0,0)
        _PunchHole ("Punch Hole", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Geometry+10" "RenderType"="TransparentCutout" }
        Pass
        {
            Cull Off
            ZWrite On
            ZTest LEqual
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Color;
            float _Radius;
            float4 _Size;
            float _PunchHole;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                if (_PunchHole > 0.5 && i.uv.x > 0.338 && i.uv.x < 0.662 && i.uv.y > 0.770 && i.uv.y < 0.956)
                    discard;
                if (_Radius > 0.001)
                {
                    float2 halfSz = _Size.xy * 0.5;
                    float2 p = (i.uv - 0.5) * _Size.xy;
                    float2 q = abs(p) - halfSz + _Radius;
                    float dist = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - _Radius;
                    if (dist > 0.25) discard;
                }
                float4 col = tex2D(_MainTex, i.uv) * _Color;
                if (col.a < 0.35) discard;
                return float4(col.rgb, 1.0);
            }
            ENDCG
        }
    }
}
