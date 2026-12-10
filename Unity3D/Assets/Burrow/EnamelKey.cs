using UnityEngine;

namespace MosaicBurrow
{
    // Analytical gold-bezeled stadium-pill control with tactile depression matching cta_play.
    internal static class EnamelKey
    {
        private static Color Hex(string s) { ColorUtility.TryParseHtmlString(s, out var c); return c; }

        internal static readonly Color Emerald = Hex("#22BA32"),
            Sapphire = Hex("#1B74E8"),
            Amber = Hex("#E67E0D"),
            Ruby = Hex("#DC3545"),
            Slate = Hex("#486699");

        private static readonly Color StrokeGreen = Hex("#0B4F1A"),
            StrokeAmber = Hex("#5A2300"),
            StrokeRuby = Hex("#590B16"),
            StrokeSlate = Hex("#0D2149"),
            StrokeBlue = Hex("#082466");

        private static Mesh mesh;
        private static Material finish;
        private static Rect held, released;
        private static float upAt = -1;
        private static bool reduced;

        internal static Color StrokeFor(Color face)
        {
            if (face.g > face.r + 0.15f && face.g > face.b) return StrokeGreen;
            if (face.r > 0.7f && face.g > 0.35f) return StrokeAmber;
            if (face.r > 0.7f) return StrokeRuby;
            if (face.b > face.r && face.b < 0.75f) return StrokeSlate;
            return StrokeBlue;
        }

        internal static void Begin(bool changed, bool reducedMotion)
        {
            reduced = reducedMotion;
            var e = Event.current;
            if (changed || e.rawType == EventType.Ignore)
            {
                held = released = default;
                upAt = -1;
            }
            if (e.rawType == EventType.MouseUp)
            {
                released = held;
                held = default;
                upAt = Time.unscaledTime;
            }
        }

        private static float Travel(Rect hit, bool menu, bool enabled)
        {
            if (!enabled) return 0;
            var e = Event.current;
            bool inside = hit.Contains(e.mousePosition);
            if (e.type == EventType.MouseDown && e.button == 0 && inside) held = hit;
            if ((held == hit && inside) || (menu && MenuKeys.Depressed)) return 1;
            if (reduced || released != hit) return 0;
            float t = Mathf.Clamp01((Time.unscaledTime - upAt) / .135f);
            return (1 - t) * (1 - t) * Mathf.Cos(t * 3.8f);
        }

        internal static Rect Draw(Rect r, Color enamel) => Draw(r, enamel, r, true, true);

        internal static Rect Draw(Rect r, Color enamel, Rect hit, bool menu, bool enabled)
        {
            float press = Travel(hit, menu, enabled);
            float travel = Mathf.Clamp(r.height * 0.065f, 2.0f, 3.6f);
            float down = press * travel;
            Rect cap = new(r.x, r.y + down, r.width, r.height - travel);
            float bevelLift = Mathf.Clamp(cap.height * 0.042f, 1.4f, 2.4f);
            Rect faceRect = new(cap.x, cap.y - (0.55f + bevelLift * 0.5f), cap.width, cap.height);

            if (Event.current.type != EventType.Repaint) return faceRect;
            if (mesh == null)
            {
                mesh = Build();
                finish = new Material(Resources.Load<Shader>("EnamelKey")) { hideFlags = HideFlags.HideAndDontSave };
            }

            float halfW = cap.width * 0.5f;
            float halfH = cap.height * 0.5f;
            float shadowDrop = Mathf.Clamp(cap.height * 0.075f, 2.0f, 4.2f) * (1.0f - 0.55f * press);

            var m = GUI.matrix;
            Vector3 origin = m.MultiplyPoint3x4(new Vector3(cap.center.x, cap.center.y, 0));
            finish.SetVector("_Clip", new Vector4(2 * origin.x / Screen.width - 1, 1 - 2 * origin.y / Screen.height,
                2 * m.m00 / Screen.width, -2 * m.m11 / Screen.height));
            finish.SetVector("_Shape", new Vector4(halfW, halfH, Mathf.Min(halfW, halfH), shadowDrop));
            finish.SetVector("_Pad", new Vector4(halfW + 8f, halfH + 8f, bevelLift, 0f));
            bool hover = enabled && !Input.touchSupported && hit.Contains(Event.current.mousePosition);
            finish.SetVector("_Tint", new Vector4(enamel.r, enamel.g, enamel.b, press * 0.09f - (hover ? 0.045f : 0f)));
            finish.SetPass(0);
            Graphics.DrawMeshNow(mesh, Matrix4x4.identity);
            return faceRect;
        }

        private static Mesh Build()
        {
            var result = new Mesh { name = "Enamel pill button", hideFlags = HideFlags.HideAndDontSave };
            result.SetVertices(new[]
            {
                new Vector3(-1f, -1f, 0f),
                new Vector3( 1f, -1f, 0f),
                new Vector3( 1f,  1f, 0f),
                new Vector3(-1f,  1f, 0f)
            });
            result.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            result.UploadMeshData(true);
            return result;
        }

        internal static void Dispose()
        {
            if (mesh != null) Object.Destroy(mesh);
            if (finish != null) Object.Destroy(finish);
            mesh = null;
            finish = null;
        }
    }
}
