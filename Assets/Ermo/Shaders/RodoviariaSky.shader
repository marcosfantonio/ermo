Shader "Ermo/Rodoviaria Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.012, 0.018, 0.038, 1)
        _Horizon ("Horizon", Color) = (0.085, 0.105, 0.135, 1)
        _Glow ("Horizon glow", Color) = (0.19, 0.14, 0.10, 1)
        _Cloud ("Cloud", Color) = (0.10, 0.11, 0.12, 1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            #include "Atmosphere.hlsl"
            float4 _Zenith;
            float4 _Horizon;
            float4 _Glow;
            float4 _Cloud;
            struct Varyings { float4 position : SV_POSITION; float3 direction : TEXCOORD0; };
            Varyings Vert(float4 vertex : POSITION)
            {
                Varyings output; output.position = UnityObjectToClipPos(vertex); output.direction = vertex.xyz; return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float3 ray = normalize(input.direction);
                float height = max(ray.y, 0);
                float3 color = lerp(_Horizon.rgb, _Zenith.rgb, smoothstep(0, .68, height));
                // A dull sunset band sitting on the horizon, mostly swallowed
                // by the terminal haze.
                color = lerp(color, _Glow.rgb, exp(-height * 11) * .55);
                float2 plane = ray.xz / max(ray.y, .06);
                float clouds = ErmoNoise(plane * float2(1.2, 4.2)) * .74 + ErmoNoise(plane * 9) * .26;
                float mask = smoothstep(.78, .90, clouds) * smoothstep(.22, .5, height);
                color = lerp(color, _Cloud.rgb, mask * .55);
                color = lerp(color, _ErmoHazeColor.rgb, _ErmoGodotFog.w);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
