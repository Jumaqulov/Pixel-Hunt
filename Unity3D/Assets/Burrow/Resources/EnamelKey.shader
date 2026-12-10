Shader "PixelHunt/EnamelKey"
{
    SubShader
    {
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _Clip, _Shape, _Pad, _Tint;

            struct V
            {
                float4 pos : SV_POSITION;
                float2 p : TEXCOORD0;
            };

            V vert(float4 v : POSITION)
            {
                V o;
                o.p = v.xy * _Pad.xy;
                o.pos = float4(_Clip.xy + o.p * _Clip.zw, 0.5, 1.0);
                return o;
            }

            float sdPill(float2 p, float2 h, float r)
            {
                float2 d = abs(p) - h + r;
                return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0) - r;
            }

            float4 frag(V i) : SV_Target
            {
                float2 h = _Shape.xy;
                float r = _Shape.z;
                float H = max(2.0, 2.0 * h.y);
                float bevelLift = _Pad.z;

                // 1. Soft dark-navy drop shadow beneath the capsule.
                float dShadow = sdPill(i.p - float2(0.0, _Shape.w), h, r);
                float blur = clamp(H * 0.09, 3.0, 5.5);
                float shadowA = 0.42 * (1.0 - smoothstep(-1.0, blur, dShadow));
                float3 shadowCol = float3(0.012, 0.047, 0.165);

                // 2. Outer dark-navy contour (#041E58).
                float dOut = sdPill(i.p, h, r);
                float aa = max(0.45, fwidth(dOut) * 0.75);
                float outMask = 1.0 - smoothstep(-aa, aa, dOut);
                float3 navy = float3(0.016, 0.118, 0.345);

                // 3. Outer gold capsule (whisper-thin top navy line, ~1.5px bottom navy base).
                float tOut = clamp(H * 0.024, 1.1, 1.55);
                float2 hGold = max(float2(1.0, 1.0), h - float2(tOut, tOut * 0.72));
                float rGold = min(hGold.x, hGold.y);
                float dGoldOut = sdPill(i.p + float2(0.0, 0.55), hGold, rGold);
                float goldOutMask = outMask * (1.0 - smoothstep(-aa, aa, dGoldOut));
                float3 bronze = float3(0.616, 0.353, 0.016);

                // 4. Gleaming metallic gold top face leaving a 3D bronze crescent lip along bottom.
                float dGoldTop = sdPill(i.p + float2(0.0, 0.55 + bevelLift), hGold, rGold);
                float goldTopMask = goldOutMask * (1.0 - smoothstep(-aa, aa, dGoldTop));

                float cyFace = -(0.55 + bevelLift * 0.5);
                float2 hFace = max(float2(1.0, 1.0), h - float2(tOut, tOut * 0.72 + bevelLift * 0.5));
                float rFace = min(hFace.x, hFace.y);
                float2 pFace = i.p - float2(0.0, cyFace);
                float uvY = saturate(pFace.y / (2.0 * hFace.y) + 0.5);

                float3 goldHighlight = float3(1.00, 0.957, 0.659);
                float3 goldMid = float3(0.969, 0.729, 0.169);
                float3 goldLow = float3(0.996, 0.761, 0.180);
                float3 goldBody = lerp(goldMid, goldLow, saturate((uvY - 0.28) / 0.72));
                float3 goldFace = lerp(goldHighlight, goldBody, smoothstep(0.27, 0.30, uvY));

                // 5. Inner dark groove (#0A1F59 tinted) + two-tone glossy jewel capsule.
                float tGold = clamp(H * 0.082, 3.0, 4.7);
                float tGroove = clamp(H * 0.022, 1.0, 1.35);
                float inFace = -sdPill(pFace, hFace, rFace);

                float3 base = saturate(_Tint.rgb - _Tint.a);
                float grooveMask = goldTopMask * smoothstep(tGold - aa, tGold + aa, inFace);
                float3 grooveCol = lerp(float3(0.035, 0.115, 0.350), base * 0.22, 0.35);

                float jewelMask = grooveMask * smoothstep(tGold + tGroove - aa, tGold + tGroove + aa, inFace);
                float2 hJewel = max(float2(1.0, 1.0), hFace - (tGold + tGroove));
                float innerY = saturate(pFace.y / (2.0 * hJewel.y) + 0.5);

                float3 upper = saturate(lerp(saturate(base * 1.22), float3(1.0, 1.0, 1.0), 0.19));
                float glassBand = 1.0 - smoothstep(0.395, 0.435, innerY);
                float3 jewel = lerp(base, upper, glassBand);
                float rim = 1.0 - smoothstep(0.0, 1.2, inFace - tGold - tGroove);
                jewel = lerp(jewel, base * 0.78, rim * 0.5);
                float botLip = smoothstep(0.92, 0.99, innerY);
                jewel = lerp(jewel, base * 0.48, botLip * 0.72);

                float3 pillRgb = navy;
                pillRgb = lerp(pillRgb, bronze, goldOutMask);
                pillRgb = lerp(pillRgb, goldFace, goldTopMask);
                pillRgb = lerp(pillRgb, grooveCol, grooveMask);
                pillRgb = lerp(pillRgb, jewel, jewelMask);

                float alpha = saturate(outMask + shadowA * (1.0 - outMask));
                float3 finalRgb = (pillRgb * outMask + shadowCol * shadowA * (1.0 - outMask)) / max(0.0001, alpha);
                #ifndef UNITY_COLORSPACE_GAMMA
                finalRgb = GammaToLinearSpace(saturate(finalRgb));
                #endif
                return float4(finalRgb, alpha);
            }
            ENDCG
        }
    }
}
