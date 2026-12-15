using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MonoPath
{
    public partial class UIManager
    {
        private static readonly Color BezelCol = new Color(0.105f, 0.105f, 0.125f, 0.98f);
        private static readonly Color InnerCol = new Color(0.052f, 0.052f, 0.064f, 0.97f);
        private static readonly Color GroupCol = new Color(0.068f, 0.068f, 0.084f, 1f);
        private static readonly Color OuterStrokeCol = new Color(0.015f, 0.015f, 0.02f, 1f);
        private static readonly Color BorderCol = new Color(0.175f, 0.175f, 0.21f, 1f);
        private static readonly Color GroupBorderCol = new Color(0.145f, 0.145f, 0.175f, 1f);
        private static readonly Color HairlineCol = new Color(0.16f, 0.16f, 0.20f, 0.9f);
        private static readonly Color BtnCol = new Color(0.09f, 0.09f, 0.11f, 1f);
        private static readonly Color AccentCol = new Color(0.23f, 0.48f, 0.89f, 1f);
        private static readonly Color PrimaryBtnCol = new Color(0.13f, 0.26f, 0.46f, 1f);
        private static readonly Color PlayBtnCol = new Color(0.40f, 0.39215687f, 1f, 1f); // #6664FF
        private static readonly Color MutedTextCol = new Color(0.56f, 0.58f, 0.64f, 1f);
        private static readonly Color AeroCyan = new Color(0.36f, 0.82f, 1.00f, 1f);
        private static readonly Color AeroAmber = new Color(0.98f, 0.78f, 0.30f, 1f);
        private static readonly Color AeroCrimson = new Color(0.96f, 0.34f, 0.40f, 1f);

        public void ApplyRuntimeGlassVisuals()
        {
            InitAssets();
            _rgbStrips.Clear();

            RefreshWindowFrame(_menuCard, true);
            RefreshButton(_playBtn, true, PlayBtnCol);
            RefreshButton(_lvl1Btn, false);
            RefreshButton(_lvl2Btn, false);
            RefreshButton(_settingsBtn, false);

            if (_settingsPanel != null)
                RefreshWindowFrame(_settingsPanel.transform.Find("Card")?.gameObject, true);
            RefreshButton(_colorModeBtn, false);
            RefreshButton(_settingsBackBtn, false);

            if (_hudPanel != null)
            {
                RefreshWindowFrame(_hudPanel.transform.Find("TopBar")?.gameObject, true);
                RefreshWindowFrame(_hudPanel.transform.Find("InventoryBar")?.gameObject, true);

                var progBg = _hudPanel.transform.Find("TopBar/Inner/ProgBg");
                if (progBg != null && progBg.TryGetComponent<Image>(out var progBgImg))
                {
                    progBgImg.sprite = ProceduralSprites.Square;
                    progBgImg.color = new Color(0.04f, 0.04f, 0.05f, 1f);
                    EnsureBorder(progBg.gameObject, GroupBorderCol);
                }

                if (_invSlotBgs != null)
                {
                    for (int i = 0; i < _invSlotBgs.Length; i++)
                    {
                        if (_invSlotBgs[i] != null)
                        {
                            _invSlotBgs[i].sprite = ProceduralSprites.Square;
                            EnsureBorder(_invSlotBgs[i].gameObject, GroupBorderCol);
                        }
                    }
                }
            }

            RefreshButton(_hudNextSongBtn, false);
            RefreshButton(_hudRestartBtn, false);
            RefreshButton(_hudMenuBtn, false);

            RefreshWindowFrame(_cutsceneHint, false);
            RefreshWindowFrame(_toastPanel, true);
            RefreshWindowFrame(_oxygenPanel, false);
            if (_oxygenFill != null)
            {
                _oxygenFill.sprite = ProceduralSprites.Square;
                _oxygenFill.type = Image.Type.Filled;
                _oxygenFill.fillMethod = Image.FillMethod.Horizontal;
            }

            if (_losePanel != null)
            {
                if (_losePanel.TryGetComponent<Image>(out var loseBg))
                    loseBg.color = new Color(0.03f, 0.00f, 0.02f, 0.14f);
                RefreshWindowFrame(_losePanel.transform.Find("Card")?.gameObject, true, 0.48f);
            }
            RefreshButton(_loseRestartBtn, true, PlayBtnCol);
            RefreshButton(_loseMenuBtn, false);

            if (_winPanel != null) RefreshWindowFrame(_winPanel.transform.Find("Card")?.gameObject, true);
            RefreshButton(_nextLevelBtn, true);
            RefreshButton(_winRestartBtn, false);
            RefreshButton(_winMenuBtn, false);

            if (_progressFill != null)
            {
                _progressFill.sprite = ProceduralSprites.RedToGreenGradient;
                _progressFill.color = Color.white;
                _progressFill.type = Image.Type.Filled;
                _progressFill.fillMethod = Image.FillMethod.Horizontal;
            }

            StyleSlider(_musicSlider);
            StyleSlider(_sfxSlider);
        }

        private void StyleSlider(Slider slider)
        {
            if (slider == null) return;
            var bg = slider.transform.Find("Background");
            if (bg != null && bg.TryGetComponent<Image>(out var bgImg))
            {
                bgImg.sprite = ProceduralSprites.Square;
                bgImg.color = new Color(0.08f, 0.08f, 0.10f, 1f);
                EnsureBorder(bg.gameObject, GroupBorderCol);
            }
            if (slider.fillRect != null && slider.fillRect.TryGetComponent<Image>(out var fImg))
            {
                fImg.sprite = ProceduralSprites.Square;
                fImg.color = AccentCol;
            }
            if (slider.handleRect != null && slider.handleRect.TryGetComponent<Image>(out var hImg))
            {
                hImg.sprite = ProceduralSprites.Square;
                hImg.color = Color.white;
            }
        }

        private void RefreshWindowFrame(GameObject frame, bool addRgbStrip, float alphaScale = 1f)
        {
            if (frame == null) return;
            if (frame.TryGetComponent<Image>(out var outerImg))
            {
                outerImg.material = null;
                outerImg.sprite = ProceduralSprites.Square;
                outerImg.color = new Color(BezelCol.r, BezelCol.g, BezelCol.b, BezelCol.a * alphaScale);
            }
            EnsureBorder(frame, OuterStrokeCol);

            var inner = frame.transform.Find("Inner");
            if (inner != null)
            {
                if (inner.TryGetComponent<Image>(out var inImg))
                {
                    inImg.material = null;
                    inImg.sprite = ProceduralSprites.Square;
                    inImg.color = new Color(InnerCol.r, InnerCol.g, InnerCol.b, InnerCol.a * alphaScale);
                }
                EnsureBorder(inner.gameObject, BorderCol);
                if (addRgbStrip) EnsureRgbTopStrip(inner);
            }
            else if (addRgbStrip)
            {
                EnsureRgbTopStrip(frame.transform);
            }
        }

        private void RefreshButton(Button btn, bool primary, Color? overrideColor = null)
        {
            if (btn == null) return;
            if (btn.TryGetComponent<Image>(out var img))
            {
                img.material = null;
                img.sprite = ProceduralSprites.Square;
                img.color = overrideColor ?? (primary ? PrimaryBtnCol : BtnCol);
            }
            EnsureBorder(btn.gameObject, overrideColor ?? (primary ? AccentCol : GroupBorderCol));
            var lbl = btn.GetComponentInChildren<Text>();
            if (lbl != null) lbl.color = Color.white;
        }

        private static void EnsureBorder(GameObject go, Color col)
        {
            if (go == null) return;
            var outline = go.GetComponent<Outline>();
            if (outline == null) outline = go.AddComponent<Outline>();
            outline.effectColor = col;
            outline.effectDistance = new Vector2(1f, -1f);
        }

        private void EnsureRgbTopStrip(Transform parent)
        {
            var existing = parent.Find("RgbStrip");
            GameObject go = existing != null ? existing.gameObject : new GameObject("RgbStrip");
            if (existing == null) go.transform.SetParent(parent, false);

            var raw = go.GetComponent<RawImage>();
            if (raw == null) raw = go.AddComponent<RawImage>();
            raw.texture = ProceduralSprites.RainbowStripTex;
            raw.raycastTarget = false;

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, 2f);

            if (!_rgbStrips.Contains(raw)) _rgbStrips.Add(raw);
        }

        private void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<InputSystemUIInputModule>();
            }
        }

        private GameObject CreateBackdrop(Transform parent, string name, Color col)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = col;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        private GameObject CreateWindowFrame(Transform parent, string name, Vector2 pos, Vector2 size, bool addRgbStrip, out Transform innerTransform)
        {
            var outer = new GameObject(name);
            outer.transform.SetParent(parent, false);
            var ort = outer.AddComponent<RectTransform>();
            ort.anchoredPosition = pos;
            ort.sizeDelta = size;
            var oImg = outer.AddComponent<Image>();
            oImg.sprite = ProceduralSprites.Square;
            oImg.color = BezelCol;
            EnsureBorder(outer, OuterStrokeCol);

            var inner = new GameObject("Inner");
            inner.transform.SetParent(outer.transform, false);
            var irt = inner.AddComponent<RectTransform>();
            irt.anchorMin = Vector2.zero;
            irt.anchorMax = Vector2.one;
            irt.offsetMin = new Vector2(4f, 4f);
            irt.offsetMax = new Vector2(-4f, -4f);
            var inImg = inner.AddComponent<Image>();
            inImg.sprite = ProceduralSprites.Square;
            inImg.color = InnerCol;
            EnsureBorder(inner, BorderCol);

            if (addRgbStrip) EnsureRgbTopStrip(inner.transform);

            innerTransform = inner.transform;
            return outer;
        }

        private Transform CreateGroupBox(Transform parent, string name, string header, Vector2 pos, Vector2 size)
        {
            var go = CreateSkeetPanel(parent, name, pos, size, GroupCol);
            EnsureBorder(go, GroupBorderCol);
            CreateText(go.transform, "GroupHeader", header, 11, new Vector2(0f, size.y * 0.5f - 14f), new Vector2(size.x - 24f, 18f), MutedTextCol, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            CreateDivider(go.transform, new Vector2(0f, size.y * 0.5f - 26f), size.x - 20f);
            return go.transform;
        }

        private GameObject CreateSkeetPanel(Transform parent, string name, Vector2 pos, Vector2 size, Color col)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = ProceduralSprites.Square;
            img.color = col;
            return go;
        }

        private void CreateAccentBar(Transform parent, Color col)
        {
            var go = new GameObject("AccentBar");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(3f, 0f);
            var img = go.AddComponent<Image>();
            img.sprite = ProceduralSprites.Square;
            img.color = col;
        }

        private void CreateDivider(Transform parent, Vector2 pos, float width)
        {
            var go = new GameObject("Divider");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(width, 1f);
            var img = go.AddComponent<Image>();
            img.sprite = ProceduralSprites.Square;
            img.color = HairlineCol;
        }

        private void CreateVerticalDivider(Transform parent, float x, float height)
        {
            var go = new GameObject("VDivider");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(x, 0f);
            rt.sizeDelta = new Vector2(1f, height);
            var img = go.AddComponent<Image>();
            img.sprite = ProceduralSprites.Square;
            img.color = HairlineCol;
        }

        private Text CreateText(Transform parent, string name, string content, int fontSize, Vector2 pos, Vector2 size, Color col, FontStyle style = FontStyle.Normal, TextAnchor align = TextAnchor.MiddleCenter, bool shadow = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = _font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = col;
            txt.alignment = align;
            if (shadow)
            {
                var sh = go.AddComponent<Shadow>();
                sh.effectColor = new Color(0f, 0f, 0f, 0.85f);
                sh.effectDistance = new Vector2(1f, -1f);
            }
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return txt;
        }

        private Button CreateSkeetButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color bgCol, Color textCol, int fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var img = go.AddComponent<Image>();
            img.sprite = ProceduralSprites.Square;
            img.color = bgCol;
            EnsureBorder(go, GroupBorderCol);

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.22f, 1.24f, 1.30f, 1f);
            cb.pressedColor = new Color(0.80f, 0.86f, 0.96f, 1f);
            cb.disabledColor = new Color(0.45f, 0.48f, 0.52f, 0.55f);
            btn.colors = cb;

            if (!string.IsNullOrEmpty(label))
            {
                CreateText(go.transform, "Label", label, fontSize, Vector2.zero, size, textCol, FontStyle.Bold, TextAnchor.MiddleCenter, true);
            }
            return btn;
        }

        private Slider CreateSkeetSlider(Transform parent, string name, Vector2 pos, Vector2 size, float initial)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var bg = new GameObject("Background");
            bg.transform.SetParent(go.transform, false);
            var bgImg = bg.AddComponent<Image>();
            bgImg.sprite = ProceduralSprites.Square;
            bgImg.color = new Color(0.08f, 0.08f, 0.10f, 1f);
            EnsureBorder(bg, GroupBorderCol);
            var bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            var fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(go.transform, false);
            var faRt = fillArea.AddComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = new Vector2(1f, 1f);
            faRt.offsetMax = new Vector2(-1f, -1f);

            var fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            var fImg = fill.AddComponent<Image>();
            fImg.sprite = ProceduralSprites.Square;
            fImg.color = AccentCol;
            var fRt = fill.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;

            var handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(go.transform, false);
            var haRt = handleArea.AddComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(3f, 0f);
            haRt.offsetMax = new Vector2(-3f, 0f);

            var handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            var hImg = handle.AddComponent<Image>();
            hImg.sprite = ProceduralSprites.Square;
            hImg.color = Color.white;
            var hRt = handle.GetComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(6f, 14f);

            var slider = go.AddComponent<Slider>();
            slider.fillRect = fRt;
            slider.handleRect = hRt;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = initial;
            return slider;
        }
    }
}
