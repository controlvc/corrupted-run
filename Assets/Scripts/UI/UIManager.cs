using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CorruptedRun
{
    /// <summary>
    /// Інтерфейс гри. Кожен екран - окрема панель Canvas (рис. 2.13 архітектурного проєкту).
    /// Координати взято з ескізів 1280 x 720: x, y - лівий верхній кут елемента.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private static readonly Color Cyan = new Color32(0, 230, 255, 255);
        private static readonly Color Magenta = new Color32(255, 60, 200, 255);
        private static readonly Color Yellow = new Color32(255, 220, 40, 255);
        private static readonly Color Green = new Color32(60, 255, 130, 255);
        private static readonly Color Red = new Color32(240, 50, 60, 255);
        private static readonly Color Light = new Color32(200, 215, 250, 255);
        private static readonly Color Panel = new Color32(9, 20, 38, 255);
        private static readonly Color Active = new Color32(20, 42, 70, 255);

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

        private Font bold, regular, mono;
        private MainMenu menu;
        private GameObject mainMenuPanel, controlsPanel, recordsPanel, hudPanel, pausePanel, gameOverPanel;
        private Text recordText, scoreText, multiplierText, pixelText, distanceText, pauseSoundText;
        private Text zoneText, recordsText, statScore, statDistance, statMultiplier, statRecord;
        private Slider pixelBar;
        private Image pixelFill, menuHero, menuSoundIcon;
        private float zoneTimer;

        private void Awake()
        {
            bold = Art.LoadFont("DejaVuSans-Bold");
            regular = Art.LoadFont("DejaVuSans");
            mono = Art.LoadFont("DejaVuSansMono-Bold");
            menu = gameObject.AddComponent<MainMenu>();

            Transform canvas = CreateCanvas();
            BuildHud(canvas);
            BuildMainMenu(canvas);
            BuildControls(canvas);
            BuildRecords(canvas);
            BuildPause(canvas);
            BuildGameOver(canvas);
        }

        // ---------- Показ екранів ----------

        private void Show(GameObject panel)
        {
            mainMenuPanel.SetActive(panel == mainMenuPanel);
            controlsPanel.SetActive(false);
            recordsPanel.SetActive(false);
            hudPanel.SetActive(panel == hudPanel || panel == pausePanel);
            pausePanel.SetActive(panel == pausePanel);
            gameOverPanel.SetActive(panel == gameOverPanel);
        }

        public void ShowMainMenu(int record)
        {
            recordText.text = "РЕКОРД: " + record.ToString("D6");
            RefreshSound();
            Show(mainMenuPanel);
        }

        public void ShowControls(bool visible) { controlsPanel.SetActive(visible); }

        public void ShowRecords(bool visible)
        {
            int[] table = SaveSystem.LoadTable();
            string text = "";
            for (int i = 0; i < table.Length; i++)
                text += (i + 1) + ".   " + (table[i] > 0 ? table[i].ToString("D6") : "------") + "\n";
            recordsText.text = text;
            recordsPanel.SetActive(visible);
        }

        public void ShowHUD() { Show(hudPanel); }

        public void ShowPause()
        {
            RefreshSound();
            Show(pausePanel);
        }

        public void ShowGameOver(RunStats s)
        {
            statScore.text = s.Score.ToString("D6");
            statDistance.text = Meters(s.Distance);
            statMultiplier.text = "×" + s.MaxMultiplier;
            statRecord.text = s.Record.ToString("D6") + (s.IsNewRecord ? " ★" : "");
            Show(gameOverPanel);
        }

        public void UpdateHUD(int score, int mult, int pixels, float distance)
        {
            scoreText.text = "SCORE " + score.ToString("D6");
            multiplierText.text = "×" + mult;
            pixelText.text = "ПІКСЕЛІ " + pixels + "/" + Balance.BasePixels;
            distanceText.text = Meters(Mathf.FloorToInt(distance));

            float ratio = (float)pixels / Balance.BasePixels;
            pixelBar.value = ratio;
            pixelFill.color = ratio > Balance.BigThreshold ? Green : ratio >= 0.2f ? Yellow : Red;
        }

        public void ShowZone(string zoneName, Color color)
        {
            zoneText.text = "ЗОНА: " + zoneName;
            zoneText.color = color;
            zoneTimer = 2.2f;
        }

        public void RefreshSound()
        {
            bool muted = GameManager.Instance.Sound.Muted;
            menuSoundIcon.sprite = Art.UI(muted ? "icon_sound_off" : "icon_sound_on");
            pauseSoundText.text = muted ? "ЗВУК: ВИМК." : "ЗВУК: УВІМК.";
        }

        private void Update()
        {
            zoneTimer -= Time.deltaTime;
            zoneText.enabled = zoneTimer > 0f && (zoneTimer < 1.8f || Mathf.Repeat(zoneTimer * 10f, 1f) > 0.5f);
            if (mainMenuPanel.activeSelf)
                menuHero.sprite = Art.UI("hero_menu_" + (int)Mathf.Repeat(Time.unscaledTime * 6f, 4f));
        }

        private static string Meters(int m)
        {
            string s = m.ToString();
            return (s.Length > 3 ? s.Insert(s.Length - 3, " ") : s) + " м";
        }

        // ---------- Побудова панелей ----------

        private void BuildMainMenu(Transform canvas)
        {
            mainMenuPanel = CreateScreen(canvas, "MainMenuPanel");
            Transform t = mainMenuPanel.transform;

            Text magenta = Label(t, "Logo Magenta", "CORRUPTED RUN", bold, 72, Magenta, Center, 140, 60, 1000, 100);
            Text cyan = Label(t, "Logo Cyan", "CORRUPTED RUN", bold, 72, Cyan, Center, 140, 60, 1000, 100);
            Label(t, "Logo", "CORRUPTED RUN", bold, 72, Color.white, Center, 140, 60, 1000, 100);
            mainMenuPanel.AddComponent<LogoGlitch>().Init(cyan.rectTransform, magenta.rectTransform);

            menuHero = Picture(t, "Hero", "hero_menu_0", Center, 130, 290, 416, 288);
            MakeButton(t, "PlayButton", "ГРАТИ", 26, true, Center, 470, 230, 340, 71, menu.PlayGame);
            MakeButton(t, "ControlsButton", "УПРАВЛІННЯ", 26, false, Center, 470, 330, 340, 71, menu.ShowControls);
            MakeButton(t, "RecordsButton", "РЕКОРДИ", 26, false, Center, 470, 430, 340, 71, menu.ShowRecords);
            MakeButton(t, "QuitButton", "ВИХІД", 26, false, Center, 470, 530, 340, 71, menu.QuitGame);
            menuSoundIcon = IconButton(t, "SoundToggle", "icon_sound_on", TopRight, 1180, 30, 70, 62, menu.ToggleSound);
            recordText = Label(t, "RecordText", "", mono, 24, Yellow, BottomRight, 850, 655, 400, 44, TextAnchor.MiddleRight);
        }

        private void BuildControls(Transform canvas)
        {
            controlsPanel = CreateScreen(canvas, "ControlsPanel");
            Transform t = controlsPanel.transform;
            Label(t, "Title", "УПРАВЛІННЯ", bold, 48, Cyan, Center, 240, 30, 800, 80);
            IconText(t, "CloseButton", "X", TopRight, 1170, 30, 70, 64, () => ShowControls(false));

            string[] keys = { "A / ←", "D / →", "W / ↑ / Пробіл", "S / ↓", "Esc" };
            string[] actions = { "Перейти на доріжку ліворуч", "Перейти на доріжку праворуч", "Стрибок", "Підкат", "Пауза" };
            Transform list = Group(t, "KeyList");
            for (int i = 0; i < keys.Length; i++)
            {
                float y = 140 + i * 90;
                RectTransform box = Frame(list, "Key " + (i + 1), Cyan, Panel, 3, Center, 180, y, 300, 66);
                Label(box, "Text", keys[i], bold, 23, Cyan);
                Label(list, "Action " + (i + 1), actions[i], regular, 27, Light, Center, 520, y, 640, 66, TextAnchor.MiddleLeft);
            }
            Label(t, "DemoHint", "Демо: клавіші 1, 2, 3 — великий, середній і малий розмір", regular, 20,
                  new Color(0.55f, 0.65f, 0.85f), Center, 180, 620, 920, 44, TextAnchor.MiddleLeft);
        }

        private void BuildRecords(Transform canvas)
        {
            recordsPanel = CreateScreen(canvas, "RecordsPanel");
            Transform t = recordsPanel.transform;
            Label(t, "Title", "РЕКОРДИ", bold, 48, Cyan, Center, 240, 30, 800, 80);
            IconText(t, "CloseButton", "X", TopRight, 1170, 30, 70, 64, () => ShowRecords(false));
            recordsText = Label(t, "Table", "", mono, 38, Yellow, Center, 340, 170, 600, 420);
            recordsText.lineSpacing = 1.5f;
        }

        private void BuildHud(Transform canvas)
        {
            hudPanel = CreatePanel(canvas, "HUDPanel");
            Transform t = hudPanel.transform;

            RectTransform score = Frame(t, "ScoreBox", Cyan, Panel, 2, TopLeft, 20, 18, 311, 53);
            scoreText = Label(score, "ScoreText", "SCORE 000000", mono, 25, Cyan);
            scoreText.alignment = TextAnchor.MiddleLeft;
            scoreText.rectTransform.offsetMin = new Vector2(12f, 0f);
            RectTransform mult = Frame(t, "MultiplierBox", Magenta, new Color32(42, 9, 38, 255), 2, TopLeft, 345, 18, 111, 53);
            multiplierText = Label(mult, "MultiplierText", "×1", bold, 28, Magenta);

            pixelText = Label(t, "PixelText", "", regular, 18, Light, TopLeft, 20, 82, 311, 30, TextAnchor.MiddleLeft);
            BuildPixelBar(t);
            distanceText = Label(t, "DistanceText", "0 м", bold, 22, Light, TopRight, 900, 18, 270, 53, TextAnchor.MiddleRight);
            IconButton(t, "PauseButton", "icon_pause", TopRight, 1200, 18, 57, 53, () => GameManager.Instance.PauseGame());
            zoneText = Label(t, "ZoneText", "", bold, 30, Cyan, new Vector2(0.5f, 1f), 240, 150, 800, 60);
        }

        private void BuildPixelBar(Transform parent)
        {
            RectTransform box = Frame(parent, "PixelBar", Cyan, Panel, 2, TopLeft, 20, 112, 311, 21);
            RectTransform area = CreateRect(box, "Fill Area");
            Stretch(area, 4f);
            RectTransform fill = CreateRect(area, "Fill");
            Stretch(fill, 0f);
            pixelFill = fill.gameObject.AddComponent<Image>();
            pixelFill.sprite = Art.UI("segment");
            pixelFill.type = Image.Type.Tiled;
            pixelBar = box.gameObject.AddComponent<Slider>();
            pixelBar.transition = Selectable.Transition.None;
            pixelBar.interactable = false;
            pixelBar.fillRect = fill;
            pixelBar.minValue = 0f;
            pixelBar.maxValue = 1f;
            pixelBar.value = 1f;
        }

        private void BuildPause(Transform canvas)
        {
            pausePanel = CreatePanel(canvas, "PausePanel");
            Image dim = pausePanel.AddComponent<Image>(); // затемнення ігрового світу
            dim.color = new Color(0f, 0f, 0f, 0.65f);
            RectTransform box = Frame(pausePanel.transform, "Window", Cyan, Panel, 3, Center, 420, 110, 440, 510);
            Transform t = pausePanel.transform;
            Label(box, "Title", "ПАУЗА", bold, 48, Cyan).rectTransform.offsetMin = new Vector2(0f, 370f);
            MakeButton(t, "ResumeButton", "ПРОДОВЖИТИ", 22, true, Center, 470, 240, 340, 65, () => GameManager.Instance.ResumeGame());
            MakeButton(t, "RestartButton", "ПОЧАТИ ЗАНОВО", 22, false, Center, 470, 330, 340, 65, () => GameManager.Instance.StartRun());
            pauseSoundText = MakeButton(t, "SoundToggle", "ЗВУК: УВІМК.", 22, false, Center, 470, 420, 340, 65, menu.ToggleSound);
            MakeButton(t, "MenuButton", "ГОЛОВНЕ МЕНЮ", 22, false, Center, 470, 510, 340, 65, () => GameManager.Instance.GoToMainMenu());
        }

        private void BuildGameOver(Transform canvas)
        {
            gameOverPanel = CreateScreen(canvas, "GameOverPanel");
            Transform t = gameOverPanel.transform;
            Label(t, "Title", "ДАНІ ПОШКОДЖЕНО", bold, 58, Red, Center, 140, 45, 1000, 90);
            Picture(t, "CrumbledHero", "hero_crumbled", Center, 60, 220, 416, 288);

            Transform stats = Group(t, "StatsGroup");
            statScore = Stat(stats, "РАХУНОК", 0, Cyan);
            statDistance = Stat(stats, "ДИСТАНЦІЯ", 1, Cyan);
            statMultiplier = Stat(stats, "МАКС. МНОЖНИК", 2, Cyan);
            statRecord = Stat(stats, "РЕКОРД", 3, Yellow);

            MakeButton(t, "RetryButton", "ЩЕ РАЗ", 26, true, Center, 470, 520, 300, 75, () => GameManager.Instance.StartRun());
            MakeButton(t, "MenuButton", "ГОЛОВНЕ МЕНЮ", 26, false, Center, 800, 520, 320, 75, () => GameManager.Instance.GoToMainMenu());
        }

        private Text Stat(Transform parent, string title, int row, Color color)
        {
            float y = 170 + row * 65;
            Label(parent, title, title, regular, 28, Light, Center, 480, y, 380, 60, TextAnchor.MiddleLeft);
            return Label(parent, title + " Value", "", mono, 28, color, Center, 800, y, 320, 60, TextAnchor.MiddleRight);
        }

        // ---------- Елементи ----------

        private Transform CreateCanvas()
        {
            GameObject go = new GameObject("Canvas", typeof(RectTransform));
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            go.AddComponent<GraphicRaycaster>();

            if (FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject events = new GameObject("EventSystem");
                events.AddComponent<EventSystem>();
#if CR_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
                events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                events.AddComponent<StandaloneInputModule>();
#endif
            }
            return go.transform;
        }

        private static RectTransform CreateRect(Transform parent, string objectName)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        private static void Stretch(RectTransform rt, float inset)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
        }

        /// <summary>Розміщує елемент за координатами ескізу 1280 x 720 відносно точки прив'язки.</summary>
        private static void Place(RectTransform rt, Vector2 anchor, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x + w * 0.5f - anchor.x * 1280f, 720f - (y + h * 0.5f) - anchor.y * 720f);
        }

        private static GameObject CreatePanel(Transform canvas, string objectName)
        {
            RectTransform rt = CreateRect(canvas, objectName);
            Stretch(rt, 0f);
            return rt.gameObject;
        }

        /// <summary>Група без власного зображення на весь екран.</summary>
        private static Transform Group(Transform parent, string objectName)
        {
            return CreatePanel(parent, objectName).transform;
        }

        /// <summary>Повноекранна панель з фоном "заражених даних".</summary>
        private static GameObject CreateScreen(Transform canvas, string objectName)
        {
            GameObject go = CreatePanel(canvas, objectName);
            Image background = go.AddComponent<Image>();
            background.sprite = Art.UI("menu_bg");
            return go;
        }

        private Text Label(Transform parent, string objectName, string text, Font font, int size, Color color)
        {
            RectTransform rt = CreateRect(parent, objectName);
            Stretch(rt, 0f);
            Text label = rt.gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.color = color;
            label.text = text;
            label.alignment = TextAnchor.MiddleCenter;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        private Text Label(Transform parent, string objectName, string text, Font font, int size, Color color,
                           Vector2 anchor, float x, float y, float w, float h, TextAnchor align = TextAnchor.MiddleCenter)
        {
            Text label = Label(parent, objectName, text, font, size, color);
            Place(label.rectTransform, anchor, x, y, w, h);
            label.alignment = align;
            return label;
        }

        private static Image Picture(Transform parent, string objectName, string sprite, Vector2 anchor, float x, float y, float w, float h)
        {
            RectTransform rt = CreateRect(parent, objectName);
            Place(rt, anchor, x, y, w, h);
            Image image = rt.gameObject.AddComponent<Image>();
            image.sprite = Art.UI(sprite);
            image.raycastTarget = false;
            return image;
        }

        /// <summary>Прямокутник з рамкою; повертає внутрішню частину.</summary>
        private static RectTransform Frame(Transform parent, string objectName, Color border, Color inside, float thickness,
                                           Vector2 anchor, float x, float y, float w, float h)
        {
            RectTransform outer = CreateRect(parent, objectName);
            Place(outer, anchor, x, y, w, h);
            outer.gameObject.AddComponent<Image>().color = border;
            RectTransform inner = CreateRect(outer, "Inside");
            Stretch(inner, thickness);
            inner.gameObject.AddComponent<Image>().color = inside;
            return inner;
        }

        private RectTransform ButtonBox(Transform parent, string objectName, Color border, bool primary, Vector2 anchor,
                                        float x, float y, float w, float h, UnityAction action)
        {
            RectTransform inner = Frame(parent, objectName, border, Color.white, 3, anchor, x, y, w, h);
            Button button = inner.parent.gameObject.AddComponent<Button>();
            button.targetGraphic = inner.GetComponent<Image>();
            ColorBlock colors = button.colors;
            colors.normalColor = primary ? Active : Panel;
            colors.highlightedColor = new Color32(28, 66, 104, 255);
            colors.pressedColor = new Color32(0, 110, 140, 255);
            colors.selectedColor = colors.normalColor;
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                // Знімаємо виділення, щоб "Пробіл" під час забігу не натискав кнопку повторно.
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                GameManager.Instance.Sound.PlaySfx("click");
                action();
            });
            return inner;
        }

        private Text MakeButton(Transform parent, string objectName, string text, int size, bool primary, Vector2 anchor,
                                float x, float y, float w, float h, UnityAction action)
        {
            RectTransform inner = ButtonBox(parent, objectName, Cyan, primary, anchor, x, y, w, h, action);
            return Label(inner, "Text", text, bold, size, Cyan);
        }

        private void IconText(Transform parent, string objectName, string text, Vector2 anchor,
                              float x, float y, float w, float h, UnityAction action)
        {
            RectTransform inner = ButtonBox(parent, objectName, Magenta, false, anchor, x, y, w, h, action);
            Label(inner, "Text", text, bold, 30, Magenta);
        }

        private Image IconButton(Transform parent, string objectName, string icon, Vector2 anchor,
                                 float x, float y, float w, float h, UnityAction action)
        {
            RectTransform inner = ButtonBox(parent, objectName, Cyan, false, anchor, x, y, w, h, action);
            return Picture(inner, "Icon", icon, Center, 640 - 16, 360 - 16, 32, 32);
        }
    }
}
