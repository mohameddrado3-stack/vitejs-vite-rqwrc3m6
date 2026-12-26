using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using TheShade.CameraSystem;
using TheShade.Input;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TheShade.Runtime
{
    [DefaultExecutionOrder(-200)]
    public sealed class MobileGameHUD : MonoBehaviour
    {
        private int movePointer = -1;
        private int lookPointer = -1;
        private int pinchPointer = -1;
        private int sprintPointer = -1;
        private Vector2 moveOrigin;
        private Vector2 movePosition;
        private Vector2 lookPosition;
        private Vector2 pinchPosition;
        private float pinchStartDistance;
        private float pinchStartCameraDistance;
        private OrbitCameraRig cameraRig;
        private Texture2D circleTexture;
        private GUIStyle titleStyle;
        private GUIStyle statusStyle;
        private GUIStyle buttonStyle;
        private string statusMessage = "اتجه إلى منصة الضوء واضبط اتجاهه لفتح البوابة.";
        private Vector2 idleJoystickCenter;

        public void Configure(OrbitCameraRig rig)
        {
            cameraRig = rig;
        }

        public void SetStatus(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
                statusMessage = message;
        }

        private void Awake()
        {
            EnhancedTouchSupport.Enable();
            circleTexture = CreateCircleTexture();
            idleJoystickCenter = new Vector2(Screen.width * 0.15f, Screen.height * 0.19f);
        }

        private void Update()
        {
            ReadTouchInput();
        }

        private void ReadTouchInput()
        {
            var touches = Touch.activeTouches;
            for (int i = 0; i < touches.Count; i++)
            {
                Touch touch = touches[i];
                int id = touch.touchId;
                Vector2 position = touch.screenPosition;

                if (touch.phase == TouchPhase.Began)
                {
                    BeginTouch(id, position);
                    continue;
                }

                if (id == movePointer)
                {
                    movePosition = position;
                    float radius = Mathf.Max(70f, Screen.height * 0.115f);
                    Vector2 axis = (movePosition - moveOrigin) / radius;
                    MobileInputState.MoveAxis = Vector2.ClampMagnitude(axis, 1f);
                }
                else if (id == lookPointer)
                {
                    if (pinchPointer < 0)
                    {
                        Vector2 delta = position - lookPosition;
                        MobileInputState.AddLookDelta(new Vector2(
                            delta.x / Mathf.Max(1f, Screen.width) * 280f,
                            delta.y / Mathf.Max(1f, Screen.height) * 200f));
                    }
                    lookPosition = position;
                    ApplyPinch();
                }
                else if (id == pinchPointer)
                {
                    pinchPosition = position;
                    ApplyPinch();
                }

                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    EndTouch(id);
            }
        }

        private void BeginTouch(int id, Vector2 position)
        {
            Rect jump = GetJumpRect();
            Rect interact = GetInteractRect();
            Rect sprint = GetSprintRect();
            Rect rotateLeft = GetLightRotateLeftRect();
            Rect rotateRight = GetLightRotateRightRect();

            if (jump.Contains(position))
            {
                MobileInputState.PressJump();
                return;
            }

            if (interact.Contains(position))
            {
                MobileInputState.PressInteract();
                return;
            }

            if (sprint.Contains(position))
            {
                sprintPointer = id;
                MobileInputState.SetSprintHeld(true);
                return;
            }

            if (rotateLeft.Contains(position))
            {
                MobileInputState.RotateLight(-1);
                return;
            }

            if (rotateRight.Contains(position))
            {
                MobileInputState.RotateLight(1);
                return;
            }

            if (position.x < Screen.width * 0.48f && movePointer < 0)
            {
                movePointer = id;
                moveOrigin = position;
                movePosition = position;
                MobileInputState.MoveAxis = Vector2.zero;
                return;
            }

            if (position.x >= Screen.width * 0.48f)
            {
                if (lookPointer < 0)
                {
                    lookPointer = id;
                    lookPosition = position;
                }
                else if (pinchPointer < 0)
                {
                    pinchPointer = id;
                    pinchPosition = position;
                    pinchStartDistance = Vector2.Distance(lookPosition, pinchPosition);
                    pinchStartCameraDistance = cameraRig != null ? cameraRig.Distance : 4.7f;
                }
            }
        }

        private void ApplyPinch()
        {
            if (lookPointer < 0 || pinchPointer < 0 || cameraRig == null)
                return;

            float currentDistance = Vector2.Distance(lookPosition, pinchPosition);
            float change = (currentDistance - pinchStartDistance) * 0.012f;
            cameraRig.SetDistance(pinchStartCameraDistance - change);
        }

        private void EndTouch(int id)
        {
            if (id == movePointer)
            {
                movePointer = -1;
                MobileInputState.MoveAxis = Vector2.zero;
            }

            if (id == lookPointer || id == pinchPointer)
            {
                lookPointer = -1;
                pinchPointer = -1;
                pinchStartDistance = 0f;
            }

            if (id == sprintPointer)
            {
                sprintPointer = -1;
                MobileInputState.SetSprintHeld(false);
            }
        }

        private Rect GetJumpRect()
        {
            float size = GetButtonSize();
            return new Rect(Screen.width - size - 34f, size * 0.48f, size, size);
        }

        private Rect GetInteractRect()
        {
            float size = GetButtonSize();
            return new Rect(Screen.width - size * 2f - 52f, size * 0.48f, size, size);
        }

        private Rect GetSprintRect()
        {
            float size = GetButtonSize() * 0.78f;
            return new Rect(Screen.width - size - 42f, size * 1.8f, size, size);
        }

        private Rect GetLightRotateLeftRect()
        {
            float size = GetButtonSize() * 0.72f;
            return new Rect(Screen.width - size * 2f - 34f, Screen.height * 0.52f, size, size);
        }

        private Rect GetLightRotateRightRect()
        {
            float size = GetButtonSize() * 0.72f;
            return new Rect(Screen.width - size - 22f, Screen.height * 0.52f, size, size);
        }

        private float GetButtonSize()
        {
            return Mathf.Clamp(Screen.height * 0.125f, 76f, 132f);
        }

        private void OnGUI()
        {
            EnsureStyles();
            DrawHeader();

            if (Application.isMobilePlatform)
            {
                float radius = Mathf.Clamp(Screen.height * 0.115f, 68f, 120f);
                Vector2 center = movePointer >= 0 ? moveOrigin : idleJoystickCenter;
                Vector2 handle = movePointer >= 0
                    ? Vector2.Lerp(center, movePosition, 0.82f)
                    : center;

                DrawCircle(new Rect(center.x - radius, Screen.height - center.y - radius, radius * 2f, radius * 2f), new Color(0.12f, 0.18f, 0.22f, 0.48f));
                DrawCircle(new Rect(handle.x - radius * 0.34f, Screen.height - handle.y - radius * 0.34f, radius * 0.68f, radius * 0.68f), new Color(0.78f, 0.84f, 0.82f, 0.82f));

                DrawButton(GetJumpRect(), "JUMP", new Color(0.74f, 0.43f, 0.22f, 0.82f));
                DrawButton(GetInteractRect(), "USE", new Color(0.62f, 0.69f, 0.55f, 0.82f));
                DrawButton(GetSprintRect(), "RUN", new Color(0.33f, 0.48f, 0.56f, 0.82f));
                DrawButton(GetLightRotateLeftRect(), "−10°", new Color(0.34f, 0.50f, 0.62f, 0.88f));
                DrawButton(GetLightRotateRightRect(), "+10°", new Color(0.43f, 0.60f, 0.67f, 0.88f));
                GUI.Label(new Rect(18f, Screen.height - 42f, 330f, 28f), "MOVE", statusStyle);
                GUI.Label(new Rect(Screen.width - 440f, Screen.height - 42f, 420f, 28f), "DRAG TO LOOK  •  PINCH TO ZOOM", statusStyle);
            }
            else
            {
                GUI.Label(new Rect(18f, Screen.height - 62f, Screen.width - 36f, 44f),
                    "WASD / ARROWS: MOVE     MOUSE RIGHT: LOOK     Q / E: ROTATE LIGHT     F: USE     SHIFT: RUN     SPACE: JUMP",
                    statusStyle);
            }
        }

        private void DrawHeader()
        {
            float width = Mathf.Min(Screen.width * 0.62f, 940f);
            float x = (Screen.width - width) * 0.5f;
            GUI.Box(new Rect(x, 18f, width, 94f), GUIContent.none);
            GUI.Label(new Rect(x + 16f, 22f, width - 32f, 34f), "THE SHADE  /  THE DROWNED OBSERVATORY", titleStyle);
            GUI.Label(new Rect(x + 18f, 56f, width - 36f, 48f), statusMessage, statusStyle);
        }

        private void DrawButton(Rect screenRect, string label, Color tint)
        {
            Rect guiRect = new Rect(
                screenRect.x,
                Screen.height - screenRect.y - screenRect.height,
                screenRect.width,
                screenRect.height);
            DrawCircle(guiRect, tint);
            GUI.Label(guiRect, label, buttonStyle);
        }

        private void DrawCircle(Rect rect, Color tint)
        {
            if (circleTexture == null)
                return;

            Color previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(rect, circleTexture, ScaleMode.StretchToFill, true);
            GUI.color = previous;
        }

        private void EnsureStyles()
        {
            if (titleStyle != null)
                return;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.height / 36, 16, 28),
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.91f, 0.88f, 0.78f) }
            };
            statusStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                fontSize = Mathf.Clamp(Screen.height / 58, 12, 19),
                normal = { textColor = new Color(0.80f, 0.84f, 0.82f) }
            };
            buttonStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.height / 54, 13, 21),
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
        }

        private static Texture2D CreateCircleTexture()
        {
            const int size = 96;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "THE_SHADE HUD Circle";
            texture.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[size * size];
            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = size * 0.48f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01(radius - distance + 1f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private void OnDisable()
        {
            MobileInputState.Reset();
            movePointer = -1;
            lookPointer = -1;
            pinchPointer = -1;
            sprintPointer = -1;
        }

        private void OnDestroy()
        {
            if (circleTexture != null)
                Destroy(circleTexture);
            EnhancedTouchSupport.Disable();
        }
    }
}