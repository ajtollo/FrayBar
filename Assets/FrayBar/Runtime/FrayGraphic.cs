using UnityEngine;
using UnityEngine.UI;

namespace FrayBar
{
    public enum FrayStyle { Ribbon, Rope, Fuse, Vine, Film }

    /// A progress bar made of something that wears away: it frays, burns or withers from the tip. Runs left to right; rotate the object for other directions.
    [AddComponentMenu("UI/Effects/Fray Bar")]
    public class FrayGraphic : FxGraphic
    {
        [Range(0, 1)] public float Value = 1; public FrayStyle Style; public Color Second = new Color(1, 0.8f, 0.3f);
        [Tooltip("Pixels")] public float Sag = 20, Sway = 8; public float SwaySpeed = 1.6f, Follow = 8; public float Seed = 1;
        public float Shown { get; private set; } = 1; Spring kick; const int Steps = 36;
        /// Tip of what is left, in this object's own space. Useful for sparks.
        public Vector2 Tip => Along(Shown);

        protected override void OnEnable() { base.OnEnable(); Shown = Value; }
        public void Pluck(float power = 1) => kick.Speed += 900 * power;
        protected override void Tick(float dt) { float was = Shown; Shown = Mathf.Lerp(Shown, Value, 1 - Mathf.Exp(-dt * Follow)); if (Mathf.Abs(Shown - Value) < 0.0005f) Shown = Value; kick.Speed += (was - Shown) * 2600; kick.Goal = 0; kick.Step(dt, 160, 5); SetVerticesDirty(); }
        Vector2 Along(float x)
        {
            var r = rectTransform.rect; float t = Application.isPlaying ? Time.unscaledTime * SwaySpeed : 0, held = x * (Style == FrayStyle.Ribbon || Style == FrayStyle.Vine ? 1 : 1 - x) * (Style == FrayStyle.Ribbon || Style == FrayStyle.Vine ? 0.6f : 2.4f);
            return new Vector2(r.x + r.width * x, r.center.y - Sag * 4 * x * (1 - x) + (Mathf.Sin(t * 2 - x * 5 + Seed) * Sway + kick.Value * Mathf.Sin(x * 8)) * held);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); var r = rectTransform.rect; float v = Application.isPlaying ? Shown : Value, aspect = r.width / Mathf.Max(1, r.height), half = r.height / 2; var second = Linear(Second);
            for (int i = 0; i <= Steps; i++)
            {
                float x = (float)i / Steps; var p = Along(x); var d = (Along(Mathf.Min(1, x + 0.01f)) - Along(Mathf.Max(0, x - 0.01f))).normalized; var n = new Vector2(-d.y, d.x) * half;
                for (int k = 0; k < 2; k++) { var u = UIVertex.simpleVert; u.position = p + (k == 0 ? -n : n); u.color = color; u.uv0 = new Vector4(x, k, 0, 0); u.uv1 = new Vector4(v, (int)Style, aspect, Seed); u.uv2 = second; vh.AddVert(u); }
                if (i > 0) { int b = i * 2; vh.AddTriangle(b - 2, b - 1, b + 1); vh.AddTriangle(b - 2, b + 1, b); }
            }
            if (Style == FrayStyle.Fuse && v > 0.002f && v < 0.999f) { var tip = Along(v); float s = r.height * 2.6f; Quad(vh, new Rect(tip - Vector2.one * s, Vector2.one * s * 2), color, new Vector4(v, 9, 1, Seed), second); }
        }
    }
}
