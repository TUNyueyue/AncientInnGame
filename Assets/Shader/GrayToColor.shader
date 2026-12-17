Shader "Custom/GrayToColor"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Progress ("Progress", Range(0,0.7)) = 0
        _LineWidth ("Scan Line Width", Range(0.001, 0.1)) = 0.02
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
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
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float _Progress;
            float _LineWidth;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
               float gray = dot(col.rgb, fixed3(0.299, 0.587, 0.114));
                gray *= 0.2;  // 缩小亮度，整体偏暗

                // 分界线位置：_Progress=0 在顶部 (uv.y=1)，_Progress=1 在底部 (uv.y=0)
                float scanLine = 1 - _Progress;

                // 当前像素相对于分界线的距离（正数表示在分界线之上）
                float dist = i.uv.y - scanLine;

                // 使用 smoothstep 产生扫描线效果
                float factor = smoothstep(-_LineWidth, 0, dist);

                fixed3 result = lerp(gray, col.rgb, factor);
                return fixed4(result, col.a);
            }
            ENDCG
        }
    }
}