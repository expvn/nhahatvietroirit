Shader "Custom/ChromaKeyWhite"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _KeyColor ("Màu cần khử", Color) = (1,1,1,1)
        _Threshold ("Ngưỡng lọc màu", Range(0, 1)) = 0.15
        _Softness ("Độ mềm viền", Range(0, 0.5)) = 0.05
    }
    SubShader
    {
        Tags 
        { 
            "Queue"="Transparent" 
            "RenderType"="Transparent" 
            "IgnoreProjector"="True" 
        }
        LOD 100

        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _KeyColor;
            float _Threshold;
            float _Softness;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // Đo khoảng cách màu thực tế với màu trắng
                float dist = distance(col.rgb, _KeyColor.rgb);
                
                // Khử nền trắng dựa trên ngưỡng và độ mềm viền
                float alpha = smoothstep(_Threshold, _Threshold + _Softness, dist);
                col.a *= alpha;

                return col;
            }
            ENDCG
        }
    }
}