
Shader "Hidden/OutlastTest/NightVision"
{
    Properties
    {
        _MainTex("Main Texture", 2DArray) = "grey" {}
    }

    HLSLINCLUDE

    #pragma target 4.5

    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

    struct Attributes
    {
        uint vertexID : SV_VertexID;
        UNITY_VERTEX_INPUT_INSTANCE_ID
    };

    struct Varyings
    {
        float4 positionCS : SV_POSITION;
        float2 texcoord : TEXCOORD0;
        UNITY_VERTEX_OUTPUT_STEREO
    };

    Varyings Vert(Attributes input)
    {
        Varyings output;

        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

        output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
        output.texcoord = GetFullScreenTriangleTexCoord(input.vertexID);

        return output;
    }

    TEXTURE2D_X(_MainTex);

    float _Intensity;
    float4 _Tint;
    float _Brightness;

    float _Vignette;
    float _VignetteSize;

    float _LightLift;
    float _LightThreshold;
    float _LightSoftness;

    float4 CustomPostProcess(Varyings input) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

        float2 uv = input.texcoord;

        float3 source = SAMPLE_TEXTURE2D_X(
            _MainTex,
            s_linear_clamp_sampler,
            uv
        ).rgb;

        float gray = Luminance(source);

        float3 tint = _Tint.rgb / max(max(_Tint.r, _Tint.g), max(_Tint.b, 0.001));

        float3 nightVision = gray * tint * _Brightness;

        float aspect = _ScreenParams.x / _ScreenParams.y;

        float2 centeredUV = uv - 0.5;
        centeredUV.x *= aspect;

        float distanceFromCenter = length(centeredUV);

        float edge = smoothstep(
            _VignetteSize,
            _VignetteSize + 0.45,
            distanceFromCenter
        );

        float lightMask = smoothstep(
            _LightThreshold,
            _LightThreshold + _LightSoftness,
            gray
        );

        float vignetteAmount =
            _Vignette * edge * (1.0 - lightMask * _LightLift);

        nightVision *= (1.0 - vignetteAmount);

        float3 result = lerp(source, nightVision, _Intensity);

        return float4(result, 1.0);
    }

    ENDHLSL

    SubShader
    {
        Pass
        {
            Name "Night Vision"

            ZWrite Off
            ZTest Always
            Blend Off
            Cull Off

            HLSLPROGRAM
                #pragma vertex Vert
                #pragma fragment CustomPostProcess
            ENDHLSL
        }
    }

    Fallback Off
}
