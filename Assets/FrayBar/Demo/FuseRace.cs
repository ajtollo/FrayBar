using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrayBar.Demo
{
    /// Beat the fuse: cut it before it reaches the bomb. The bars below show the other looks as cooldowns.
    public class FuseRace : MonoBehaviour, ITour
    {
        public FrayGraphic Fuse; public RectTransform Bomb; public Button Light, Cut; public TMP_Text Big; public FrayGraphic[] Bars; public Button[] Uses; public Image Flash; public float Seconds = 6; bool lit; float shake, flash; Vector2 home;
        void Start()
        {
            home = Bomb.anchoredPosition; Light.onClick.AddListener(Go); Cut.onClick.AddListener(() => { if (!lit) return; lit = false; Big.text = Fuse.Value < 0.12f ? "So close!" : "Phew!"; Fuse.Pluck(2); });
            for (int i = 0; i < Bars.Length; i++) { int k = i; Uses[i].onClick.AddListener(() => { Bars[k].Value = Mathf.Max(0, Bars[k].Value - 0.35f); Bars[k].Pluck(1.2f); }); }
        }
        void Go() { Fuse.Value = 1; Fuse.Follow = 30; lit = true; Big.text = "Cut it!"; Bomb.gameObject.SetActive(true); }
        void Update()
        {
            float dt = Time.deltaTime; if (lit) { Fuse.Value -= dt / Seconds; shake = (1 - Fuse.Value) * 7; if (Fuse.Value <= 0) { lit = false; Fuse.Value = 0; flash = 1; Big.text = "BOOM!"; Bomb.gameObject.SetActive(false); } } else shake = Mathf.MoveTowards(shake, 0, dt * 20);
            Bomb.anchoredPosition = home + UnityEngine.Random.insideUnitCircle * shake; flash = Mathf.MoveTowards(flash, 0, dt * 1.6f); Flash.color = new Color(1, 0.85f, 0.5f, flash); foreach (var b in Bars) b.Value = Mathf.Min(1, b.Value + dt * 0.10f);
        }
        public IEnumerator Tour(Func<string, IEnumerator> shot)
        {
            yield return shot("FrayBar-1-whole"); Light.onClick.Invoke(); foreach (var u in Uses) { u.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.15f); } yield return new WaitForSecondsRealtime(1.5f); foreach (var u in Uses) u.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.8f); yield return shot("FrayBar-2-burning"); while (lit) yield return null; yield return new WaitForSecondsRealtime(0.55f); yield return shot("FrayBar-3-boom");
        }
    }
}
