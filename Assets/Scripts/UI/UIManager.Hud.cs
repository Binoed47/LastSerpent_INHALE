using UnityEngine;
using UnityEngine.UI;

namespace MonoPath
{
    public partial class UIManager
    {
        private void BuildHUD(Transform root)
        {
            _hudPanel = new GameObject("HUD");
            _hudPanel.transform.SetParent(root, false);
            var rt = _hudPanel.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            CreateWindowFrame(_hudPanel.transform, "TopBar", new Vector2(0f, 504f), new Vector2(1860f, 54f), true, out var bar);

            _hudLevelText = CreateText(bar, "LvlName", "1. THE HOLLOW", 14, new Vector2(-770f, 9f), new Vector2(260f, 20f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _hudStatsText = CreateText(bar, "Stats", "00:00  |  DEATHS: 0", 11, new Vector2(-770f, -10f), new Vector2(260f, 18f), MutedTextCol, FontStyle.Bold, TextAnchor.MiddleLeft, true);

            CreateVerticalDivider(bar, -622f, 28f);
            BuildNowPlayingZone(bar);
            CreateVerticalDivider(bar, -264f, 28f);

            CreateText(bar, "ProgLbl", "PROGRESS", 10, new Vector2(-20f, 11f), new Vector2(400f, 14f), MutedTextCol, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            var progBg = CreateSkeetPanel(bar, "ProgBg", new Vector2(-20f, -7f), new Vector2(400f, 11f), new Color(0.04f, 0.04f, 0.05f, 1f));
            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(progBg.transform, false);
            _progressFill = fillGo.AddComponent<Image>();
            _progressFill.sprite = ProceduralSprites.RedToGreenGradient;
            _progressFill.type = Image.Type.Filled;
            _progressFill.fillMethod = Image.FillMethod.Horizontal;
            _progressFill.color = Color.white;
            var frt = fillGo.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero;
            frt.anchorMax = Vector2.one;
            frt.offsetMin = new Vector2(1f, 1f);
            frt.offsetMax = new Vector2(-1f, -1f);
            _progressText = CreateText(bar, "ProgPct", "0%", 12, new Vector2(216f, -7f), new Vector2(56f, 18f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);

            CreateVerticalDivider(bar, 274f, 28f);

            _hudRelicsText = CreateText(bar, "Relics", "RELICS  0 / 3", 13, new Vector2(455f, -1f), new Vector2(160f, 22f), AeroAmber, FontStyle.Bold, TextAnchor.MiddleCenter, true);
            _hudRestartBtn = CreateSkeetButton(bar, "RestartBtn", "RESTART", new Vector2(732f, -1f), new Vector2(102f, 28f), BtnCol, Color.white, 11);
            _hudMenuBtn = CreateSkeetButton(bar, "MenuBtn", "MENU", new Vector2(848f, -1f), new Vector2(92f, 28f), BtnCol, Color.white, 11);

            CreateWindowFrame(_hudPanel.transform, "CutsceneHint", new Vector2(0f, -448f), new Vector2(300f, 34f), false, out var chInner);
            _cutsceneHint = chInner.parent.gameObject;
            CreateText(chInner, "HintTxt", "PRESS [SPACE] TO SKIP", 11, Vector2.zero, new Vector2(280f, 24f), Color.white, FontStyle.Bold, TextAnchor.MiddleCenter, true);
            _cutsceneHint.SetActive(false);

            BuildInventoryDock(_hudPanel.transform);

            CreateWindowFrame(_hudPanel.transform, "OxygenBar", new Vector2(0f, -456f), new Vector2(300f, 34f), false, out var oxyInner);
            _oxygenPanel = oxyInner.parent.gameObject;
            CreateText(oxyInner, "OxyLbl", "OXYGEN", 10, new Vector2(-68f, 7f), new Vector2(136f, 14f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _oxygenText = CreateText(oxyInner, "OxyPct", "100%", 10, new Vector2(68f, 7f), new Vector2(136f, 14f), AeroCyan, FontStyle.Bold, TextAnchor.MiddleRight, true);
            var oxyBg = CreateSkeetPanel(oxyInner, "OxyBg", new Vector2(0f, -7f), new Vector2(272f, 9f), new Color(0.04f, 0.04f, 0.05f, 1f));
            var oxyFillGo = new GameObject("Fill");
            oxyFillGo.transform.SetParent(oxyBg.transform, false);
            _oxygenFill = oxyFillGo.AddComponent<Image>();
            _oxygenFill.sprite = ProceduralSprites.Square;
            _oxygenFill.type = Image.Type.Filled;
            _oxygenFill.fillMethod = Image.FillMethod.Horizontal;
            _oxygenFill.color = AeroCyan;
            var ort = oxyFillGo.GetComponent<RectTransform>();
            ort.anchorMin = Vector2.zero;
            ort.anchorMax = Vector2.one;
            ort.offsetMin = new Vector2(1f, 1f);
            ort.offsetMax = new Vector2(-1f, -1f);
            _oxygenPanel.SetActive(false);

            CreateWindowFrame(_hudPanel.transform, "Toast", new Vector2(0f, 442f), new Vector2(380f, 38f), true, out var toastInner);
            _toastPanel = toastInner.parent.gameObject;
            _toastText = CreateText(toastInner, "ToastTxt", "RELIC FOUND", 12, Vector2.zero, new Vector2(360f, 26f), AeroAmber, FontStyle.Bold, TextAnchor.MiddleCenter, true);
            _toastPanel.SetActive(false);
            _hudPanel.SetActive(false);
        }

        private void BuildNowPlayingZone(Transform bar)
        {
            var recGo = new GameObject("RecordIcon");
            recGo.transform.SetParent(bar, false);
            _recordIcon = recGo.AddComponent<RectTransform>();
            _recordIcon.anchoredPosition = new Vector2(-590f, -1f);
            _recordIcon.sizeDelta = new Vector2(30f, 30f);
            var discImg = recGo.AddComponent<Image>();
            discImg.sprite = ProceduralSprites.Circle;
            discImg.color = new Color(0.11f, 0.11f, 0.14f, 1f);

            var glintGo = new GameObject("GrooveGlint");
            glintGo.transform.SetParent(recGo.transform, false);
            var grt = glintGo.AddComponent<RectTransform>();
            grt.anchoredPosition = new Vector2(7f, 3f);
            grt.sizeDelta = new Vector2(9f, 2f);
            var gImg = glintGo.AddComponent<Image>();
            gImg.sprite = ProceduralSprites.Square;
            gImg.color = new Color(0.45f, 0.85f, 1f, 0.78f);

            var lblGo = new GameObject("InnerLabel");
            lblGo.transform.SetParent(recGo.transform, false);
            var lrt = lblGo.AddComponent<RectTransform>();
            lrt.sizeDelta = new Vector2(12f, 12f);
            var lImg = lblGo.AddComponent<Image>();
            lImg.sprite = ProceduralSprites.Circle;
            lImg.color = AeroAmber;

            var holeGo = new GameObject("CenterHole");
            holeGo.transform.SetParent(recGo.transform, false);
            var hrt = holeGo.AddComponent<RectTransform>();
            hrt.sizeDelta = new Vector2(4f, 4f);
            var holeImg = holeGo.AddComponent<Image>();
            holeImg.sprite = ProceduralSprites.Circle;
            holeImg.color = Color.black;

            _musicTitleText = CreateText(bar, "MusicTitle", "NO TRACK", 12, new Vector2(-466f, 9f), new Vector2(204f, 18f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _musicTimeText = CreateText(bar, "MusicTime", "00:00 / 00:00", 11, new Vector2(-466f, -10f), new Vector2(204f, 16f), AeroCyan, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _hudNextSongBtn = CreateSkeetButton(bar, "NextSongBtn", "NEXT", new Vector2(-318f, -1f), new Vector2(64f, 26f), BtnCol, Color.white, 11);
        }

        private void BuildInventoryDock(Transform hudTransform)
        {
            CreateWindowFrame(hudTransform, "InventoryBar", new Vector2(0f, -504f), new Vector2(420f, 42f), true, out var invInner);
            _invSlotBgs = new Image[3];
            _invSlotIndicators = new Image[3];
            _invSlotTexts = new Text[3];
            string[] labels = { "1  HANDS", "2  GRAV GUN", "3  PORTAL" };
            float[] xs = { -134f, 0f, 134f };
            for (int i = 0; i < 3; i++)
            {
                var slotGo = new GameObject($"Slot_{i}");
                slotGo.transform.SetParent(invInner, false);
                var srt = slotGo.AddComponent<RectTransform>();
                srt.anchoredPosition = new Vector2(xs[i], -1f);
                srt.sizeDelta = new Vector2(128f, 26f);
                var simg = slotGo.AddComponent<Image>();
                simg.sprite = ProceduralSprites.Square;
                simg.color = i == 0 ? PrimaryBtnCol : GroupCol;
                _invSlotBgs[i] = simg;

                var indGo = new GameObject("Indicator");
                indGo.transform.SetParent(slotGo.transform, false);
                var irt = indGo.AddComponent<RectTransform>();
                irt.anchorMin = new Vector2(0f, 0f);
                irt.anchorMax = new Vector2(1f, 0f);
                irt.pivot = new Vector2(0.5f, 0f);
                irt.anchoredPosition = Vector2.zero;
                irt.sizeDelta = new Vector2(0f, 2f);
                var indImg = indGo.AddComponent<Image>();
                indImg.sprite = ProceduralSprites.Square;
                indImg.color = i == 0 ? AccentCol : new Color(0f, 0f, 0f, 0f);
                _invSlotIndicators[i] = indImg;

                _invSlotTexts[i] = CreateText(slotGo.transform, "Label", labels[i], 11, new Vector2(0f, 1f), new Vector2(122f, 22f),
                    i == 0 ? Color.white : MutedTextCol, FontStyle.Bold, TextAnchor.MiddleCenter, true);
            }
        }

        private void BuildLoseScreen(Transform root)
        {
            _losePanel = CreateBackdrop(root, "LoseScreen", new Color(0.03f, 0.00f, 0.02f, 0.14f));
            CreateWindowFrame(_losePanel.transform, "Card", new Vector2(0f, -456f), new Vector2(680f, 64f), true, out var inner);

            CreateText(inner, "Title", "committed suicide :)", 16, new Vector2(-175f, 10f), new Vector2(260f, 22f), AeroCrimson, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _loseReasonText = CreateText(inner, "Reason", "Struck by hazard", 11, new Vector2(-175f, -12f), new Vector2(280f, 18f), Color.white, FontStyle.Normal, TextAnchor.MiddleLeft, true);

            _loseProgressText = CreateText(inner, "Prog", "LEVEL PROGRESS: 42%", 11, new Vector2(24f, 0f), new Vector2(180f, 20f), AeroAmber, FontStyle.Bold, TextAnchor.MiddleCenter, true);

            _loseRestartBtn = CreateSkeetButton(inner, "RestartBtn", "RESTART", new Vector2(195f, 0f), new Vector2(110f, 32f), PlayBtnCol, Color.white, 11);
            _loseMenuBtn = CreateSkeetButton(inner, "MenuBtn", "MENU", new Vector2(292f, 0f), new Vector2(82f, 32f), BtnCol, Color.white, 11);
            _losePanel.SetActive(false);
        }

        private void BuildWinScreen(Transform root)
        {
            _winPanel = CreateBackdrop(root, "WinScreen", new Color(0.02f, 0.04f, 0.07f, 0.74f));
            CreateWindowFrame(_winPanel.transform, "Card", Vector2.zero, new Vector2(480f, 320f), true, out var inner);

            CreateText(inner, "Title", "STAGE COMPLETE", 24, new Vector2(0f, 114f), new Vector2(420f, 34f), Color.white, FontStyle.Bold, TextAnchor.MiddleCenter, true);
            CreateDivider(inner, new Vector2(0f, 88f), 428f);
            _winStarsText = CreateText(inner, "Stars", "★ ★ ★", 30, new Vector2(0f, 50f), new Vector2(400f, 40f), AeroAmber, FontStyle.Bold, TextAnchor.MiddleCenter, true);
            _winStatsText = CreateText(inner, "Stats", "TIME: 01:45   |   DEATHS: 0   |   RELICS: 3/3", 13, new Vector2(0f, 4f), new Vector2(430f, 24f), MutedTextCol, FontStyle.Bold, TextAnchor.MiddleCenter, true);

            _nextLevelBtn = CreateSkeetButton(inner, "NextBtn", "NEXT STAGE", new Vector2(0f, -52f), new Vector2(348f, 38f), PrimaryBtnCol, Color.white, 13);
            _winRestartBtn = CreateSkeetButton(inner, "RestartBtn", "REPLAY", new Vector2(-90f, -104f), new Vector2(166f, 34f), BtnCol, Color.white, 12);
            _winMenuBtn = CreateSkeetButton(inner, "MenuBtn", "MAIN MENU", new Vector2(90f, -104f), new Vector2(166f, 34f), BtnCol, Color.white, 12);
            _winPanel.SetActive(false);
        }

        private void BuildDeathOverlay(Transform root)
        {
            var flashGo = CreateBackdrop(root, "DeathFlash", new Color(0.8f, 0.96f, 1f, 0f));
            _deathFlashImg = flashGo.GetComponent<Image>();
            _deathFlashImg.raycastTarget = false;
            flashGo.SetActive(false);

            _hitmarkerText = CreateText(root, "Hitmarker", "✕", 54, Vector2.zero, new Vector2(120f, 120f), Color.white, FontStyle.Bold, TextAnchor.MiddleCenter, true);
            _hitmarkerText.raycastTarget = false;
            _hitmarkerText.gameObject.SetActive(false);
        }
    }
}
