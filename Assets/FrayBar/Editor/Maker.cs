using FrayBar.Demo;
using UnityEngine;
using UnityEngine.UI;
using static FrayBar.EditorTools.Kit;

namespace FrayBar.EditorTools
{
    static class Maker
    {
        public static void Make()
        {
            Cam.backgroundColor = Hex("F4C95D"); var c = UI; Color dark = Hex("231942"); var demo = new GameObject("Demo").AddComponent<FuseRace>(); demo.Big = Label(c, "Light the fuse", 0, 440, 1200, 130, 104, dark);
            demo.Fuse = Bar(c, FrayStyle.Fuse, 170, 225, 1080, 50, "D9B98A", "FF7A1A", 46, 6); demo.Bomb = Add<RectTransform>(c, "bomb", -500, 160, 300, 300);
            Box(demo.Bomb, "neck", 98, 74, 90, 80, dark, Round, true).transform.localEulerAngles = new Vector3(0, 0, -50); Box(demo.Bomb, "body", 0, 0, 270, 270, dark, Disc); Box(demo.Bomb, "shine", -58, 62, 62, 40, new Color(1, 1, 1, 0.55f), Disc).transform.localEulerAngles = new Vector3(0, 0, 40);
            demo.Light = Btn(c, "Light it", 60, 60, 300, 104, Hex("E0405E"), Color.white, 54); demo.Cut = Btn(c, "Cut!", 400, 60, 300, 104, dark, Color.white, 54);
            Box(c, "panel", 0, -300, 1720, 460, Hex("FFF3D6"), Round, true); demo.Bars = new FrayGraphic[4]; demo.Uses = new Button[4]; var st = new[] { FrayStyle.Ribbon, FrayStyle.Rope, FrayStyle.Vine, FrayStyle.Film }; string[] what = { "Dash", "Climb", "Nature", "Replay" }, a = { "E0405E", "D8A55F", "4FA35A", "3E7CC9" }, b = { "FFD66B", "8C5A2E", "C98B2B", "F2A65A" };
            for (int i = 0; i < 4; i++) { float x = -420 + (i % 2) * 850, y = -195 - (i / 2) * 210; demo.Uses[i] = Btn(c, what[i], x - 290, y, 200, 96, dark, Color.white, 44); demo.Bars[i] = Bar(c, st[i], x + 100, y, 520, i == 2 ? 120 : 74, a[i], b[i], st[i] == FrayStyle.Rope ? 14 : 6, 7); demo.Bars[i].Seed = i + 1; }
            demo.Flash = Box(c, "flash", 0, 0, 4000, 3000, Color.clear);
        }
        static FrayGraphic Bar(Transform p, FrayStyle s, float x, float y, float w, float h, string a, string b, float sag, float sway) { var f = Add<FrayGraphic>(p, s + " bar", x, y, w, h); f.Style = s; f.color = Hex(a); f.Second = Hex(b); f.Sag = sag; f.Sway = sway; f.raycastTarget = false; return f; }
    }
}
