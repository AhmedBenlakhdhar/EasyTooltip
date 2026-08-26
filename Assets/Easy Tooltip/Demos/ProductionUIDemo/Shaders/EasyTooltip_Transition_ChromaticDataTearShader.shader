Shader "UI/EasyTooltip/Transitions/ChromaticDataTear"
{
    Properties
    {
        [HideInInspector] _MainTex ("Current Theme", 2D) = "white" {}
        [HideInInspector] _NextTex ("Next Theme", 2D) = "black" {}
        [HideInInspector] _Progress ("Progress", Range(0, 1)) = 0.0
        [HideInInspector] _FlipNext ("Flip Next", Float) = 0.0

        [Header(Glitch Structure)]
        _BandCount ("Glitch Band Count", Range(5, 100)) = 30.0
        _MinBlockWidth ("Min Block Width", Range(1, 20)) = 2.0
        _MaxBlockWidth ("Max Block Width", Range(10, 100)) = 45.0
        
        [Header(Glitch Animation)]
        _JitterSpeed ("Jitter Speed", Range(1, 100)) = 35.0
        _SlideSpeed ("Slide Speed", Range(1, 100)) = 12.0
        _JitterChance ("Jitter Frequency", Range(0, 2)) = 1.0
        _SlideChance ("Slide Frequency", Range(0, 2)) = 0.8

        [Header(Glitch Intensity)]
        _GlitchIntensity ("Jitter Distance", Range(0, 1)) = 0.15
        _SlideDistance ("Slide Distance", Range(0, 2)) = 0.8

        [Header(Chromatic Aberration)]
        _ChromaticIntensity ("Chromatic Intensity", Range(0, 0.2)) = 0.03
        
        [Header(Scanlines)]
        _ScanlineFrequency ("Scanline Frequency", Range(100, 2000)) = 800.0
        _ScanlineIntensity ("Scanline Intensity", Range(0, 0.5)) = 0.08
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

            float _BandCount;
            float _MinBlockWidth;
            float _MaxBlockWidth;
            float _JitterSpeed;
            float _SlideSpeed;
            float _JitterChance;
            float _SlideChance;
            float _GlitchIntensity;
            float _SlideDistance;
            float _ChromaticIntensity;
            float _ScanlineFrequency;
            float _ScanlineIntensity;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                o.color = v.color;
                return o;
            }

            float hash(float n)
            {
                return frac(sin(n) * 43758.5453123);
            }

            float hash21(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453123);
            }

            half4 frag (v2f i) : SV_Target
            {
                float2 uv = i.texcoord;
                float2 nextUV = uv;
                if (_FlipNext > 0.5) 
                    nextUV.y = 1.0 - nextUV.y;

                float timeFast = floor(_Time.y * _JitterSpeed);
                float timeSlow = floor(_Time.y * _SlideSpeed);

                float yVar = hash(floor(uv.y * 6.0));
                float bandID = floor(uv.y * _BandCount * lerp(0.3, 1.8, yVar));
                float bandNoise = hash(bandID);

                float colCount = lerp(_MinBlockWidth, _MaxBlockWidth, hash(bandID + 50.0));
                float colID = floor(uv.x * colCount + bandNoise * 20.0);
                float blockNoise = hash21(float2(colID, bandID));

                float glitchDensity = sin(_Progress * 3.14159265);

                float jitter = (hash21(float2(bandID, timeFast)) - 0.5) * 2.0 * _GlitchIntensity;
                float jitterActive = step(hash(bandID + 77.0 + timeFast), glitchDensity * _JitterChance);
                jitter *= jitterActive;

                float slide = (hash21(float2(bandID + 100.0, timeSlow)) - 0.5) * 2.0 * _SlideDistance;
                float slideActive = step(hash(bandID + timeSlow * 0.1), glitchDensity * _SlideChance);
                slide *= slideActive;

                float offsetX = jitter + slide;
                float isGlitching = step(0.001, abs(offsetX));

                float ca = _ChromaticIntensity * glitchDensity * (0.2 + abs(offsetX) * 2.0);

                float oldOffsetMult = lerp(0.3, 1.0, saturate(_Progress * 2.0));

                float2 uvR_old = uv + float2(offsetX * oldOffsetMult + ca, 0.0);
                float2 uvG_old = uv + float2(offsetX * oldOffsetMult, 0.0);
                float2 uvB_old = uv + float2(offsetX * oldOffsetMult - ca, 0.0);

                half3 oldColor = half3(
                    tex2D(_MainTex, uvR_old).r,
                    tex2D(_MainTex, uvG_old).g,
                    tex2D(_MainTex, uvB_old).b
                );

                float revealProg = _Progress * 1.2 - 0.1;
                float reveal = step(blockNoise, revealProg);

                float2 uvR_new = nextUV + float2(offsetX * 0.3 + ca, 0.0);
                float2 uvG_new = nextUV + float2(offsetX * 0.3, 0.0);
                float2 uvB_new = nextUV + float2(offsetX * 0.3 - ca, 0.0);

                half3 newColor = half3(
                    tex2D(_NextTex, uvR_new).r,
                    tex2D(_NextTex, uvG_new).g,
                    tex2D(_NextTex, uvB_new).b
                );

                half3 finalColor = lerp(oldColor, newColor, reveal);

                float scanline = (sin(uv.y * _ScanlineFrequency) * 0.5 + 0.5) * _ScanlineIntensity * isGlitching * glitchDensity;
                finalColor -= scanline;

                return half4(finalColor, 1.0) * i.color;
            }
            ENDCG
        }
    }
}