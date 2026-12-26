using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.InputSystem;

namespace TheShade.Performance
{
    public sealed class PerformanceDiagnosticsOverlay : MonoBehaviour
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private float smoothedDeltaTime;
        private float lastMemorySample;
        private float allocatedMemoryMb;
        private bool visible = true;
        private GUIStyle boxStyle;
        private GUIStyle textStyle;
        private Texture2D backgroundTexture;

        private void Update()
        {
            float delta = Time.unscaledDeltaTime;
            if (delta > 0f)
            {
                float smoothing = 1f - Mathf.Exp(-delta * 2.5f);
                smoothedDeltaTime = Mathf.Lerp(smoothedDeltaTime, delta, smoothing);
            }

            if (Time.unscaledTime - lastMemorySample >= 0.5f)
            {
                lastMemorySample = Time.unscaledTime;
                allocatedMemoryMb = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);
            }

            if (Keyboard.current != null && Keyboard.current.f3Key.wasPressedThisFrame)
                visible = !visible;
        }

        private void OnGUI()
        {
            if (!visible || (!Application.isEditor && !Debug.isDebugBuild))
                return;

            EnsureStyles();
            float fps = smoothedDeltaTime > 0.0001f ? 1f / smoothedDeltaTime : 0f;
            float frameMs = smoothedDeltaTime * 1000f;
            string graphics = SystemInfo.graphicsDeviceName;
            if (string.IsNullOrEmpty(graphics))
                graphics = "Unknown GPU";

            Rect rect = new Rect(12f, 12f, Mathf.Min(330f, Screen.width * 0.17f), 68f);
            GUI.Box(rect, GUIContent.none, boxStyle);
            GUI.Label(new Rect(rect.x + 12f, rect.y + 7f, rect.width - 20f, 22f),
                string.Format("FPS {0:0}   FRAME {1:0.0} ms   RAM {2:0} MB", fps, frameMs, allocatedMemoryMb),
                textStyle);
            if (graphics.Length > 22)
                graphics = graphics.Substring(0, 22);
            GUI.Label(new Rect(rect.x + 12f, rect.y + 32f, rect.width - 20f, 22f),
                string.Format("{0}  {1}x{2}  T{3}", graphics, Screen.width, Screen.height, Application.targetFrameRate),
                textStyle);
        }

        private void EnsureStyles()
        {
            if (boxStyle != null)
                return;

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = backgroundTexture = MakePixel(new Color(0.025f, 0.04f, 0.055f, 0.82f)) }
            };
            textStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.Clamp(Screen.height / 76, 10, 16),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                normal = { textColor = new Color(0.76f, 0.86f, 0.88f) }
            };
        }

        private void OnDestroy()
        {
            if (backgroundTexture != null)
                Destroy(backgroundTexture);
        }

        private static Texture2D MakePixel(Color color)
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, color);
            texture.Apply(false, true);
            return texture;
        }
#endif
    }
}