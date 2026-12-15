using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MonoPath
{
    public partial class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Scene UI References")]
        [SerializeField] private Canvas _canvas;
        [SerializeField] private GameObject _menuPanel;
        [SerializeField] private GameObject _menuCard;
        [SerializeField] private GameObject _hudPanel;
        [SerializeField] private GameObject _losePanel;
        [SerializeField] private GameObject _winPanel;
        [SerializeField] private GameObject _cutsceneHint;
        [SerializeField] private GameObject _toastPanel;

        [Header("Main Menu")]
        [SerializeField] private Button _playBtn;
        [SerializeField] private Button _lvl1Btn;
        [SerializeField] private Text _lvl1StarsText;
        [SerializeField] private Button _lvl2Btn;
        [SerializeField] private Text _lvl2StarsText;
        [SerializeField] private Button _settingsBtn;
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private Button _settingsBackBtn;
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Text _musicVolLabel;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private Text _sfxVolLabel;
        [SerializeField] private Button _colorModeBtn;

        private int _colorModeIndex = 0;
        private static readonly string[] ColorModeNames = { "256 COLORS (RETRO)", "64 COLORS (LOW)", "16 COLORS (CRISP)", "FULL COLOR" };
        private static readonly Vector4[] ColorModeLevels =
        {
            new Vector4(7f, 7f, 4f, 0f),
            new Vector4(4f, 4f, 3f, 0f),
            new Vector4(3f, 3f, 2f, 0f),
            new Vector4(255f, 255f, 255f, 0f)
        };
        private static readonly float[] ColorModeDither = { 0.25f, 0.30f, 0.32f, 0f };
        private static readonly float[] ColorModeGain = { 1.00f, 1.03f, 1.06f, 1.00f };
        private static readonly float[] ColorModeLift = { 0.00f, 0.00f, 0.00f, 0.00f };

        [Header("HUD")]
        [SerializeField] private Text _hudLevelText;
        [SerializeField] private Text _hudStatsText;
        [SerializeField] private Text _hudRelicsText;
        [SerializeField] private Image _progressFill;
        [SerializeField] private Text _progressText;
        [SerializeField] private Text _toastText;
        [SerializeField] private Button _hudRestartBtn;
        [SerializeField] private Button _hudMenuBtn;
        [SerializeField] private Button _hudNextSongBtn;
        [SerializeField] private RectTransform _recordIcon;
        [SerializeField] private Text _musicTitleText;
        [SerializeField] private Text _musicTimeText;
        [SerializeField] private Image[] _invSlotBgs;
        [SerializeField] private Image[] _invSlotIndicators;
        [SerializeField] private Text[] _invSlotTexts;
        [SerializeField] private GameObject _oxygenPanel;
        [SerializeField] private Image _oxygenFill;
        [SerializeField] private Text _oxygenText;

        [Header("Lose Screen")]
        [SerializeField] private Text _loseReasonText;
        [SerializeField] private Text _loseProgressText;
        [SerializeField] private Button _loseRestartBtn;
        [SerializeField] private Button _loseMenuBtn;

        [Header("Win Screen")]
        [SerializeField] private Text _winStarsText;
        [SerializeField] private Text _winStatsText;
        [SerializeField] private Button _nextLevelBtn;
        [SerializeField] private Button _winRestartBtn;
        [SerializeField] private Button _winMenuBtn;

        [Header("Death Overlay")]
        [SerializeField] private Image _deathFlashImg;
        [SerializeField] private Text _hitmarkerText;

        private Font _font;
        private readonly List<RawImage> _rgbStrips = new List<RawImage>();
        private float _toastTimer;
        private float _flashTimer;
        private bool _uiHiddenOnDeath;

        public bool HasHierarchyUI => _canvas != null && _menuPanel != null && _hudPanel != null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitAssets();
            if (_menuPanel == null || _canvas == null)
            {
                BuildHierarchyUI();
            }
            BindUIEvents();
            ApplyRuntimeGlassVisuals();
            _colorModeIndex = PlayerPrefs.GetInt("MonoPath_ColorMode", 0);
            ApplyColorMode();
        }

        private void InitAssets()
        {
            if (_font == null)
            {
                _font = Font.CreateDynamicFontFromOSFont("Tahoma", 16);
                if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Verdana", 16);
                if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }
        }

        public void BuildHierarchyUI()
        {
            InitAssets();
            EnsureEventSystem();

            if (_canvas != null)
            {
                if (Application.isPlaying) Destroy(_canvas.gameObject);
                else DestroyImmediate(_canvas.gameObject);
                _canvas = null;
            }

            var existingCanvas = GameObject.Find("UICanvas");
            if (existingCanvas != null) DestroyImmediate(existingCanvas);

            var cgo = new GameObject("UICanvas");
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;

            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            cgo.AddComponent<GraphicRaycaster>();

            BuildMainMenu(_canvas.transform);
            BuildHUD(_canvas.transform);
            BuildLoseScreen(_canvas.transform);
            BuildWinScreen(_canvas.transform);
            BuildDeathOverlay(_canvas.transform);
            ApplyRuntimeGlassVisuals();
        }

        private void BindUIEvents()
        {
            BindBtn(_playBtn, () => GameManager.Instance.StartLevel(0));
            BindBtn(_lvl1Btn, () => GameManager.Instance.StartLevel(0));
            BindBtn(_lvl2Btn, () => GameManager.Instance.StartLevel(1));
            BindBtn(_settingsBtn, () =>
            {
                if (_menuCard != null) _menuCard.SetActive(false);
                if (_settingsPanel != null) _settingsPanel.SetActive(true);
            });
            BindBtn(_settingsBackBtn, () =>
            {
                if (_settingsPanel != null) _settingsPanel.SetActive(false);
                if (_menuCard != null) _menuCard.SetActive(true);
            });
            BindBtn(_colorModeBtn, CycleColorMode);
            BindBtn(_hudRestartBtn, () => GameManager.Instance.RestartLevel());
            BindBtn(_hudMenuBtn, () => GameManager.Instance.ShowMainMenu());
            BindBtn(_hudNextSongBtn, () => AudioManager.Instance?.NextTrack());
            BindBtn(_loseRestartBtn, () => GameManager.Instance.RestartLevel());
            BindBtn(_loseMenuBtn, () => GameManager.Instance.ShowMainMenu());
            BindBtn(_nextLevelBtn, () => GameManager.Instance.StartNextLevel());
            BindBtn(_winRestartBtn, () => GameManager.Instance.RestartLevel());
            BindBtn(_winMenuBtn, () => GameManager.Instance.ShowMainMenu());

            if (_musicSlider != null)
            {
                _musicSlider.onValueChanged.RemoveAllListeners();
                _musicSlider.onValueChanged.AddListener(val =>
                {
                    AudioManager.Instance?.SetMusicVolume(val);
                    if (_musicVolLabel != null)
                        _musicVolLabel.text = $"{Mathf.RoundToInt(val * 100f)}%";
                });
            }
            if (_sfxSlider != null)
            {
                _sfxSlider.onValueChanged.RemoveAllListeners();
                _sfxSlider.onValueChanged.AddListener(val =>
                {
                    AudioManager.Instance?.SetSfxVolume(val);
                    if (_sfxVolLabel != null)
                        _sfxVolLabel.text = $"{Mathf.RoundToInt(val * 100f)}%";
                });
            }
        }

        private static void BindBtn(Button btn, Action action)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => action?.Invoke());
        }

        private void Update()
        {
            bool isDeadState = (GameManager.Instance != null && GameManager.Instance.State == GameState.Lose)
                || (_losePanel != null && _losePanel.activeInHierarchy);
            if (isDeadState && Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                _uiHiddenOnDeath = !_uiHiddenOnDeath;
                if (_canvas != null) _canvas.enabled = !_uiHiddenOnDeath;
            }

            if (_rgbStrips.Count > 0)
            {
                var uv = new Rect(Time.unscaledTime * 0.25f, 0f, 1f, 1f);
                for (int i = 0; i < _rgbStrips.Count; i++)
                {
                    if (_rgbStrips[i] != null && _rgbStrips[i].gameObject.activeInHierarchy)
                        _rgbStrips[i].uvRect = uv;
                }
            }

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && _toastPanel != null)
                    _toastPanel.SetActive(false);
            }

            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(_flashTimer / 0.45f);
                if (_deathFlashImg != null)
                {
                    _deathFlashImg.color = new Color(0.75f, 0.96f, 1f, p * p * 0.65f);
                    if (p <= 0f) _deathFlashImg.gameObject.SetActive(false);
                }
                if (_hitmarkerText != null)
                {
                    float scale = Mathf.Lerp(1.6f, 0.85f, p);
                    _hitmarkerText.rectTransform.localScale = new Vector3(scale, scale, 1f);
                    _hitmarkerText.color = new Color(1f, 1f, 1f, p);
                    if (p <= 0f) _hitmarkerText.gameObject.SetActive(false);
                }
            }

            if (_hudPanel != null && _hudPanel.activeInHierarchy && AudioManager.Instance != null)
            {
                if (_recordIcon != null && AudioManager.Instance.IsMusicPlaying)
                {
                    _recordIcon.Rotate(0f, 0f, -120f * Time.unscaledDeltaTime);
                }
                if (_musicTitleText != null)
                {
                    string trackName = AudioManager.Instance.CurrentTrackName;
                    _musicTitleText.text = string.IsNullOrEmpty(trackName) ? "NO TRACK" : trackName;
                }
                if (_musicTimeText != null)
                {
                    float cur = AudioManager.Instance.CurrentTrackTime;
                    float len = AudioManager.Instance.CurrentTrackLength;
                    int cm = Mathf.FloorToInt(cur / 60f);
                    int cs = Mathf.FloorToInt(cur % 60f);
                    int lm = Mathf.FloorToInt(len / 60f);
                    int ls = Mathf.FloorToInt(len % 60f);
                    _musicTimeText.text = $"{cm:00}:{cs:00} / {lm:00}:{ls:00}";
                }
            }
        }

        private void CycleColorMode()
        {
            _colorModeIndex = (_colorModeIndex + 1) % ColorModeNames.Length;
            PlayerPrefs.SetInt("MonoPath_ColorMode", _colorModeIndex);
            PlayerPrefs.Save();
            ApplyColorMode();
        }

        private void ApplyColorMode()
        {
            int idx = Mathf.Clamp(_colorModeIndex, 0, ColorModeNames.Length - 1);
            if (_colorModeBtn != null)
            {
                var lbl = _colorModeBtn.GetComponentInChildren<Text>();
                if (lbl != null) lbl.text = ColorModeNames[idx];
            }
            var mat = Resources.Load<Material>("RetroPixelDitherFlare");
            if (mat != null)
            {
                mat.SetVector("_ColorLevels", ColorModeLevels[idx]);
                mat.SetFloat("_DitherStrength", ColorModeDither[idx]);
                mat.SetFloat("_RetroGain", ColorModeGain[idx]);
                mat.SetFloat("_RetroLift", ColorModeLift[idx]);
            }
        }

        public void TriggerDeathFlash()
        {
            if (_hudPanel != null) _hudPanel.SetActive(false);
            if (_oxygenPanel != null) _oxygenPanel.SetActive(false);
            _flashTimer = 0.45f;
            if (_deathFlashImg != null)
            {
                _deathFlashImg.gameObject.SetActive(true);
                _deathFlashImg.color = new Color(0.85f, 0.97f, 1f, 0.65f);
            }
            if (_hitmarkerText != null)
            {
                _hitmarkerText.gameObject.SetActive(true);
                _hitmarkerText.color = Color.white;
            }
        }

        public void ShowMenu(int stars1, int stars2, bool lvl2Unlocked)
        {
            _uiHiddenOnDeath = false;
            if (_canvas != null) _canvas.enabled = true;
            _menuPanel.SetActive(true);
            if (_menuCard != null) _menuCard.SetActive(true);
            if (_settingsPanel != null) _settingsPanel.SetActive(false);
            _hudPanel.SetActive(false);
            if (_oxygenPanel != null) _oxygenPanel.SetActive(false);
            _losePanel.SetActive(false);
            _winPanel.SetActive(false);

            _lvl1StarsText.text = FormatStars(stars1);
            _lvl2Btn.interactable = lvl2Unlocked;
            _lvl2StarsText.text = lvl2Unlocked ? FormatStars(stars2) : "LOCKED (CLEAR STAGE 01)";
            _lvl2StarsText.color = lvl2Unlocked ? AeroAmber : MutedTextCol;

            if (AudioManager.Instance != null)
            {
                if (_musicSlider != null) _musicSlider.value = AudioManager.Instance.MusicVolume;
                if (_musicVolLabel != null) _musicVolLabel.text = $"{Mathf.RoundToInt(AudioManager.Instance.MusicVolume * 100f)}%";
                if (_sfxSlider != null) _sfxSlider.value = AudioManager.Instance.SfxVolume;
                if (_sfxVolLabel != null) _sfxVolLabel.text = $"{Mathf.RoundToInt(AudioManager.Instance.SfxVolume * 100f)}%";
            }
        }

        public void ShowHUD(string levelName, bool cutsceneActive)
        {
            _uiHiddenOnDeath = false;
            if (_canvas != null) _canvas.enabled = true;
            _menuPanel.SetActive(false);
            _hudPanel.SetActive(true);
            _losePanel.SetActive(false);
            _winPanel.SetActive(false);
            if (_hudLevelText != null) _hudLevelText.text = levelName;
            if (_cutsceneHint != null) _cutsceneHint.SetActive(cutsceneActive);
        }

        public void SetCutsceneHint(bool active)
        {
            if (_cutsceneHint != null) _cutsceneHint.SetActive(active);
        }

        public void UpdateHUD(float elapsed, int deaths, int relics, float progress01)
        {
            int mins = Mathf.FloorToInt(elapsed / 60f);
            int secs = Mathf.FloorToInt(elapsed % 60f);
            if (_hudStatsText != null) _hudStatsText.text = $"{mins:00}:{secs:00}  |  DEATHS: {deaths}";
            if (_hudRelicsText != null) _hudRelicsText.text = $"RELICS  {relics} / 3";
            if (_progressFill != null) _progressFill.fillAmount = Mathf.Clamp01(progress01);
            if (_progressText != null) _progressText.text = $"{Mathf.RoundToInt(progress01 * 100f)}%";
        }

        public void ShowToast(string msg)
        {
            if (_toastText != null) _toastText.text = msg.ToUpperInvariant();
            if (_toastPanel != null) _toastPanel.SetActive(true);
            _toastTimer = 2.4f;
        }

        public void UpdateInventoryUI(int activeSlot, bool portalUnlocked)
        {
            if (_invSlotBgs == null || _invSlotTexts == null) return;
            for (int i = 0; i < _invSlotBgs.Length && i < _invSlotTexts.Length; i++)
            {
                bool active = (i == activeSlot);
                if (_invSlotTexts[i] != null)
                {
                    if (i == 2) _invSlotTexts[i].text = "3  PORTAL";
                    _invSlotTexts[i].color = active ? Color.white : MutedTextCol;
                }
                if (_invSlotBgs[i] != null)
                {
                    _invSlotBgs[i].color = active ? PrimaryBtnCol : GroupCol;
                }
                if (_invSlotIndicators != null && i < _invSlotIndicators.Length && _invSlotIndicators[i] != null)
                {
                    _invSlotIndicators[i].color = active ? AccentCol : new Color(0f, 0f, 0f, 0f);
                }
            }
        }

        public void UpdateOxygen(float oxygen01, bool visible)
        {
            if (_oxygenPanel != null) _oxygenPanel.SetActive(visible);
            if (!visible) return;

            float clamped = Mathf.Clamp01(oxygen01);
            Color oxyCol = clamped > 0.5f
                ? AeroCyan
                : (clamped > 0.25f
                    ? AeroAmber
                    : Color.Lerp(AeroCrimson, Color.white, 0.25f + 0.25f * Mathf.Sin(Time.unscaledTime * 12f)));

            if (_oxygenFill != null)
            {
                _oxygenFill.fillAmount = clamped;
                _oxygenFill.color = oxyCol;
            }
            if (_oxygenText != null)
            {
                _oxygenText.text = $"{Mathf.CeilToInt(clamped * 100f)}%";
                _oxygenText.color = oxyCol;
            }
        }

        public void ShowLose(string reason, float progress01)
        {
            _uiHiddenOnDeath = false;
            if (_canvas != null) _canvas.enabled = true;
            if (_hudPanel != null) _hudPanel.SetActive(false);
            if (_oxygenPanel != null) _oxygenPanel.SetActive(false);
            _loseReasonText.text = string.IsNullOrEmpty(reason) ? "You perished" : reason;
            _loseProgressText.text = $"LEVEL PROGRESS: {Mathf.RoundToInt(progress01 * 100f)}%";
            _losePanel.SetActive(true);
        }

        public void ShowWin(int stars, float elapsed, int deaths, int relics, bool hasNextLevel)
        {
            _uiHiddenOnDeath = false;
            if (_canvas != null) _canvas.enabled = true;
            if (_oxygenPanel != null) _oxygenPanel.SetActive(false);
            _winStarsText.text = FormatStars(stars);
            int mins = Mathf.FloorToInt(elapsed / 60f);
            int secs = Mathf.FloorToInt(elapsed % 60f);
            _winStatsText.text = $"TIME: {mins:00}:{secs:00}   |   DEATHS: {deaths}   |   RELICS: {relics}/3";
            _nextLevelBtn.gameObject.SetActive(hasNextLevel);
            _winPanel.SetActive(true);
        }

        private static string FormatStars(int stars)
        {
            string s = "";
            for (int i = 0; i < 3; i++) s += (i < stars ? "★" : "☆") + (i < 2 ? " " : "");
            return s;
        }
    }
}
