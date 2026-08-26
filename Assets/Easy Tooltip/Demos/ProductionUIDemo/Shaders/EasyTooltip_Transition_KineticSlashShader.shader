Shader "UI/EasyTooltip/Transitions/KineticSlash"
{
    Properties
    {
        [HideInInspector] _MainTex ("Current Theme", 2D) = "white" {}
        [HideInInspector] _NextTex ("Next Theme", 2D) = "black" {}
        [HideInInspector] _Progress ("Progress", Range(0, 1)) = 0.0
        [HideInInspector] _FlipNext ("Flip Next", Float) = 0.0

        _SlashAngle ("Slash Angle", Range(-90, 90)) = 35.0
        _SlashSpeed ("Slash Speed", Range(1, 10)) = 3.0
        [HDR] _SlashColor ("Slash Color", Color) = (3.0, 0.4, 0.05, 1.0)
        
        _TrailLength ("Trail Length", Range(0.1, 5.0)) = 2.0
        _TrailWidth ("Trail Base Width", Range(0.001, 0.2)) = 0.02
        
        _TearScale ("Tear Expansion Scale", Range(1, 10)) = 3.0
        _TearStretch ("Tear Rubber Stretch", Range(0, 10)) = 2.0
        _TearDelay ("Tear Delay", Range(0, 5)) = 0.2
        _TearSpeed ("Tear Speed", Range(0.1, 10)) = 1.0
        
        _AberrationStrength ("Edge Aberration", Range(0, 0.1)) = 0.03
        
        _DistortionStrength ("Distortion Strength", Range(0, 0.5)) = 0.05
        _DistortionWidth ("Distortion Width", Range(0.01, 1.0)) = 0.2
        _DistortionSpeed ("Distortion Speed", Range(1, 100)) = 40.0
        _DistortionScale ("Distortion Scale", Range(0.01, 100)) = 50.0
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

            float _SlashAngle;
            float _SlashSpeed;
            half4 _SlashColor;
            float _TrailLength;
            float _TrailWidth;
            float _TearScale;
            float _TearStretch;
            float _TearDelay;
            float _TearSpeed;
            float _AberrationStrength;
            float _DistortionStrength;
            float _DistortionWidth;
            float _DistortionSpeed;
            float _DistortionScale;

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
                if (_FlipNext > 0.5) 
                    nextUV.y = 1.0 - nextUV.y;

                float aspect = _ScreenParams.x / _ScreenParams.y;
                float2 aspectFix = float2(aspect, 1.0);
                float2 p = (uv - 0.5) * aspectFix;

                float rad = _SlashAngle * 3.14159265 / 180.0;
                float2 dir = float2(cos(rad), sin(rad));
                float2 N = float2(-sin(rad), cos(rad));

                float proj = dot(p, dir);
                float perp = dot(p, N);

                float bladeTime = saturate(_Progress * _SlashSpeed);
                float bladeTip = lerp(-1.5, 2.5 + _TrailLength, bladeTime);
                float distBehind = bladeTip - proj;
                float isBehind = step(0.0, distBehind);

                float tearDist = max(0.0, distBehind - _TearDelay);
                float gapSize = pow(tearDist * _TearSpeed, 2.0) * _TearScale;

                float stretch = 1.0 / (1.0 + abs(perp) * _TearStretch);
                float2 slideOffset = N * sign(perp) * gapSize * stretch;
                float2 oldUV = uv - slideOffset / aspectFix;

                float endFade = smoothstep(1.0, 0.8, _Progress);

                float caAmt = exp(-abs(abs(perp) - gapSize) * 30.0) * isBehind * exp(-distBehind) * _AberrationStrength * endFade;
                half r = tex2D(_MainTex, oldUV + N * caAmt / aspectFix).r;
                half g = tex2D(_MainTex, oldUV).g;
                half b = tex2D(_MainTex, oldUV - N * caAmt / aspectFix).b;
                half3 oldColor = half3(r, g, b);

                float phase = (1.0 - pow(1.0 - _Progress, 2.0)) * _DistortionSpeed;
                float distNoise = sin(proj * _DistortionScale - phase) * cos(perp * _DistortionScale * 0.5);
                float distMask = exp(-abs(perp) / (_DistortionWidth + 0.0001)) * isBehind * exp(-distBehind * 0.5);
                float2 nextUV_dist = nextUV + dir * distMask * distNoise * (_DistortionStrength * endFade) / aspectFix;

                half3 newColor = tex2D(_NextTex, nextUV_dist).rgb;
                
                float inGap = step(abs(perp) + 0.0001, gapSize) * isBehind;
                half3 finalColor = lerp(oldColor, newColor, inGap);

                float inTrailRange = step(0.0, distBehind) * step(distBehind, _TrailLength);
                float widthAtPixel = _TrailWidth * saturate(1.0 - (distBehind / max(_TrailLength, 0.001)));

                float trailMask = smoothstep(widthAtPixel + 0.002, widthAtPixel, abs(perp)) * inTrailRange;
                float coreMask = smoothstep(widthAtPixel * 0.4 + 0.001, widthAtPixel * 0.4, abs(perp)) * inTrailRange;

                float edgeGlow = exp(-abs(abs(perp) - gapSize) * 40.0) * isBehind * exp(-distBehind * 1.5);

                finalColor += _SlashColor.rgb * (trailMask + edgeGlow * 0.5);
                finalColor += half3(1.0, 1.0, 1.0) * coreMask;

                return half4(finalColor, 1.0) * i.color;
            }
            ENDCG
        }
    }
}