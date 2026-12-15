Shader "Hidden/Suntukan/BackdropBlur"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} }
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
            float4 _BlurStep;
            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 d=_BlurStep.xy;
                fixed4 c=tex2D(_MainTex,i.uv)*.227027;
                c+=(tex2D(_MainTex,i.uv+d)+tex2D(_MainTex,i.uv-d))*.194595;
                c+=(tex2D(_MainTex,i.uv+d*2)+tex2D(_MainTex,i.uv-d*2))*.121622;
                c+=(tex2D(_MainTex,i.uv+d*3)+tex2D(_MainTex,i.uv-d*3))*.054054;
                c+=(tex2D(_MainTex,i.uv+d*4)+tex2D(_MainTex,i.uv-d*4))*.016216;
                return c;
            }
            ENDCG
        }
    }
}
