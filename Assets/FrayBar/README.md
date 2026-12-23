# Fray Bar

Progress bars made of something that wears away from the tip.

## Looks

**Ribbon** (frays), **Rope** (unravels), **Fuse** (burns with a spark), **Vine** (leaves wither), **Film** (tears).

## Use it

1. Add **UI > Effects > Fray Bar** and choose a `Style`.
2. Set `Value` from 0 to 1. `Pluck()` makes it twang.
3. It runs left to right. Rotate the object for other directions.

**Try changing:** `Sag`, `Sway` and `Second` (the second colour).

## Which part does what

| File | Job |
|---|---|
| `Runtime/FrayBar.shader` | Shader: all five materials |
| `Runtime/FrayGraphic.cs` | Procedural mesh: a strip that sags, sways and twangs |

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
