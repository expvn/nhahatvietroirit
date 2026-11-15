Shader "RoiRit/PuppetChromaCrop"
{
    Properties
    {
        _MainTex ("Render Texture Video", 2D) = "white" {}
        _KeyColor ("Key Color (Mau can tach)", Color) = (1, 1, 1, 1) // Mau trang
        _Threshold ("Nguong loc (Threshold)", Range(0.0, 0.5)) = 0.15
        _Smoothing ("Do min vien (Smoothing)", Range(0.0, 0.3)) = 0.05
        
        // Tiling (Scale X, Y) và Offset (Vi tri X, Y)
        _Tiling ("Kich thuoc vung cat (Scale X, Y)", Vector) = (0.25, 0.33, 0, 0)
        _Offset ("Toa do goc (Offset X, Y)", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _KeyColor;
            float _Threshold;
            float _Smoothing;
            float2 _Tiling;
            float2 _Offset;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                // Anh xa UV ve dung vi tri con roi tren video
                o.texcoord = v.texcoord * _Tiling + _Offset;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.texcoord);

                // Tinh khoang cach mau voi mau trang de xoa nen
                float diff = distance(col.rgb, _KeyColor.rgb);
                float alpha = smoothstep(_Threshold, _Threshold + _Smoothing, diff);

                col.a *= alpha;
                return col;
            }
            ENDCG
        }
    }
}