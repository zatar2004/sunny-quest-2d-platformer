// Full-screen black with a round hole, used for the iris transition. The hole edge is
// stepped in screen pixels (_Pixel) so it matches the pixel-art look.
Shader "Sunny/UI/Iris"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0, 0, 0, 1)
        _Center ("Center (0..1 screen)", Vector) = (0.5, 0.5, 0, 0)
        _Radius ("Radius (screen pixels)", Float) = 4000
        _Pixel ("Step size (screen pixels)", Float) = 5
    }
    SubShader
    {
        Tags { "Queue" = "Overlay" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float4 screen : TEXCOORD0; float4 color : COLOR; };

            fixed4 _Color;
            float4 _Center;
            float _Radius;
            float _Pixel;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screen = ComputeScreenPos(o.pos);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 p = i.screen.xy / i.screen.w * _ScreenParams.xy;
                p = (floor(p / _Pixel) + 0.5) * _Pixel;
                float2 c = _Center.xy * _ScreenParams.xy;
                if (distance(p, c) < _Radius) discard;
                return _Color * i.color;
            }
            ENDCG
        }
    }
}
