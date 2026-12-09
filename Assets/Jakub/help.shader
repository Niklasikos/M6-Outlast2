Shader "Custom/help"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _YOffset ("Y Offset", Float) = 0
        _WaveHeight ("Wave Height", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "ForceNoShadowCasting"="True" }
        LOD 200
        Pass
        {
            Cull Off
            CGPROGRAM
            fixed4 _Color;
            sampler2D _MainTex;
            float _YOffset;
            float _WaveHeight;
            #pragma vertex vert
            #pragma fragment frag
            struct AppData
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            v2f vert(AppData v, uint id : SV_InstanceID)
            {
                float gridSize = 100.0;
                float x = (id / gridSize) - (gridSize * 0.5);
                float z = fmod(id, gridSize) - (gridSize * 0.5);
            
                float spacing = 1.0; // Increase (e.g. 1.5) to spread grass farther apart
                float xPos = x * spacing + sin(z);
                float zPos = z * spacing + sin(x);
                float yPos = _YOffset + sin(x + z) * _WaveHeight;
            
                float3 pos = _OriginPos + float3(xPos, yPos, zPos);
                float3 vertPos = v.vertex.xyz + pos;
                float4 clipPos = UnityObjectToClipPos(float4(vertPos, 1.0));
            
                v2f o;
                o.vertex = clipPos;
                o.uv = v.uv;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);aShader "Custom/help"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _YOffset ("Y Offset", Float) = 0
        _WaveHeight ("Wave Height", Float) = 1
        _OriginPos ("Origin Position", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "ForceNoShadowCasting"="True" }
        LOD 200
        Pass
        {
            Cull Off
            CGPROGRAM
            fixed4 _Color;
            sampler2D _MainTex;
            float _YOffset;
            float _WaveHeight;
            float3 _OriginPos;

            #pragma vertex vert
            #pragma fragment frag

            struct AppData
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(AppData v, uint id : SV_InstanceID)
            {
                float x = id / 100.0;
                float z = fmod(id, 100.0);
                float xPos = x + sin(z);
                float zPos = z + sin(x);
                float yPos = _YOffset + sin(x + z) * _WaveHeight;
                float3 pos = _OriginPos + float3(xPos, yPos, zPos);
                float3 vertPos = v.vertex.xyz + pos;
                float4 clipPos = UnityObjectToClipPos(float4(vertPos, 1.0));
                v2f o;
                o.vertex = clipPos;
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                clip(col.a - 0.5);
                return col * _Color;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}

                clip(col.a - 0.5);
                return col * _Color;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
