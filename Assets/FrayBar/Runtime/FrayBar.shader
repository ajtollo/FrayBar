Shader "FrayBar/FrayBar"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Fx.cginc"
            // a: value, style (9 = spark at the tip), width/height, seed.  b: second colour.
            half4 frag(V i) : SV_Target
            {
                float v = i.a.x, style = round(i.a.y), wide = i.a.z, seed = i.a.w, t = _FxTime; float x = i.uv.x * wide, y = i.uv.y, m = y - 0.5, end = v * wide, left = end - x; half3 ink = half3(0.03, 0.02, 0.06), col = i.color.rgb; float d;
                if (style > 8)
                {
                    float2 p = i.uv.xy * 2 - 1; float len = length(p), ang = atan2(p.y, p.x), f = floor(t * 18), ray = pow(Noise(float2(ang * 3.2 + f * 5.1, f)), 2) * 1.5, core = smoothstep(0.24, 0.05, len), glow = pow(saturate(1 - len), 3) * 0.55;
                    float rays = smoothstep(0.95, 0.6, len) * smoothstep(0.02, 0.10, ray * 0.85 - len) * step(0.45, frac(ang * 5 + f * 0.37)); half3 c = lerp(i.b.rgb, 1, saturate(core * 1.4 + rays * 0.4)); return Finish(c, max(max(core, rays), glow), i);
                }
                if (style < 0.5)                                              // ribbon: strands let go one by one
                {
                    float strand = Hash(float2(floor(y * 11), 3 + seed)), fray = lerp(1.9, 0.25, v); d = left - strand * fray - 0.10 + abs(m) * 0.9 * v; float gap = smoothstep(1.1, 0.2, d) * (1 - v * 0.8);
                    col *= 0.74 + 0.26 * step(0.3, frac(y * 11)); col = lerp(col, i.b.rgb, step(abs(abs(m) - 0.33), 0.035)); float a = Edge(d) * (1 - gap * step(frac(y * 11), 0.18)); col = lerp(col, ink, max(step(0.44, abs(m)), 1 - smoothstep(0.0, 0.05, d))); return Finish(col, a * Edge(0.49 - abs(m)), i);
                }
                if (style < 2.5)                                              // rope and fuse: twisted strands
                {
                    bool fuse = style > 1.5; float loose = fuse ? 0 : smoothstep(1.6, 0, left) * (1 - 0.7 * v); float n = floor(y * 9), spread = fuse ? 0 : loose * 0.10;
                    float tw = frac(x * (fuse ? 1.5 : 0.95) - m * 1.05), bulge = 0.40 + 0.035 * sin(tw * 3.14159) + spread; d = min(bulge - abs(m), left - (fuse ? 0.02 * Noise(float2(y * 9, floor(t * 12))) : Hash(float2(n, seed)) * 0.9 * (1 - 0.6 * v)));
                    float lit = 0.62 + 0.45 * sin(tw * 3.14159) - 0.35 * smoothstep(0.1, 0.45, -m); col *= lit; col = lerp(col, i.b.rgb * lit, fuse ? 0 : step(0.5, frac((x * 0.95 - m * 1.05) / 3))* 0.7); col *= 0.9 + 0.2 * Noise(float2(x * 9 + y * 6, y * 9 - x * 9));
                    float gap = step(0.35, loose) * step(frac(y * 9), 0.28); col = lerp(col, ink, max(1 - smoothstep(0.03, 0.055, min(tw, 1 - tw) + loose), 1 - smoothstep(0.035, 0.06, bulge - abs(m))));
                    if (fuse) { float hot = smoothstep(0.55, 0, left); col = lerp(col, ink, smoothstep(1.5, 0.4, left) * 0.8); col = lerp(col, i.b.rgb * 1.3, hot * step(v, 0.998)); } return Finish(col, Edge(d) * (1 - gap), i);
                }
                if (style < 3.5)                                              // vine: leaves wither and drop first
                {
                    float stem = 0.07 * lerp(0.5, 1, saturate(left * 0.3)) - abs(m - 0.09 * sin(x * 1.7 + seed)); d = min(stem, left); float vein = 0; half3 leaf = col;
                    for (int k = -1; k <= 1; k++) { float id = floor(x * 1.25) + k, h = Hash(float2(id, seed)), cx = (id + 0.5 + 0.2 * h) / 1.25, side = fmod(abs(id), 2) < 1 ? 1 : -1, grow = smoothstep(0, 1.4, end - cx - 0.1); float2 p = float2(x - cx, m - 0.09 * sin(cx * 1.7 + seed)); p.y *= side; p = float2(p.x * 0.83 + p.y * 0.55, -p.x * 0.55 + p.y * 0.83) / max(0.05, grow); p.y -= 0.21; float shape = (0.155 * (1 - smoothstep(-0.05, 0.24, p.y)) * smoothstep(-0.24, -0.1, p.y) - 0.015 - abs(p.x)) * grow; if (grow < 0.08) shape = -1; if (shape > d) { d = shape; vein = step(abs(p.x), 0.012); leaf = lerp(i.b.rgb, i.color.rgb, smoothstep(0.2, 1, grow)) * (p.x > 0 ? 0.82 : 1.06); } }
                    col = lerp(d == min(stem, left) ? col * 0.55 : leaf, ink, max(vein * 0.6, 1 - smoothstep(0.012, 0.032, d))); return Finish(col, saturate(d / max(max(fwidth(x), fwidth(y)), 1e-5) + 0.5), i);
                }
                float bite = Noise(float2(y * 6 + seed, 2)) * 0.5 * (1 - v * 0.7); d = min(left - bite, 0.47 - abs(m)); float hole = 0.30 - max(abs(frac(x * 2.4) - 0.5), abs(abs(m) - 0.385) * 4.6 + 0.02); float frameX = frac(x * 0.62), pic = min(min(frameX, 1 - frameX) / 0.62 - 0.06, 0.285 - abs(m));   // film strip
                float id2 = floor(x * 0.62); half3 shot = lerp(i.b.rgb, i.color.rgb, saturate(m * 1.6 + 0.5 + 0.12 * sin(x * 3 + id2))); shot = lerp(shot, 1, Edge(0.09 - length(float2((frameX - 0.3 - 0.4 * Hash(float2(id2, 1))) / 0.62, m - 0.10)))); col = lerp(half3(0.05, 0.045, 0.06), shot, Edge(pic) * smoothstep(0, 0.7, left - bite)); return Finish(col, Edge(d) * (1 - Edge(hole)), i);
            }
            ENDCG
        }
    }
}
