using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MonoPath
{
    public class SceneTransition : MonoBehaviour
    {
        private static SceneTransition _instance;

        private const int LineCount = 12;
        private Canvas _canvas;
        private Image[] _lines;
        private bool _isTransitioning;

        public static void TransitionToScene(string sceneName)
        {
            if (_instance == null)
            {
                var go = new GameObject("SceneTransition");
                _instance = go.AddComponent<SceneTransition>();
                DontDestroyOnLoad(go);
                _instance.BuildOverlay();
            }

            if (_instance._isTransitioning) return;
            _instance.StartCoroutine(_instance.TransitionRoutine(sceneName));
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            if (_canvas == null) BuildOverlay();
        }

        private void BuildOverlay()
        {
            var cgo = new GameObject("TransitionCanvas");
            cgo.transform.SetParent(transform, false);
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;

            _lines = new Image[LineCount];
            for (int i = 0; i < LineCount; i++)
            {
                var lgo = new GameObject($"Line_{i}");
                lgo.transform.SetParent(cgo.transform, false);
                var img = lgo.AddComponent<Image>();
                img.sprite = ProceduralSprites.Square;
                img.color = new Color(0.02f, 0.02f, 0.03f, 0f);
                img.raycastTarget = false;

                var rt = lgo.GetComponent<RectTransform>();
                float yMax = 1f - (float)i / LineCount;
                float yMin = 1f - (float)(i + 1) / LineCount;
                rt.anchorMin = new Vector2(0f, yMin);
                rt.anchorMax = new Vector2(1f, yMax);
                rt.offsetMin = new Vector2(0f, -1f);
                rt.offsetMax = new Vector2(0f, 1f);
                rt.localScale = new Vector3(1f, 0f, 1f);

                _lines[i] = img;
            }

            _canvas.gameObject.SetActive(false);
        }

        private IEnumerator TransitionRoutine(string sceneName)
        {
            _isTransitioning = true;
            Time.timeScale = 1f;
            AudioManager.Instance?.SetMusicPitch(1f);
            AudioManager.Instance?.PlaySceneTransition();
            _canvas.gameObject.SetActive(true);

            const float stagger = 0.025f;
            const float lineDur = 0.26f;
            float totalDur = (LineCount - 1) * stagger + lineDur;

            // Fade-in cover line by line
            float t = 0f;
            while (t < totalDur)
            {
                t += Time.unscaledDeltaTime;
                for (int i = 0; i < LineCount; i++)
                {
                    float p = Mathf.Clamp01((t - i * stagger) / lineDur);
                    float smooth = Mathf.SmoothStep(0f, 1f, p);
                    _lines[i].color = new Color(0.02f, 0.02f, 0.03f, smooth);
                    _lines[i].rectTransform.localScale = new Vector3(1f, smooth, 1f);
                }
                yield return null;
            }

            for (int i = 0; i < LineCount; i++)
            {
                _lines[i].color = new Color(0.02f, 0.02f, 0.03f, 1f);
                _lines[i].rectTransform.localScale = Vector3.one;
            }

            SceneManager.LoadScene(sceneName);
            yield return null;

            // Fade-out reveal line by line
            t = 0f;
            while (t < totalDur)
            {
                t += Time.unscaledDeltaTime;
                for (int i = 0; i < LineCount; i++)
                {
                    float p = Mathf.Clamp01((t - i * stagger) / lineDur);
                    float smooth = 1f - Mathf.SmoothStep(0f, 1f, p);
                    _lines[i].color = new Color(0.02f, 0.02f, 0.03f, smooth);
                    _lines[i].rectTransform.localScale = new Vector3(1f, smooth, 1f);
                }
                yield return null;
            }

            for (int i = 0; i < LineCount; i++)
            {
                _lines[i].color = new Color(0.02f, 0.02f, 0.03f, 0f);
                _lines[i].rectTransform.localScale = new Vector3(1f, 0f, 1f);
            }

            _canvas.gameObject.SetActive(false);
            _isTransitioning = false;
        }
    }
}
