using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using TheShade.CameraSystem;
using TheShade.Input;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TheShade.Runtime
{
    [DefaultExecutionOrder(-200)]
    public sealed class MobileGameHUD : MonoBehaviour
    {
        private struct TouchButtonVisual
        {
            public Image background;
            public Text label;
        }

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
        private Canvas uiCanvas;
        private RectTransform canvasRect;
        private Image headerPanel;
        private Text titleText;
        private Text statusText;
        private Text objectiveText;
        private Text desktopHints;
        private Text shadowProgressLabel;
        private Text shadowProgressValue;
        private Image shadowProgressTrack;
        private Image shadowProgressFill;
        private float lastShadowProgress = -1f;
        private bool lastShadowActive;
        private Image joystickBase;
        private Image joystickHandle;
        private TouchButtonVisual jumpVisual;
        private TouchButtonVisual interactVisual;
        private TouchButtonVisual sprintVisual;
        private TouchButtonVisual lightLeftVisual;
        private TouchButtonVisual lightRightVisual;
        private Sprite roundedPanelSprite;
        private Sprite circleSprite;
        private Texture2D roundedPanelTexture;
        private Texture2D circleTexture;
        private Vector2 idleJoystickCenter;
        private int lastScreenWidth;
        private int lastScreenHeight;
        private string statusMessage = "Restore the First Seal. Find the bronze light console.";
        private float statusPulse;

        public void Configure(OrbitCameraRig rig)
        {
            cameraRig = rig;
        }

        public void SetStatus(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            statusMessage = message;
            if (statusText != null)
                statusText.text = statusMessage;
            statusPulse = 0.32f;
        }

        public void SetShadowProgress(float coverage, float requiredCoverage, bool active)
        {
            float normalized = requiredCoverage > 0.001f
                ? Mathf.Clamp01(coverage / requiredCoverage)
                : 0f;

            if (Mathf.Abs(normalized - lastShadowProgress) < 0.008f && active == lastShadowActive)
                return;

            lastShadowProgress = normalized;
            lastShadowActive = active;

            if (shadowProgressFill != null)
            {
                shadowProgressFill.fillAmount = normalized;
                shadowProgressFill.color = active
                    ? new Color(1f, 0.68f, 0.25f, 1f)
                    : Color.Lerp(new Color(0.10f, 0.35f, 0.43f, 1f), new Color(0.18f, 0.78f, 0.88f, 1f), normalized);
            }

            if (shadowProgressLabel != null)
                shadowProgressLabel.text = active ? "FIRST SEAL CHARGED" : "SHADOW ALIGNMENT";
            if (shadowProgressValue != null)
                shadowProgressValue.text = Mathf.RoundToInt(normalized * 100f) + "%";
        }

        private void Awake()
        {
            EnhancedTouchSupport.Enable();
            BuildCanvasIfNeeded();
            BuildVisualHierarchy();
            RefreshLayout(true);
            if (statusText != null)
                statusText.text = statusMessage;
        }

        private void Update()
        {
            ReadTouchInput();
            RefreshLayout(false);
            UpdateJoystickVisual();

            if (statusPulse > 0f)
            {
                statusPulse = Mathf.Max(0f, statusPulse - Time.unscaledDeltaTime);
                if (headerPanel != null)
                {
                    float pulse = Mathf.Clamp01(statusPulse / 0.32f);
                    headerPanel.color = Color.Lerp(
                        new Color(0.055f, 0.075f, 0.088f, 0.94f),
                        new Color(0.10f, 0.15f, 0.16f, 0.98f),
                        pulse * 0.45f);
                }
            }
        }

        private void BuildCanvasIfNeeded()
        {
            Canvas[] canvases = FindObjectsOfType<Canvas>();
            for (int i = 0; i < canvases.Length; i++)
            {
                if (canvases[i] != null && canvases[i].renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    uiCanvas = canvases[i];
                    break;
                }
            }

            if (uiCanvas == null)
            {
                GameObject canvasObject = new GameObject(
                    "THE_SHADE_HUD_Canvas",
                    typeof(RectTransform),
                    typeof(Canvas),
                    typeof(CanvasScaler),
                    typeof(GraphicRaycaster));
                uiCanvas = canvasObject.GetComponent<Canvas>();
                uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }

            uiCanvas.sortingOrder = 120;
            canvasRect = uiCanvas.GetComponent<RectTransform>();

            CanvasScaler scaler = uiCanvas.GetComponent<CanvasScaler>();
            if (scaler == null)
                scaler = uiCanvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

            if (uiCanvas.GetComponent<GraphicRaycaster>() == null)
                uiCanvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        private void BuildVisualHierarchy()
        {
            roundedPanelTexture = CreateRoundedPanelTexture();
            circleTexture = CreateCircleTexture();
            roundedPanelSprite = Sprite.Create(
                roundedPanelTexture,
                new Rect(0f, 0f, roundedPanelTexture.width, roundedPanelTexture.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(28f, 28f, 28f, 28f));
            circleSprite = Sprite.Create(
                circleTexture,
                new Rect(0f, 0f, circleTexture.width, circleTexture.height),
                new Vector2(0.5f, 0.5f),
                100f);

            Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            headerPanel = CreateImage("Mission Panel", roundedPanelSprite, new Color(0.055f, 0.075f, 0.088f, 0.94f), true);
            RectTransform panelRect = headerPanel.rectTransform;
            panelRect.anchorMin = new Vector2(0.5f, 1f);
            panelRect.anchorMax = new Vector2(0.5f, 1f);
            panelRect.pivot = new Vector2(0.5f, 1f);
            panelRect.sizeDelta = new Vector2(850f, 142f);
            panelRect.anchoredPosition = new Vector2(0f, -16f);

            Outline panelOutline = headerPanel.gameObject.AddComponent<Outline>();
            panelOutline.effectColor = new Color(0.68f, 0.49f, 0.25f, 0.55f);
            panelOutline.effectDistance = new Vector2(1.2f, -1.2f);

            Shadow panelShadow = headerPanel.gameObject.AddComponent<Shadow>();
            panelShadow.effectColor = new Color(0f, 0f, 0f, 0.42f);
            panelShadow.effectDistance = new Vector2(0f, -5f);

            titleText = CreateText("Mission Title", headerPanel.transform, font, 22, FontStyle.Bold, TextAnchor.MiddleCenter);
            RectTransform titleRect = titleText.rectTransform;
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.offsetMin = new Vector2(20f, -42f);
            titleRect.offsetMax = new Vector2(-20f, -8f);
            titleText.text = "THE SHADE   /   THE DROWNED OBSERVATORY";
            titleText.color = new Color(0.90f, 0.76f, 0.52f, 1f);

            objectiveText = CreateText("Mission Objective", headerPanel.transform, font, 14, FontStyle.Bold, TextAnchor.MiddleCenter);
            RectTransform objectiveRect = objectiveText.rectTransform;
            objectiveRect.anchorMin = new Vector2(0f, 1f);
            objectiveRect.anchorMax = new Vector2(1f, 1f);
            objectiveRect.pivot = new Vector2(0.5f, 1f);
            objectiveRect.offsetMin = new Vector2(20f, -68f);
            objectiveRect.offsetMax = new Vector2(-20f, -43f);
            objectiveText.text = "MISSION 01     •     RESTORE THE FIRST SUN-SEAL";
            objectiveText.color = new Color(0.53f, 0.73f, 0.73f, 1f);

            statusText = CreateText("Mission Status", headerPanel.transform, font, 17, FontStyle.Normal, TextAnchor.MiddleCenter);
            RectTransform statusRect = statusText.rectTransform;
            statusRect.anchorMin = new Vector2(0f, 1f);
            statusRect.anchorMax = new Vector2(1f, 1f);
            statusRect.pivot = new Vector2(0.5f, 1f);
            statusRect.offsetMin = new Vector2(18f, -101f);
            statusRect.offsetMax = new Vector2(-18f, -72f);
            statusText.text = statusMessage;
            statusText.color = new Color(0.88f, 0.90f, 0.87f, 1f);
            statusText.resizeTextForBestFit = true;
            statusText.resizeTextMinSize = 12;
            statusText.resizeTextMaxSize = 18;

            shadowProgressLabel = CreateText("Shadow Progress Label", headerPanel.transform, font, 11, FontStyle.Bold, TextAnchor.MiddleLeft);
            RectTransform progressLabelRect = shadowProgressLabel.rectTransform;
            progressLabelRect.anchorMin = new Vector2(0f, 0f);
            progressLabelRect.anchorMax = new Vector2(0f, 0f);
            progressLabelRect.pivot = new Vector2(0f, 0f);
            progressLabelRect.sizeDelta = new Vector2(170f, 18f);
            progressLabelRect.anchoredPosition = new Vector2(18f, 5f);
            shadowProgressLabel.text = "SHADOW ALIGNMENT";
            shadowProgressLabel.color = new Color(0.58f, 0.73f, 0.74f, 1f);

            shadowProgressValue = CreateText("Shadow Progress Value", headerPanel.transform, font, 11, FontStyle.Bold, TextAnchor.MiddleRight);
            RectTransform progressValueRect = shadowProgressValue.rectTransform;
            progressValueRect.anchorMin = new Vector2(1f, 0f);
            progressValueRect.anchorMax = new Vector2(1f, 0f);
            progressValueRect.pivot = new Vector2(1f, 0f);
            progressValueRect.sizeDelta = new Vector2(70f, 18f);
            progressValueRect.anchoredPosition = new Vector2(-18f, 5f);
            shadowProgressValue.text = "0%";
            shadowProgressValue.color = new Color(0.85f, 0.90f, 0.88f, 1f);

            shadowProgressTrack = CreateImage("Shadow Progress Track", roundedPanelSprite, new Color(0.018f, 0.035f, 0.042f, 0.95f), true);
            shadowProgressTrack.transform.SetParent(headerPanel.transform, false);
            RectTransform trackRect = shadowProgressTrack.rectTransform;
            trackRect.anchorMin = new Vector2(0.5f, 0f);
            trackRect.anchorMax = new Vector2(0.5f, 0f);
            trackRect.pivot = new Vector2(0.5f, 0f);
            trackRect.sizeDelta = new Vector2(430f, 9f);
            trackRect.anchoredPosition = new Vector2(0f, 10f);

            shadowProgressFill = CreateImage("Shadow Progress Fill", circleSprite, new Color(0.15f, 0.62f, 0.72f, 1f), false);
            shadowProgressFill.transform.SetParent(shadowProgressTrack.transform, false);
            shadowProgressFill.type = Image.Type.Filled;
            shadowProgressFill.fillMethod = Image.FillMethod.Horizontal;
            shadowProgressFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            shadowProgressFill.fillAmount = 0f;
            RectTransform fillRect = shadowProgressFill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            desktopHints = CreateText("Desktop Controls", canvasRect, font, 15, FontStyle.Bold, TextAnchor.MiddleCenter);
            RectTransform desktopRect = desktopHints.rectTransform;
            desktopRect.anchorMin = new Vector2(0.5f, 0f);
            desktopRect.anchorMax = new Vector2(0.5f, 0f);
            desktopRect.pivot = new Vector2(0.5f, 0f);
            desktopRect.sizeDelta = new Vector2(900f, 44f);
            desktopRect.anchoredPosition = new Vector2(0f, 18f);
            desktopHints.text = "WASD MOVE   •   RIGHT MOUSE LOOK   •   Q / E LIGHT   •   F USE   •   SPACE JUMP   •   SHIFT RUN";
            desktopHints.color = new Color(0.72f, 0.80f, 0.80f, 0.9f);

            joystickBase = CreateImage("Touch Joystick Base", circleSprite, new Color(0.14f, 0.21f, 0.24f, 0.56f), false);
            joystickHandle = CreateImage("Touch Joystick Handle", circleSprite, new Color(0.79f, 0.83f, 0.79f, 0.86f), false);

            jumpVisual = CreateTouchButton("Jump Button", "JUMP", new Color(0.68f, 0.39f, 0.19f, 0.90f), font);
            interactVisual = CreateTouchButton("Interact Button", "USE", new Color(0.30f, 0.53f, 0.47f, 0.92f), font);
            sprintVisual = CreateTouchButton("Sprint Button", "RUN", new Color(0.25f, 0.43f, 0.52f, 0.90f), font);
            lightLeftVisual = CreateTouchButton("Light Rotate Left", "−10°", new Color(0.31f, 0.50f, 0.58f, 0.92f), font);
            lightRightVisual = CreateTouchButton("Light Rotate Right", "+10°", new Color(0.31f, 0.50f, 0.58f, 0.92f), font);

            bool mobile = Application.isMobilePlatform;
            joystickBase.gameObject.SetActive(mobile);
            joystickHandle.gameObject.SetActive(mobile);
            SetButtonActive(jumpVisual, mobile);
            SetButtonActive(interactVisual, mobile);
            SetButtonActive(sprintVisual, mobile);
            SetButtonActive(lightLeftVisual, mobile);
            SetButtonActive(lightRightVisual, mobile);
            desktopHints.gameObject.SetActive(!mobile);
        }

        private TouchButtonVisual CreateTouchButton(string objectName, string label, Color tint, Font font)
        {
            Image image = CreateImage(objectName, circleSprite, tint, false);
            Outline outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.85f, 0.91f, 0.88f, 0.55f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            Text text = CreateText(objectName + " Label", image.transform, font, 16, FontStyle.Bold, TextAnchor.MiddleCenter);
            text.text = label;
            text.color = Color.white;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 11;
            text.resizeTextMaxSize = 18;

            RectTransform labelRect = text.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(4f, 4f);
            labelRect.offsetMax = new Vector2(-4f, -4f);

            return new TouchButtonVisual { background = image, label = text };
        }

        private Image CreateImage(string objectName, Sprite sprite, Color color, bool sliced)
        {
            GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imageObject.transform.SetParent(uiCanvas.transform, false);
            Image image = imageObject.GetComponent<Image>();
            image.sprite = sprite;
            image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text CreateText(string objectName, Transform parent, Font font, int fontSize, FontStyle style, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            Text text = textObject.GetComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.supportRichText = false;
            text.raycastTarget = false;
            return text;
        }

        private void ReadTouchInput()
        {
            if (!Application.isMobilePlatform)
                return;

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
                    float radius = GetJoystickRadius();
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
            if (GetJumpRect().Contains(position))
            {
                MobileInputState.PressJump();
                return;
            }
            if (GetInteractRect().Contains(position))
            {
                MobileInputState.PressInteract();
                return;
            }
            if (GetSprintRect().Contains(position))
            {
                sprintPointer = id;
                MobileInputState.SetSprintHeld(true);
                return;
            }
            if (GetLightRotateLeftRect().Contains(position))
            {
                MobileInputState.RotateLight(-1);
                return;
            }
            if (GetLightRotateRightRect().Contains(position))
            {
                MobileInputState.RotateLight(1);
                return;
            }

            Rect safe = GetSafeArea();
            if (position.x < safe.xMin + safe.width * 0.48f && movePointer < 0)
            {
                movePointer = id;
                moveOrigin = position;
                movePosition = position;
                MobileInputState.MoveAxis = Vector2.zero;
                return;
            }

            if (position.x >= safe.xMin + safe.width * 0.48f)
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

            if (id == lookPointer)
            {
                if (pinchPointer >= 0)
                {
                    lookPointer = pinchPointer;
                    lookPosition = pinchPosition;
                    pinchPointer = -1;
                    pinchStartDistance = 0f;
                }
                else
                {
                    lookPointer = -1;
                }
            }
            else if (id == pinchPointer)
            {
                pinchPointer = -1;
                pinchStartDistance = 0f;
            }

            if (id == sprintPointer)
            {
                sprintPointer = -1;
                MobileInputState.SetSprintHeld(false);
            }
        }

        private void RefreshLayout(bool force)
        {
            if (uiCanvas == null)
                return;

            if (!force && lastScreenWidth == Screen.width && lastScreenHeight == Screen.height)
                return;

            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;
            idleJoystickCenter = GetJoystickCenter();

            float radius = GetJoystickRadius();
            PlaceScreenRect(joystickBase.rectTransform,
                new Rect(idleJoystickCenter.x - radius, idleJoystickCenter.y - radius, radius * 2f, radius * 2f));
            PlaceScreenRect(joystickHandle.rectTransform,
                new Rect(idleJoystickCenter.x - radius * 0.32f, idleJoystickCenter.y - radius * 0.32f, radius * 0.64f, radius * 0.64f));

            float buttonSize = GetButtonSize();
            PlaceScreenRect(jumpVisual.background.rectTransform, GetJumpRect());
            PlaceScreenRect(interactVisual.background.rectTransform, GetInteractRect());
            PlaceScreenRect(sprintVisual.background.rectTransform, GetSprintRect());
            PlaceScreenRect(lightLeftVisual.background.rectTransform, GetLightRotateLeftRect());
            PlaceScreenRect(lightRightVisual.background.rectTransform, GetLightRotateRightRect());

            bool mobile = Application.isMobilePlatform;
            joystickBase.gameObject.SetActive(mobile);
            joystickHandle.gameObject.SetActive(mobile);
            SetButtonActive(jumpVisual, mobile);
            SetButtonActive(interactVisual, mobile);
            SetButtonActive(sprintVisual, mobile);
            SetButtonActive(lightLeftVisual, mobile);
            SetButtonActive(lightRightVisual, mobile);
            desktopHints.gameObject.SetActive(!mobile);
        }

        private void UpdateJoystickVisual()
        {
            if (!Application.isMobilePlatform || joystickBase == null || joystickHandle == null)
                return;

            float radius = GetJoystickRadius();
            Vector2 center = movePointer >= 0 ? moveOrigin : idleJoystickCenter;
            Vector2 handle = movePointer >= 0
                ? Vector2.Lerp(center, movePosition, 0.82f)
                : center;

            float scale = Mathf.Max(0.01f, uiCanvas.scaleFactor);
            joystickBase.rectTransform.anchoredPosition = center / scale;
            joystickHandle.rectTransform.anchoredPosition = handle / scale;
            joystickBase.rectTransform.sizeDelta = Vector2.one * (radius * 2f / scale);
            joystickHandle.rectTransform.sizeDelta = Vector2.one * (radius * 0.64f / scale);
        }

        private void PlaceScreenRect(RectTransform rectTransform, Rect screenRect)
        {
            float scale = Mathf.Max(0.01f, uiCanvas.scaleFactor);
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.zero;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = screenRect.center / scale;
            rectTransform.sizeDelta = screenRect.size / scale;
        }

        private static void SetButtonActive(TouchButtonVisual visual, bool active)
        {
            if (visual.background != null)
                visual.background.gameObject.SetActive(active);
        }

        private Rect GetJumpRect()
        {
            Rect safe = GetSafeArea();
            float size = GetButtonSize();
            return new Rect(safe.xMax - size - 30f, safe.yMin + size * 0.48f, size, size);
        }

        private Rect GetInteractRect()
        {
            Rect safe = GetSafeArea();
            float size = GetButtonSize();
            return new Rect(safe.xMax - size * 2f - 54f, safe.yMin + size * 0.48f, size, size);
        }

        private Rect GetSprintRect()
        {
            Rect safe = GetSafeArea();
            float size = GetButtonSize() * 0.78f;
            return new Rect(safe.xMax - size - 38f, safe.yMin + size * 1.82f, size, size);
        }

        private Rect GetLightRotateLeftRect()
        {
            Rect safe = GetSafeArea();
            float size = GetButtonSize() * 0.72f;
            return new Rect(safe.xMax - size * 2f - 44f, safe.yMin + safe.height * 0.52f, size, size);
        }

        private Rect GetLightRotateRightRect()
        {
            Rect safe = GetSafeArea();
            float size = GetButtonSize() * 0.72f;
            return new Rect(safe.xMax - size - 22f, safe.yMin + safe.height * 0.52f, size, size);
        }

        private Vector2 GetJoystickCenter()
        {
            Rect safe = GetSafeArea();
            return new Vector2(safe.xMin + safe.width * 0.15f, safe.yMin + safe.height * 0.19f);
        }

        private float GetJoystickRadius()
        {
            return Mathf.Clamp(GetSafeArea().height * 0.115f, 68f, 120f);
        }

        private float GetButtonSize()
        {
            return Mathf.Clamp(GetSafeArea().height * 0.125f, 76f, 132f);
        }

        private static Rect GetSafeArea()
        {
            Rect safe = Screen.safeArea;
            return safe.width > 0f && safe.height > 0f
                ? safe
                : new Rect(0f, 0f, Screen.width, Screen.height);
        }

        private static Texture2D CreateRoundedPanelTexture()
        {
            const int size = 128;
            const float cornerRadius = 24f;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "THE_SHADE_UI_RoundedPanel";
            texture.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[size * size];
            Vector2 half = new Vector2(size * 0.5f, size * 0.5f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(Mathf.Abs(x + 0.5f - half.x), Mathf.Abs(y + 0.5f - half.y));
                    Vector2 q = p - new Vector2(half.x - cornerRadius, half.y - cornerRadius);
                    Vector2 outside = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f));
                    float distance = outside.magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - cornerRadius;
                    float alpha = 1f - Mathf.SmoothStep(-1.2f, 1.2f, distance);
                    float vertical = y / (float)(size - 1);
                    float edge = Mathf.Clamp01(1f - Mathf.Max(p.x, p.y) / (size * 0.5f));
                    Color baseColor = Color.Lerp(new Color(0.035f, 0.052f, 0.064f, 1f), new Color(0.095f, 0.125f, 0.135f, 1f), vertical);
                    float highlight = Mathf.SmoothStep(0.90f, 1f, edge) * 0.13f;
                    pixels[y * size + x] = new Color(baseColor.r + highlight, baseColor.g + highlight, baseColor.b + highlight, alpha * 0.98f);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static Texture2D CreateCircleTexture()
        {
            const int size = 128;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "THE_SHADE_UI_Circle";
            texture.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[size * size];
            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = size * 0.47f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01(radius - distance + 1.2f);
                    float edge = Mathf.Clamp01(1f - Mathf.Abs(distance - radius * 0.88f) / 8f);
                    float light = Mathf.Clamp01(1f - distance / radius);
                    float shade = 0.16f + light * 0.18f + edge * 0.18f;
                    pixels[y * size + x] = new Color(shade, shade * 1.08f, shade * 1.10f, alpha * 0.96f);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, false);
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
            EnhancedTouchSupport.Disable();
            if (roundedPanelSprite != null)
                Destroy(roundedPanelSprite);
            if (circleSprite != null)
                Destroy(circleSprite);
            if (roundedPanelTexture != null)
                Destroy(roundedPanelTexture);
            if (circleTexture != null)
                Destroy(circleTexture);
        }
    }
}