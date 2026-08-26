Shader "UI/EasyTooltip/Transitions/CinematicShockwave"
{
    Properties
    {
        [HideInInspector] _MainTex ("Current Theme", 2D) = "white" {}
        [HideInInspector] _NextTex ("Next Theme", 2D) = "black" {}
        [HideInInspector] _Progress ("Progress", Range(0, 1)) = 0.0
        [HideInInspector] _FlipNext ("Flip Next", Float) = 0.0
        
        [Header(Shockwave Optics)]
        _RadialCenter ("Wave Center (X,Y)", Vector) = (0.5, 0.5, 0, 0)
        _RefractionStrength ("Glass Refraction", Range(0, 0.2)) = 0.05
        _RingThickness ("Wave Thickness", Range(1, 20)) = 8.0
        _Aberration ("Chromatic Aberration", Range(0, 0.05)) = 0.01
        
        [Header(Edge Glow)]
        [HDR] _GlowColor ("Energy Glow Color", Color) = (0.0, 0.8, 1.0, 1.0)
        _GlowIntensity ("Glow Intensity", Range(0, 5)) = 1.0
    }
    
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" }
        ZTest Always ZWrite Off Cull Off ZClip Off
        Blend SrcAlpha OneMinusSrcAlpha
        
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
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 texcoord : TEXCOORD0;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            sampler2D _NextTex;
            float _Progress;
            float _FlipNext;
            
            float4 _RadialCenter;
            float _RefractionStrength;
            float _RingThickness;
            float _Aberration;
            half4 _GlowColor;
            float _GlowIntensity;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                o.color = v.color;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                float2 uv = i.texcoord;
                float2 nextUV = uv;
                if (_FlipNext > 0.5) nextUV.y = 1.0 - nextUV.y;

                float aspect = _ScreenParams.x / _ScreenParams.y;
                float2 centerDir = (uv - _RadialCenter.xy) * float2(aspect, 1.0);
                float dist = length(centerDir);
                float2 normDir = centerDir / (dist + 0.0001);

                float2 c1 = float2(-_RadialCenter.x * aspect, -_RadialCenter.y);
                float2 c2 = float2((1.0 - _RadialCenter.x) * aspect, -_RadialCenter.y);
                float2 c3 = float2(-_RadialCenter.x * aspect, 1.0 - _RadialCenter.y);
                float2 c4 = float2((1.0 - _RadialCenter.x) * aspect, 1.0 - _RadialCenter.y);
                float maxDist = max(max(length(c1), length(c2)), max(length(c3), length(c4)));

                float padding = 3.0 / _RingThickness;
                float currentRadius = lerp(-padding, maxDist + padding, _Progress);
                float distToWave = dist - currentRadius;
                
                float waveWeight = exp(-pow(distToWave * _RingThickness, 2.0));
                float mask = smoothstep(0.02, -0.02, distToWave);

                float2 uvOffset = normDir * waveWeight * _RefractionStrength;
                float ca = _Aberration * waveWeight;

                float2 oldUV = uv + uvOffset;
                half r1 = tex2D(_MainTex, oldUV - normDir * ca).r;
                half g1 = tex2D(_MainTex, oldUV).g;
                half b1 = tex2D(_MainTex, oldUV + normDir * ca).b;
                half3 oldColor = half3(r1, g1, b1);

                float2 nUV = nextUV + uvOffset;
                half r2 = tex2D(_NextTex, nUV - normDir * ca).r;
                half g2 = tex2D(_NextTex, nUV).g;
                half b2 = tex2D(_NextTex, nUV + normDir * ca).b;
                half3 newColor = half3(r2, g2, b2);

                half3 finalColor = lerp(oldColor, newColor, mask);
                finalColor += _GlowColor.rgb * waveWeight * _GlowIntensity * sin(_Progress * 3.1415);

                return half4(finalColor, 1.0) * i.color;
            }
            ENDCG
        }
    }
}