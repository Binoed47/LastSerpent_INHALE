using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MonoPath
{
    public enum GameState
    {
        MainMenu,
        Cutscene,
        Playing,
        Lose,
        Win
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public static int PendingLevelIndex = 0;
        public static bool AutoStartLevel = false;
        public static bool SkipNextCutscene = false;

        [Header("Level Metadata")]
        public int levelIndex = 0;
        public string levelName = "1. THE HOLLOW";
        public float minX = -6f;
        public float maxX = 136f;

        [Header("Scene References")]
        public AudioManager audioManager;
        public UIManager uiManager;
        public CameraController2D cameraController;
        public PlayerController2D scenePlayer;
        public FinishPortal sceneFinishPortal;

        public GameState State { get; private set; } = GameState.MainMenu;

        private CameraController2D _camCtrl;
        private PlayerController2D _player;
        private Vector3 _startPos;
        private Vector3 _finishPos;
        private int _currentLevelIndex;
        private float _elapsed;
        private int _deaths;
        private int _relics;
        private Coroutine _cutsceneRoutine;

        private const string PrefStarsPrefix = "MonoPath_Stars_";
        private const string PrefUnlockedLvl2 = "MonoPath_Lvl2Unlocked";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (audioManager == null) audioManager = FindAnyObjectByType<AudioManager>();
            if (uiManager == null) uiManager = FindAnyObjectByType<UIManager>();
            SetupCamera();
        }

        private void Start()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName == "MainMenu")
            {
                ShowMainMenuUIOnly();
            }
            else
            {
                bool playCutscene = !SkipNextCutscene;
                SkipNextCutscene = false;
                AutoStartLevel = false;
                _currentLevelIndex = levelIndex;
                if (playCutscene)
                {
                    _deaths = 0;
                    _elapsed = 0f;
                }
                BindSceneLevel(playCutscene);
            }
        }

        private void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null) return;
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.backgroundColor = new Color(0.07f, 0.08f, 0.10f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;

            _camCtrl = cameraController != null ? cameraController : cam.GetComponent<CameraController2D>();
            cameraController = _camCtrl;
        }

        public void ShowMainMenu()
        {
            if (_cutsceneRoutine != null) StopCoroutine(_cutsceneRoutine);
            Time.timeScale = 1f;
            AudioManager.Instance?.SetMusicPitch(1f);
            AutoStartLevel = false;
            if (SceneManager.GetActiveScene().name != "MainMenu")
            {
                SceneTransition.TransitionToScene("MainMenu");
                return;
            }
            ShowMainMenuUIOnly();
        }

        private void ShowMainMenuUIOnly()
        {
            _camCtrl?.ResetCinematic();
            _player = null;
            State = GameState.MainMenu;
            int s1 = PlayerPrefs.GetInt(PrefStarsPrefix + "0", 0);
            int s2 = PlayerPrefs.GetInt(PrefStarsPrefix + "1", 0);
            bool u2 = PlayerPrefs.GetInt(PrefUnlockedLvl2, 0) == 1;
            UIManager.Instance.ShowMenu(s1, s2, u2);
        }

        public void StartLevel(int index)
        {
            PendingLevelIndex = index;
            SkipNextCutscene = false;
            AutoStartLevel = true;
            _deaths = 0;
            _elapsed = 0f;
            string targetScene = index == 1 ? "Level2" : "SampleScene";
            SceneTransition.TransitionToScene(targetScene);
        }

        public void RestartLevel()
        {
            SkipNextCutscene = true;
            Time.timeScale = 1f;
            AudioManager.Instance?.SetMusicPitch(1f);
            SceneTransition.TransitionToScene(SceneManager.GetActiveScene().name);
        }

        public void StartNextLevel()
        {
            if (_currentLevelIndex == 0)
            {
                StartLevel(1);
            }
        }

        private void BindSceneLevel(bool playCutscene)
        {
            if (_cutsceneRoutine != null) StopCoroutine(_cutsceneRoutine);
            Time.timeScale = 1f;
            _camCtrl?.ResetCinematic();
            SetupCamera();

            _relics = 0;
            _player = scenePlayer != null ? scenePlayer : FindAnyObjectByType<PlayerController2D>();
            var portal = sceneFinishPortal != null ? sceneFinishPortal : FindAnyObjectByType<FinishPortal>();
            if (_player == null || portal == null) return;

            _startPos = _player.transform.position;
            _finishPos = portal.transform.position;

            if (_camCtrl != null)
            {
                _camCtrl.target = _player.transform;
                _camCtrl.minBounds = new Vector2(minX, -2f);
                _camCtrl.maxBounds = new Vector2(maxX, 14f);
            }

            if (playCutscene)
            {
                State = GameState.Cutscene;
                _player.ControlsLocked = true;
                UIManager.Instance.ShowHUD(levelName, true);
                _cutsceneRoutine = StartCoroutine(IntroCutscene());
            }
            else
            {
                State = GameState.Playing;
                _player.ControlsLocked = false;
                _player.PlayWakeUp(1f);
                if (_camCtrl != null)
                {
                    _camCtrl.SetCutsceneTarget(Vector3.zero, false);
                    _camCtrl.transform.position = new Vector3(_startPos.x + 1.5f, _startPos.y + 1.2f, -10f);
                }
                UIManager.Instance.ShowHUD(levelName, false);
            }
        }

        private IEnumerator IntroCutscene()
        {
            Vector3 startCam = new Vector3(_startPos.x + 16f, _startPos.y + 2f, -10f);
            Vector3 endCam = new Vector3(_startPos.x + 1.5f, _startPos.y + 1.2f, -10f);
            if (_camCtrl != null) _camCtrl.transform.position = startCam;

            float duration = 2.0f;
            float t = 0f;
            while (t < duration)
            {
                var kb = Keyboard.current;
                if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                    break;

                t += Time.deltaTime;
                float p = Mathf.SmoothStep(0f, 1f, t / duration);
                _camCtrl?.SetCutsceneTarget(Vector3.Lerp(startCam, endCam, p), true);
                _player.PlayWakeUp(p);
                yield return null;
            }

            _camCtrl?.SetCutsceneTarget(Vector3.zero, false);
            _player.PlayWakeUp(1f);
            _player.ControlsLocked = false;
            UIManager.Instance?.SetCutsceneHint(false);
            State = GameState.Playing;
        }

        private void Update()
        {
            if (_player == null) return;

            if (State == GameState.Playing)
            {
                _elapsed += Time.deltaTime;
                float prog = GetProgress01();
                UIManager.Instance?.UpdateHUD(_elapsed, _deaths, _relics, prog);

                if (_player.transform.position.y < -12f)
                {
                    _player.Die("Fell into the abyss");
                }
            }
        }

        private float GetProgress01()
        {
            if (_player == null) return 0f;
            float total = _finishPos.x - _startPos.x;
            if (total <= 0.01f) return 0f;
            return Mathf.Clamp01((_player.transform.position.x - _startPos.x) / total);
        }

        public void CollectRelic(string relicName)
        {
            _relics = Mathf.Min(3, _relics + 1);
            UIManager.Instance?.ShowToast($"ACHIEVEMENT: {relicName} ({_relics}/3)");
        }

        public void OnPlayerDied(string reason)
        {
            if (State != GameState.Playing && State != GameState.Cutscene) return;
            if (_cutsceneRoutine != null) StopCoroutine(_cutsceneRoutine);
            State = GameState.Lose;
            _deaths++;
            _cutsceneRoutine = StartCoroutine(DeathCutsceneRoutine(reason));
        }

        private IEnumerator DeathCutsceneRoutine(string reason)
        {
            UIManager.Instance?.TriggerDeathFlash();
            Vector3 focus = _player != null ? _player.transform.position : Vector3.zero;
            _camCtrl?.StartDeath360(focus);

            const float slowTimeScale = 0.42f;
            const float slowMusicPitch = 0.68f;
            const float slowHoldDuration = 0.85f;
            const float recoverDuration = 0.65f;

            AudioManager.Instance?.SetMusicPitch(slowMusicPitch);
            float t = 0f;
            while (t < slowHoldDuration)
            {
                t += Time.unscaledDeltaTime;
                float enterP = Mathf.Clamp01(t / 0.16f);
                Time.timeScale = Mathf.Lerp(1f, slowTimeScale, enterP);
                yield return null;
            }

            t = 0f;
            while (t < recoverDuration)
            {
                t += Time.unscaledDeltaTime;
                float recP = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / recoverDuration));
                Time.timeScale = Mathf.Lerp(slowTimeScale, 1f, recP);
                AudioManager.Instance?.SetMusicPitch(Mathf.Lerp(slowMusicPitch, 1f, recP));
                yield return null;
            }

            Time.timeScale = 1f;
            AudioManager.Instance?.SetMusicPitch(1f);
            UIManager.Instance.ShowLose(reason, GetProgress01());
        }

        public void OnLevelCompleted()
        {
            if (State != GameState.Playing) return;
            State = GameState.Win;
            if (_player != null) _player.ControlsLocked = true;
            AudioManager.Instance?.SetPushing(false);
            AudioManager.Instance?.PlayWin();

            int stars = Mathf.Clamp(_relics, 0, 3);

            int prevStars = PlayerPrefs.GetInt(PrefStarsPrefix + _currentLevelIndex, 0);
            if (stars > prevStars)
                PlayerPrefs.SetInt(PrefStarsPrefix + _currentLevelIndex, stars);

            if (_currentLevelIndex == 0)
                PlayerPrefs.SetInt(PrefUnlockedLvl2, 1);

            PlayerPrefs.Save();

            UIManager.Instance.ShowWin(stars, _elapsed, _deaths, _relics, _currentLevelIndex == 0);
        }
    }
}
