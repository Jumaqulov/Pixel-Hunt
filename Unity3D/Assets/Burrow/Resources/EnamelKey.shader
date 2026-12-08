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
            float4 _Clip, _Shape, _Tint;
            struct V { float4 pos:SV_POSITION; float2 p:TEXCOORD0; float height:TEXCOORD1; float cap:TEXCOORD2; };
            V vert(float4 v:POSITION,float2 corner:TEXCOORD0,float2 surface:TEXCOORD1)
            {
                V o;
                o.p=corner*(_Shape.xy-_Shape.z)+v.xy*_Shape.z;
                float2 projected=o.p+float2(0,(1-v.z)*_Shape.w);
                o.pos=float4(_Clip.xy+projected*_Clip.zw,.5,1);
                o.height=v.z;
                o.cap=surface.x;
                return o;
            }
            float spot(float2 p,float2 center,float2 size)
            {
                float2 d=(p-center)/size;
                return 1-smoothstep(.48,1.0,dot(d,d));
            }
            float4 frag(V i):SV_Target
            {
                float2 h=_Shape.xy;
                float radius=_Shape.z;
                float2 uv=i.p/(2*h)+.5;
                float2 q=abs(i.p)-h+radius;
                float edge=radius-length(max(q,0))-min(max(q.x,q.y),0);
                float aa=max(.48,fwidth(edge)*.65);
                float2 normal=sign(i.p)*max(q,0)/max(.01,length(max(q,0)));
                float3 base=saturate(_Tint.rgb-_Tint.a);
                float3 ink=float3(.22,.10,.16)+base*.10;
                float3 color;
                if(i.cap<.5)
                {
                    // A darker, warm return under the lip and a narrow reflected
                    // strip on the cylindrical corners make the travel visible.
                    float shine=abs(normal.x)-.56;
                    float side=.47+.21*i.height-.09*normal.x+.14*exp(-55*shine*shine);
                    color=base*float3(1.05,.84,.81)*side+float3(.09,.022,.04);
                    color=lerp(ink,color,smoothstep(.6,1.9,i.height*_Shape.w));
                    color=lerp(color,ink,smoothstep(.95,1.,abs(normal.x)));
                }
                else
                {
                    float bevel=clamp(h.y*.32,3,8);
                    float facing=dot(normal,float2(-.43,-.90));
                    float rim=1-smoothstep(1,bevel+1,edge);
                    float3 low=base*float3(.98,.78,.83);
                    float3 high=lerp(base,1,.22);
                    color=lerp(high,low,smoothstep(.03,1,uv.y+.12*uv.x));
                    color=lerp(color,base,.34);
                    float window=1-smoothstep(.34,.39,uv.y+.12*uv.x-.12*uv.x*uv.x);
                    color=lerp(color,1,window*.14*(1-rim));
                    color*=1-.21*rim*saturate(-facing);
                    color=lerp(color,1,rim*saturate(.29+.54*facing));
                    float stripe=(edge-2.7)/1.1;
                    float band=exp(-stripe*stripe);
                    color=lerp(color,1,band*(.19+.51*saturate(facing)));
                    float2 glint=i.p+h;
                    glint.y+=.14*(glint.x-radius);
                    float spark=spot(glint,float2(radius*.97,bevel*.92),float2(radius*.42,1.65))
                               +spot(glint,float2(radius*1.56,bevel*.95),float2(1.6,1.45));
                    color=lerp(color,1,saturate(spark)*.94);
                    color=lerp(ink,color,smoothstep(1.4-aa,1.4+aa,edge));
                }
                #ifndef UNITY_COLORSPACE_GAMMA
                color=GammaToLinearSpace(saturate(color));
                #endif
                return float4(color,1);
            }
            ENDCG
        }
    }
}
