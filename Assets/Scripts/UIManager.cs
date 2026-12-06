using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RioLimpio
{
    [System.Serializable]
    public class LeaderboardEntry
    {
        public string name;
        public int score;

        public LeaderboardEntry(string n, int s)
        {
            name = n;
            score = s;
        }
    }

    [System.Serializable]
    public class LeaderboardData
    {
        public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
    }

    public class UIManager : MonoBehaviour
    {
        [Header("Top Left HUD - Cleaning Progress")]
        public Image progressBarFill;
        public Text progressPercentText;
        public Text wasteCounterText;

        [Header("Top Right HUD - Ecosystem Lives & Score")]
        public Image[] fishLifeIcons;
        public Text livesCountText;
        public Text levelStatusText;

        [Header("Background & River States")]
        public Image stationBackgroundImage;
        public Sprite riverPollutedSprite;
        public Sprite riverRecoveringSprite;
        public Sprite riverCleanSprite;

        [Header("Guardian Character")]
        public Image guardianCharacterImage;
        public Sprite guardianIdleSprite;
        public Sprite guardianHappySprite;
        public Sprite guardianEmpathySprite;

        [Header("Feedback Speech Bubble")]
        public GameObject feedbackBubbleObject;
        public Text feedbackBubbleText;

        [Header("Audio Accessibility Control (WCAG 1.4.2)")]
        public Button muteToggleButton;
        public Text muteButtonLabel;

        [Header("Start Game Instructions Panel")]
        public GameObject startMissionPanel;
        public Text startMissionTitleText;
        public Text startMissionBodyText;
        public Button startMissionButton;

        [Header("End Game Impact Panel")]
        public GameObject endGamePanel;
        public Text endGameTitleText;
        public Text endGameImpactSummaryText;

        // Runtime-generated accessible controls for mouse/touch/WebGL navigation
        private InputField startNameInputField;
        private Outline startNameInputBorder;
        private Button startModeToggleButton;
        private Text startModeToggleLabel;
        private Button endRestartButton;
        private Button endSwitchModeButton;
        private Text endSwitchModeLabel;
        private Button endMenuButton;
        private Button hudMenuButton;

        public bool HasStartNameInputField => startNameInputField != null;

        private Coroutine feedbackCoroutine;
        private Coroutine guardianPoseCoroutine;
        private Coroutine endGameCoroutine;
        private Canvas cachedCanvas;

        private void Awake()
        {
            cachedCanvas = GetComponentInParent<Canvas>();
            if (cachedCanvas == null)
            {
                cachedCanvas = FindFirstObjectByType<Canvas>();
            }

            CreateAccessibleNavigationButtons();

            if (startMissionButton != null)
            {
                startMissionButton.onClick.AddListener(OnStartMissionButtonClicked);
            }

            if (muteToggleButton != null)
            {
                muteToggleButton.onClick.AddListener(OnMuteButtonClicked);
            }
        }

        // Clones existing themed UI buttons so mouse-only and WebGL players never rely solely on keyboard shortcuts
        private void CreateAccessibleNavigationButtons()
        {
            // 1. Start Screen: Visible clickable InputField for player name + clickable mode switch button
            if (startMissionPanel != null && startMissionButton != null)
            {
                CreateStartNameInputField();

                RectTransform startBtnRect = startMissionButton.GetComponent<RectTransform>();
                if (startBtnRect != null)
                {
                    startBtnRect.anchoredPosition = new Vector2(175f, -202f);
                    startBtnRect.sizeDelta = new Vector2(310f, 58f);
                }

                startModeToggleButton = CreateClonedButton(
                    startMissionButton,
                    startMissionPanel.transform,
                    "StartModeToggleButton",
                    new Vector2(-175f, -202f),
                    new Vector2(310f, 58f),
                    "⚡ CAMBIAR A MODO RETO",
                    16,
                    new Color(0.95f, 0.98f, 1f, 1f),
                    out startModeToggleLabel,
                    OnStartModeToggleButtonClicked
                );
            }

            // 2. End Game Panel: Reposition summary text upward and add Repeat / Switch Mode / Main Menu buttons
            if (endGamePanel != null && startMissionButton != null)
            {
                if (endGameImpactSummaryText != null)
                {
                    RectTransform summaryRect = endGameImpactSummaryText.GetComponent<RectTransform>();
                    if (summaryRect != null)
                    {
                        summaryRect.anchoredPosition = new Vector2(0f, 16f);
                        summaryRect.sizeDelta = new Vector2(700f, 345f);
                    }
                    endGameImpactSummaryText.fontSize = 16;
                }

                Text unusedLabel;
                endRestartButton = CreateClonedButton(
                    startMissionButton,
                    endGamePanel.transform,
                    "EndRestartButton",
                    new Vector2(-230f, -202f),
                    new Vector2(205f, 50f),
                    "↻ REPETIR [R]",
                    15,
                    new Color(0.85f, 1f, 0.85f, 1f),
                    out unusedLabel,
                    OnEndRestartButtonClicked
                );

                endSwitchModeButton = CreateClonedButton(
                    startMissionButton,
                    endGamePanel.transform,
                    "EndSwitchModeButton",
                    new Vector2(0f, -202f),
                    new Vector2(225f, 50f),
                    "⚡ MODO RETO",
                    15,
                    new Color(1f, 0.94f, 0.72f, 1f),
                    out endSwitchModeLabel,
                    OnEndSwitchModeButtonClicked
                );

                endMenuButton = CreateClonedButton(
                    startMissionButton,
                    endGamePanel.transform,
                    "EndMenuButton",
                    new Vector2(230f, -202f),
                    new Vector2(205f, 50f),
                    "🏠 MENÚ [ESC]",
                    15,
                    new Color(0.92f, 0.96f, 1f, 1f),
                    out unusedLabel,
                    OnReturnToMenuButtonClicked
                );
            }

            // 3. HUD Top-Right: Clear text-labeled Mute toggle and Main Menu button (WCAG 2.2 visible labels)
            if (muteToggleButton != null && muteToggleButton.transform.parent != null)
            {
                RectTransform muteRect = muteToggleButton.GetComponent<RectTransform>();
                if (muteRect != null)
                {
                    muteRect.anchoredPosition = new Vector2(546f, 205f);
                    muteRect.sizeDelta = new Vector2(118f, 36f);
                }
                if (muteButtonLabel != null)
                {
                    muteButtonLabel.fontSize = 13;
                    RectTransform muteLblRect = muteButtonLabel.GetComponent<RectTransform>();
                    if (muteLblRect != null)
                    {
                        muteLblRect.sizeDelta = new Vector2(108f, 30f);
                    }
                }

                Text unusedMenuLabel;
                hudMenuButton = CreateClonedButton(
                    muteToggleButton,
                    muteToggleButton.transform.parent,
                    "HudMenuButton",
                    new Vector2(420f, 205f),
                    new Vector2(118f, 36f),
                    "MENÚ [ESC]",
                    13,
                    new Color(0.95f, 0.95f, 1f, 1f),
                    out unusedMenuLabel,
                    OnReturnToMenuButtonClicked
                );

                if (hudMenuButton != null)
                {
                    hudMenuButton.gameObject.SetActive(false);
                }
            }
        }

        private Button CreateClonedButton(
            Button template,
            Transform parent,
            string objectName,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            string initialText,
            int fontSize,
            Color textColor,
            out Text labelText,
            UnityEngine.Events.UnityAction clickHandler)
        {
            labelText = null;
            if (template == null || parent == null) return null;

            GameObject cloneObj = Instantiate(template.gameObject, parent);
            cloneObj.name = objectName;

            RectTransform rect = cloneObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchoredPosition = anchoredPos;
                rect.sizeDelta = sizeDelta;
            }

            Button btn = cloneObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick = new Button.ButtonClickedEvent();
                Navigation nav = btn.navigation;
                nav.mode = Navigation.Mode.None;
                btn.navigation = nav;
                if (clickHandler != null)
                {
                    btn.onClick.AddListener(clickHandler);
                }
            }

            labelText = cloneObj.GetComponentInChildren<Text>();
            if (labelText != null)
            {
                labelText.text = initialText;
                labelText.fontSize = fontSize;
                labelText.color = textColor;
                RectTransform lblRect = labelText.GetComponent<RectTransform>();
                if (lblRect != null)
                {
                    lblRect.sizeDelta = new Vector2(sizeDelta.x - 16f, sizeDelta.y - 8f);
                }
            }

            return btn;
        }

        // Creates a visible, clickable text input field on the Start screen (added from real-player playtesting feedback)
        private void CreateStartNameInputField()
        {
            if (startMissionPanel == null) return;

            Font uiFont = startMissionBodyText != null && startMissionBodyText.font != null
                ? startMissionBodyText.font
                : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Shift start body text slightly downward so the input box sits cleanly above the mode instructions
            if (startMissionBodyText != null)
            {
                RectTransform bodyRect = startMissionBodyText.GetComponent<RectTransform>();
                if (bodyRect != null)
                {
                    bodyRect.anchoredPosition = new Vector2(0f, -24f);
                    bodyRect.sizeDelta = new Vector2(720f, 285f);
                }
                startMissionBodyText.fontSize = 15;
            }

            // Label to the left of the input field
            GameObject labelObj = new GameObject("StartNameLabel");
            labelObj.transform.SetParent(startMissionPanel.transform, false);
            RectTransform labelRect = labelObj.AddComponent<RectTransform>();
            labelRect.anchoredPosition = new Vector2(-215f, 154f);
            labelRect.sizeDelta = new Vector2(140f, 38f);
            Text labelTxt = labelObj.AddComponent<Text>();
            labelTxt.font = uiFont;
            labelTxt.text = "TU NOMBRE:";
            labelTxt.fontSize = 16;
            labelTxt.fontStyle = FontStyle.Bold;
            labelTxt.alignment = TextAnchor.MiddleRight;
            labelTxt.color = new Color(1f, 0.88f, 0.40f, 1f);
            labelTxt.raycastTarget = false;
            Outline labelOutline = labelObj.AddComponent<Outline>();
            labelOutline.effectColor = new Color(0.05f, 0.05f, 0.05f, 0.95f);
            labelOutline.effectDistance = new Vector2(1.5f, -1.5f);

            // Visible bordered InputField container
            GameObject fieldObj = new GameObject("StartNameInputField");
            fieldObj.transform.SetParent(startMissionPanel.transform, false);
            RectTransform fieldRect = fieldObj.AddComponent<RectTransform>();
            fieldRect.anchoredPosition = new Vector2(68f, 154f);
            fieldRect.sizeDelta = new Vector2(400f, 42f);

            Image bgImage = fieldObj.AddComponent<Image>();
            bgImage.color = new Color(0.06f, 0.12f, 0.21f, 0.98f);
            bgImage.raycastTarget = true;

            startNameInputBorder = fieldObj.AddComponent<Outline>();
            startNameInputBorder.effectColor = new Color(0.95f, 0.80f, 0.32f, 1f);
            startNameInputBorder.effectDistance = new Vector2(2f, -2f);

            // Placeholder child text
            GameObject phObj = new GameObject("Placeholder");
            phObj.transform.SetParent(fieldObj.transform, false);
            RectTransform phRect = phObj.AddComponent<RectTransform>();
            phRect.anchorMin = Vector2.zero;
            phRect.anchorMax = Vector2.one;
            phRect.offsetMin = new Vector2(14f, 4f);
            phRect.offsetMax = new Vector2(-14f, -4f);
            Text phTxt = phObj.AddComponent<Text>();
            phTxt.font = uiFont;
            phTxt.text = "Haz clic o escribe tu nombre aquí...";
            phTxt.fontSize = 15;
            phTxt.fontStyle = FontStyle.Italic;
            phTxt.alignment = TextAnchor.MiddleLeft;
            phTxt.color = new Color(0.78f, 0.86f, 0.94f, 0.72f);
            phTxt.raycastTarget = false;

            // Editable child text (supportRichText must be false for Unity InputField)
            GameObject txtObj = new GameObject("Text");
            txtObj.transform.SetParent(fieldObj.transform, false);
            RectTransform txtRect = txtObj.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = new Vector2(14f, 4f);
            txtRect.offsetMax = new Vector2(-14f, -4f);
            Text inputTxt = txtObj.AddComponent<Text>();
            inputTxt.font = uiFont;
            inputTxt.text = "";
            inputTxt.fontSize = 18;
            inputTxt.fontStyle = FontStyle.Bold;
            inputTxt.alignment = TextAnchor.MiddleLeft;
            inputTxt.color = Color.white;
            inputTxt.supportRichText = false;
            inputTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            inputTxt.raycastTarget = false;

            startNameInputField = fieldObj.AddComponent<InputField>();
            startNameInputField.targetGraphic = bgImage;
            startNameInputField.textComponent = inputTxt;
            startNameInputField.placeholder = phTxt;
            startNameInputField.characterLimit = 14;
            startNameInputField.lineType = InputField.LineType.SingleLine;
            startNameInputField.caretWidth = 3;
            startNameInputField.customCaretColor = true;
            startNameInputField.caretColor = new Color(1f, 0.88f, 0.35f, 1f);
            startNameInputField.selectionColor = new Color(0.22f, 0.55f, 0.85f, 0.45f);

            Navigation nav = startNameInputField.navigation;
            nav.mode = Navigation.Mode.None;
            startNameInputField.navigation = nav;

            startNameInputField.onValidateInput += ValidatePlayerNameChar;
            startNameInputField.onValueChanged.AddListener(OnStartNameInputChanged);
        }

        private char ValidatePlayerNameChar(string text, int charIndex, char addedChar)
        {
            if (char.IsLetterOrDigit(addedChar) || addedChar == ' ' || addedChar == '.')
            {
                return char.ToUpper(addedChar);
            }
            return '\0';
        }

        private void OnStartNameInputChanged(string newValue)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetPlayerNameFromInputField(newValue);
            }
        }

        public void FocusStartNameInput()
        {
            if (startNameInputField != null && gameObject.activeInHierarchy)
            {
                StartCoroutine(FocusStartNameInputRoutine());
            }
        }

        private IEnumerator FocusStartNameInputRoutine()
        {
            yield return null;
            if (startNameInputField != null && startMissionPanel != null && startMissionPanel.activeInHierarchy)
            {
                startNameInputField.Select();
                startNameInputField.ActivateInputField();
                startNameInputField.MoveTextEnd(false);
            }
        }

        private void OnStartModeToggleButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ToggleGameModeFromStartScreen();
            }
        }

        private void OnEndRestartButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartNewGame();
            }
        }

        private void OnEndSwitchModeButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ToggleGameModeAndRestart();
            }
        }

        private void OnReturnToMenuButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToStartScreen();
            }
        }

        private void Start()
        {
            if (AudioManager.Instance != null)
            {
                RefreshMuteButtonVisual(AudioManager.Instance.isMuted);
            }
        }

        private void OnStartMissionButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStartMissionConfirmed();
            }
        }

        // Toggles audio mute independently for accessibility (WCAG 2.2 Criterion 1.4.2)
        public void OnMuteButtonClicked()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ToggleMute();
                RefreshMuteButtonVisual(AudioManager.Instance.isMuted);
            }
        }

        // Updates visual state of the mute button so feedback is not color-only
        public void RefreshMuteButtonVisual(bool isMuted)
        {
            if (muteButtonLabel != null)
            {
                muteButtonLabel.text = isMuted ? "MUDO [M]" : "AUDIO [M]";
                muteButtonLabel.color = isMuted
                    ? new Color(1f, 0.45f, 0.45f, 1f)
                    : new Color(0.75f, 1f, 0.78f, 1f);
            }
        }

        // Spawns an animated floating score popup VFX using WastePopupVFX component
        public void ShowFloatingScoreVFX(string message, bool isPositive, Vector2 startAnchoredPosition)
        {
            if (cachedCanvas == null)
            {
                cachedCanvas = FindFirstObjectByType<Canvas>();
            }
            if (cachedCanvas == null) return;

            GameObject popupObj = new GameObject("FloatingScoreVFX");
            popupObj.transform.SetParent(cachedCanvas.transform, false);

            RectTransform rect = popupObj.AddComponent<RectTransform>();
            rect.anchoredPosition = startAnchoredPosition;
            rect.sizeDelta = new Vector2(280f, 60f);

            Text txt = popupObj.AddComponent<Text>();
            txt.font = levelStatusText != null
                ? levelStatusText.font
                : (wasteCounterText != null ? wasteCounterText.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            txt.fontSize = 26;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.raycastTarget = false;

            Color highContrastColor = isPositive
                ? new Color(1f, 0.9f, 0.25f, 1f)
                : new Color(1f, 0.28f, 0.22f, 1f);

            Outline outline = popupObj.AddComponent<Outline>();
            outline.effectColor = new Color(0.05f, 0.05f, 0.05f, 0.95f);
            outline.effectDistance = new Vector2(2f, -2f);

            CanvasGroup group = popupObj.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;

            WastePopupVFX popupVfx = popupObj.AddComponent<WastePopupVFX>();
            popupVfx.ShowLegacyPopup(txt, group, message, highContrastColor, startAnchoredPosition);
        }

        // Displays the starting mission intro and instructions modal
        public void ShowStartMissionPanel(string playerName, bool isTimeAttackMode = false, bool showNameError = false)
        {
            StopAllCoroutines();
            if (feedbackBubbleObject != null)
            {
                feedbackBubbleObject.SetActive(false);
            }
            if (hudMenuButton != null)
            {
                hudMenuButton.gameObject.SetActive(false);
            }
            if (startMissionPanel != null)
            {
                startMissionPanel.SetActive(true);
            }
            RefreshStartMissionPanel(playerName, isTimeAttackMode, showNameError);
            FocusStartNameInput();
        }

        // Hides start mission panel
        public void HideStartMissionPanel()
        {
            if (startMissionPanel != null)
            {
                startMissionPanel.SetActive(false);
            }
            if (hudMenuButton != null)
            {
                hudMenuButton.gameObject.SetActive(true);
            }
        }

        // Hides end game panel and restores HUD menu control for a new session
        public void HideEndGamePanel()
        {
            if (endGameCoroutine != null)
            {
                StopCoroutine(endGameCoroutine);
                endGameCoroutine = null;
            }
            if (endGamePanel != null)
            {
                endGamePanel.SetActive(false);
            }
            if (hudMenuButton != null)
            {
                hudMenuButton.gameObject.SetActive(true);
            }
        }

        // Live text refresh for the start mission panel
        public void RefreshStartMissionPanel(string playerName, bool isTimeAttackMode = false, bool showNameError = false)
        {
            if (startMissionTitleText != null)
            {
                startMissionTitleText.text = "🏆 RÍO LIMPIO: MISIÓN RECICLAJE 🏆";
            }

            if (startModeToggleLabel != null)
            {
                startModeToggleLabel.text = isTimeAttackMode
                    ? "🌱 CAMBIAR A MODO LIBRE"
                    : "⚡ CAMBIAR A MODO RETO";
            }

            if (startNameInputField != null)
            {
                string safeName = playerName ?? "";
                if (startNameInputField.text != safeName)
                {
                    startNameInputField.SetTextWithoutNotify(safeName);
                }
            }

            if (startNameInputBorder != null)
            {
                if (showNameError)
                {
                    startNameInputBorder.effectColor = new Color(1f, 0.32f, 0.32f, 1f);
                }
                else if (!string.IsNullOrWhiteSpace(playerName))
                {
                    startNameInputBorder.effectColor = new Color(0.42f, 1f, 0.55f, 1f);
                }
                else
                {
                    startNameInputBorder.effectColor = new Color(0.95f, 0.80f, 0.32f, 1f);
                }
            }

            if (startMissionBodyText != null)
            {
                string modeDisplay = isTimeAttackMode
                    ? "<color=#FFAA33>⚡ Modo Reto (Contrarreloj)</color>"
                    : "<color=#55FF77>🌱 Modo Libre (Sin tiempo)</color>";

                string modeDescription = isTimeAttackMode
                    ? "<color=#FFD280>\"Pon a prueba tus conocimientos contra el reloj: ¡gana bonos de velocidad, encadena rachas multiplicadoras y compite por el récord en el Hall of Fame!\"</color>"
                    : "<color=#99FFB3>\"Aprende la clasificación ambiental a tu propio ritmo: sin límite de tiempo, sin pérdida de vidas y con explicaciones de la guardiana para cada residuo.\"</color>";

                string promptLine = showNameError
                    ? "<color=#FF5555>⚠ ¡OBLIGATORIO: ESCRIBE TU NOMBRE ARRIBA PARA COMENZAR! ⚠</color>"
                    : "Usa los botones de abajo o [TAB] para cambiar modo y [ENTER] para empezar";

                startMissionBodyText.text =
                    $"MODO: {modeDisplay}  <color=#CCCCCC>[Botón o tecla TAB]</color>\n" +
                    $"{modeDescription}\n\n" +
                    $"────────────────────────────────────────\n" +
                    $"CÓDIGO DE COLORES (RESOLUCIÓN 2184 DE 2019):\n" +
                    $"  [1] BLANCA: Aprovechables (botellas limpias, cartón seco, papel, Tetra Pak, latas)\n" +
                    $"  [2] VERDE:  Orgánicos (cáscaras de fruta, té, comida cruda, poda)\n" +
                    $"  [3] NEGRA:  No aprovechables (servilletas, cajas con grasa, vasos encerados, recibos)\n" +
                    $"  [4] ROJA:   Peligrosos y especiales (pilas, medicamentos, bombillos, RAEE, aerosoles)\n" +
                    $"────────────────────────────────────────\n" +
                    $"CONTROLES: Arrastra, clic en caneca o teclas [1]-[4]  |  [M] Audio  |  [ESC] Menú\n\n" +
                    $"{promptLine}";
            }
        }

        private static Sprite runtimeSolidFillSprite;

        // Ensures the progress bar Image has a valid sprite so Unity's Image.Type.Filled renders fillAmount accurately.
        private void EnsureProgressBarFillSetup()
        {
            if (progressBarFill == null) return;

            if (progressBarFill.sprite == null)
            {
                if (runtimeSolidFillSprite == null)
                {
                    Texture2D tex = Texture2D.whiteTexture;
                    runtimeSolidFillSprite = Sprite.Create(
                        tex,
                        new Rect(0f, 0f, tex.width, tex.height),
                        new Vector2(0.5f, 0.5f)
                    );
                }

                progressBarFill.sprite = runtimeSolidFillSprite;
            }

            progressBarFill.type = Image.Type.Filled;
            progressBarFill.fillMethod = Image.FillMethod.Horizontal;
            progressBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            progressBarFill.preserveAspect = false;
        }

        // Updates progress HUD
        public void UpdateProgressHUD(int classifiedCount, int targetTotal)
        {
            float ratio = targetTotal > 0 ? Mathf.Clamp01((float)classifiedCount / targetTotal) : 0f;
            int percentage = Mathf.RoundToInt(ratio * 100f);

            if (progressBarFill != null)
            {
                EnsureProgressBarFillSetup();
                progressBarFill.fillAmount = ratio;
            }

            if (progressPercentText != null)
            {
                progressPercentText.text = percentage + "%";
            }

            if (wasteCounterText != null)
            {
                wasteCounterText.text = classifiedCount + " / " + targetTotal;
            }

            UpdateRiverVisualState(ratio);
        }

        // Updates arcade score and combo streak in the top right board
        public void UpdateScoreHUD(int currentScore, int currentStreak)
        {
            if (levelStatusText != null)
            {
                string streakTag = currentStreak > 1 ? $"  |  🔥 x{currentStreak}" : "";
                levelStatusText.text = $"PUNTAJE: {currentScore:N0} pts{streakTag}";
                levelStatusText.color = currentStreak >= 3 ? new Color(1f, 0.88f, 0.2f, 1f) : new Color(1f, 1f, 1f, 1f);
            }
        }

        // Updates ecosystem fish lives
        public void UpdateLivesHUD(int remainingLives, Sprite activeFishSprite, Sprite lostFishSprite)
        {
            if (livesCountText != null)
            {
                livesCountText.text = remainingLives.ToString();
            }

            if (fishLifeIcons != null)
            {
                for (int i = 0; i < fishLifeIcons.Length; i++)
                {
                    if (fishLifeIcons[i] != null)
                    {
                        if (i < remainingLives)
                        {
                            if (activeFishSprite != null)
                            {
                                fishLifeIcons[i].sprite = activeFishSprite;
                            }
                            fishLifeIcons[i].color = Color.white;
                        }
                        else
                        {
                            if (lostFishSprite != null)
                            {
                                fishLifeIcons[i].sprite = lostFishSprite;
                            }
                            fishLifeIcons[i].color = new Color(1f, 1f, 1f, 0.28f);
                        }
                    }
                }
            }
        }

        // Updates river background sprite
        public void UpdateRiverVisualState(float normalizedProgress)
        {
            if (stationBackgroundImage == null) return;

            if (normalizedProgress >= 1.0f)
            {
                if (riverCleanSprite != null)
                {
                    stationBackgroundImage.sprite = riverCleanSprite;
                    stationBackgroundImage.color = Color.white;
                }
                else
                {
                    stationBackgroundImage.color = new Color(0.18f, 0.55f, 0.78f, 1f);
                }
            }
            else if (normalizedProgress >= 0.5f)
            {
                if (riverRecoveringSprite != null)
                {
                    stationBackgroundImage.sprite = riverRecoveringSprite;
                    stationBackgroundImage.color = Color.white;
                }
                else
                {
                    stationBackgroundImage.color = new Color(0.24f, 0.48f, 0.46f, 1f);
                }
            }
            else
            {
                if (riverPollutedSprite != null)
                {
                    stationBackgroundImage.sprite = riverPollutedSprite;
                    stationBackgroundImage.color = Color.white;
                }
                else
                {
                    stationBackgroundImage.color = new Color(0.32f, 0.28f, 0.24f, 1f);
                }
            }
        }

        // Displays feedback speech bubble
        public void ShowFeedbackBubble(string message, bool isPositive, float displaySeconds = 2.4f)
        {
            if (feedbackBubbleObject == null || feedbackBubbleText == null) return;

            if (feedbackCoroutine != null)
            {
                StopCoroutine(feedbackCoroutine);
            }

            feedbackCoroutine = StartCoroutine(DisplayBubbleRoutine(message, isPositive, displaySeconds));
        }

        private IEnumerator DisplayBubbleRoutine(string message, bool isPositive, float duration)
        {
            feedbackBubbleObject.SetActive(true);
            feedbackBubbleText.text = message;

            if (isPositive)
            {
                feedbackBubbleText.color = new Color(0.08f, 0.42f, 0.15f, 1f);
            }
            else
            {
                feedbackBubbleText.color = new Color(0.65f, 0.12f, 0.08f, 1f);
            }

            yield return new WaitForSeconds(duration);
            feedbackBubbleObject.SetActive(false);
        }

        // Sets guardian reaction
        public void SetGuardianReaction(bool isSuccess)
        {
            if (guardianCharacterImage == null) return;

            if (guardianPoseCoroutine != null)
            {
                StopCoroutine(guardianPoseCoroutine);
            }

            guardianPoseCoroutine = StartCoroutine(GuardianReactionRoutine(isSuccess));
        }

        private IEnumerator GuardianReactionRoutine(bool isSuccess)
        {
            if (isSuccess && guardianHappySprite != null)
            {
                guardianCharacterImage.sprite = guardianHappySprite;
            }
            else if (!isSuccess && guardianEmpathySprite != null)
            {
                guardianCharacterImage.sprite = guardianEmpathySprite;
            }

            yield return new WaitForSeconds(1.5f);

            if (guardianIdleSprite != null)
            {
                guardianCharacterImage.sprite = guardianIdleSprite;
            }
        }

        // Shows arcade leaderboard and summary
        public void ShowEndGameSummary(
            bool victory,
            int totalClassified,
            int finalScore,
            int rankPosition,
            string rankGrade,
            string rankTitle,
            List<LeaderboardEntry> topEntries,
            string currentPlayerName,
            bool isEditingName,
            int plasticCount,
            int organicCount,
            bool isTimeAttackMode = false)
        {
            if (endGamePanel == null) return;

            if (endGameCoroutine != null)
            {
                StopCoroutine(endGameCoroutine);
            }

            endGameCoroutine = StartCoroutine(EndGameSequenceRoutine(
                victory, totalClassified, finalScore, rankPosition, rankGrade, rankTitle, topEntries, currentPlayerName, isEditingName, plasticCount, organicCount, isTimeAttackMode));
        }

        private IEnumerator EndGameSequenceRoutine(
            bool victory,
            int totalClassified,
            int finalScore,
            int rankPosition,
            string rankGrade,
            string rankTitle,
            List<LeaderboardEntry> topEntries,
            string currentPlayerName,
            bool isEditingName,
            int plasticCount,
            int organicCount,
            bool isTimeAttackMode)
        {
            if (victory)
            {
                UpdateRiverVisualState(1.0f);
                string victoryMsg = isTimeAttackMode
                    ? $"🎉 ¡MISIÓN CUMPLIDA! Puntaje final: {finalScore:N0} pts 💧🐟"
                    : $"🎉 ¡MISIÓN EDUCATIVA COMPLETADA! Has limpiado el río 💧🐟";
                ShowFeedbackBubble(victoryMsg, true, 4.0f);
                yield return new WaitForSeconds(2.6f);
            }
            else
            {
                ShowFeedbackBubble("💧 ¡SE AGOTARON LAS VIDAS DEL RÍO! Revisa tus resultados y vuelve a intentarlo.", false, 3.0f);
                yield return new WaitForSeconds(1.8f);
            }

            if (hudMenuButton != null)
            {
                hudMenuButton.gameObject.SetActive(false);
            }

            endGamePanel.SetActive(true);
            RefreshEndGamePanelText(
                victory, totalClassified, finalScore, rankPosition, rankGrade, rankTitle, topEntries, currentPlayerName, isEditingName, plasticCount, organicCount, isTimeAttackMode);
        }

        // Live refresh of end game text (used when player is typing their name)
        public void RefreshEndGamePanelText(
            bool victory,
            int totalClassified,
            int finalScore,
            int rankPosition,
            string rankGrade,
            string rankTitle,
            List<LeaderboardEntry> topEntries,
            string currentPlayerName,
            bool isEditingName,
            int plasticCount,
            int organicCount,
            bool isTimeAttackMode = false)
        {
            if (endSwitchModeLabel != null)
            {
                endSwitchModeLabel.text = isTimeAttackMode
                    ? "🌱 MODO LIBRE"
                    : "⚡ MODO RETO";
            }

            if (endGameTitleText != null)
            {
                if (!isTimeAttackMode)
                {
                    endGameTitleText.text = "🌿 ¡MISIÓN DE APRENDIZAJE COMPLETADA! 🌿";
                }
                else if (victory && rankPosition == 1 && finalScore > 0)
                {
                    endGameTitleText.text = "🏆 ¡NUEVO RÉCORD #1 DE LA ESTACIÓN! 🏆";
                }
                else
                {
                    endGameTitleText.text = victory ? "¡RÍO ANDINO 100% RECUPERADO! 🐟" : "💧 ¡INTÉNTALO DE NUEVO, GUARDIÁN!";
                }
            }

            if (endGameImpactSummaryText != null)
            {
                int liters = totalClassified * 120;

                if (!isTimeAttackMode)
                {
                    // Educational Mode: clean learning certificate without competitive Hall of Fame
                    endGameImpactSummaryText.text =
                        $"¡FELICITACIONES, {currentPlayerName.ToUpper()}!\n\n" +
                        $"Has clasificado con éxito los {totalClassified} residuos bajo la Resolución 2184 de 2019:\n\n" +
                        $"  • [1] BLANCA: Plásticos limpios, cartón seco, papel, Tetra Pak y latas.\n" +
                        $"  • [2] VERDE:  Cáscaras de frutas, té, comida cruda y restos de poda.\n" +
                        $"  • [3] NEGRA:  Servilletas sucias, cajas con grasa, recibos y vasos encerados.\n" +
                        $"  • [4] ROJA:   Peligrosos y especiales (pilas, bombillos, medicamentos, RAEE, aerosoles).\n\n" +
                        $"────────────────────────────────────────\n" +
                        $"💧 Impacto ecológico: Has protegido ~{liters:N0} litros de agua en el río.";
                }
                else
                {
                    // Reto Arcade Mode: full competitive Hall of Fame
                    int targetTotal = GameManager.Instance != null ? GameManager.Instance.totalWasteTarget : 20;
                    string lbStr = "";
                    for (int i = 0; i < topEntries.Count && i < 3; i++)
                    {
                        string medal = i == 0 ? "🥇" : (i == 1 ? "🥈" : "🥉");
                        bool isThisSession = ((i + 1) == rankPosition);
                        string youTag = isThisSession ? " ★ (Esta partida)" : "";
                        string entryLabel = $"{topEntries[i].name}{youTag}";
                        lbStr += $"  #{i + 1}  {entryLabel,-28}  —  {topEntries[i].score:N0} pts  {medal}\n";
                    }

                    string namePrompt = isEditingName
                        ? $"▶ EDITANDO NOMBRE: [ {currentPlayerName}_ ]  (Escribe y presiona ENTER)\n"
                        : $"JUGADOR: [ {currentPlayerName} ]  (Presiona [N] para editar nombre)\n";

                    string statusBanner = victory
                        ? $"✅ ¡VICTORIA! Clasificaste todos los residuos ({totalClassified} de {targetTotal})\n"
                        : $"⚠ DERROTA: Se agotaron las 3 vidas del ecosistema ({totalClassified} de {targetTotal} residuos)\n";

                    endGameImpactSummaryText.text =
                        statusBanner +
                        $"⭐ PUNTAJE FINAL: {finalScore:N0} pts (Puesto #{rankPosition})  |  {rankGrade} - {rankTitle}\n" +
                        $"────────────────────────────────────────\n" +
                        $"     TABLA DE MEJORES PUNTAJES (HALL OF FAME)\n" +
                        $"────────────────────────────────────────\n" +
                        lbStr +
                        $"────────────────────────────────────────\n" +
                        namePrompt +
                        $"💧 Agua protegida en esta misión: ~{liters:N0} L";
                }
            }
        }
    }
}
