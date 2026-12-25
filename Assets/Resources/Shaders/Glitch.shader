// Глітч-ефект екрана: горизонтальні зсуви смуг і розшарування каналів RGB.
Shader "CorruptedRun/Glitch"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Amount ("Amount", Range(0, 1)) = 0
        _Seed ("Seed", Float) = 0
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Amount;
            float _Seed;

            float hash(float n) { return frac(sin(n * 12.9898 + _Seed * 78.233) * 43758.5453); }

            fixed4 frag (v2f_img i) : SV_Target
            {
                float band = floor(i.uv.y * 24.0);
                float shift = (hash(band) - 0.5) * step(0.72, hash(band + 31.0)) * 0.12 * _Amount;
                float split = 0.012 * _Amount;
                float2 uv = float2(i.uv.x + shift, i.uv.y);
                fixed4 col = tex2D(_MainTex, uv);
                col.r = tex2D(_MainTex, uv + float2(split, 0)).r;
                col.b = tex2D(_MainTex, uv - float2(split, 0)).b;
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
