using UnityEngine;

namespace MonoPath
{
    public partial class UIManager
    {
        private void BuildMainMenu(Transform root)
        {
            _menuPanel = CreateBackdrop(root, "MainMenu", new Color(0.02f, 0.03f, 0.05f, 0.28f));

            _menuCard = CreateWindowFrame(_menuPanel.transform, "Card", Vector2.zero, new Vector2(640f, 440f), true, out var inner);

            CreateText(inner, "Title", "LAST SERPENT INHALE", 24, new Vector2(0f, 174f), new Vector2(580f, 34f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            CreateDivider(inner, new Vector2(0f, 146f), 588f);

            var campBox = CreateGroupBox(inner, "CampaignGroup", "CAMPAIGN", new Vector2(0f, 42f), new Vector2(588f, 172f));

            _lvl1Btn = CreateSkeetButton(campBox, "Lvl1Btn", "", new Vector2(-138f, -8f), new Vector2(268f, 108f), BtnCol, Color.white, 13);
            CreateAccentBar(_lvl1Btn.transform, AccentCol);
            CreateText(_lvl1Btn.transform, "Idx", "STAGE 01", 11, new Vector2(0f, 30f), new Vector2(236f, 18f), MutedTextCol, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            CreateText(_lvl1Btn.transform, "Name", "THE HOLLOW", 17, new Vector2(0f, 6f), new Vector2(236f, 24f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _lvl1StarsText = CreateText(_lvl1Btn.transform, "Stars", "☆ ☆ ☆", 17, new Vector2(0f, -26f), new Vector2(236f, 24f), AeroAmber, FontStyle.Bold, TextAnchor.MiddleLeft, true);

            _lvl2Btn = CreateSkeetButton(campBox, "Lvl2Btn", "", new Vector2(138f, -8f), new Vector2(268f, 108f), BtnCol, Color.white, 13);
            CreateAccentBar(_lvl2Btn.transform, MutedTextCol);
            CreateText(_lvl2Btn.transform, "Idx", "STAGE 02", 11, new Vector2(0f, 30f), new Vector2(236f, 18f), MutedTextCol, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            CreateText(_lvl2Btn.transform, "Name", "THE FOUNDRY", 17, new Vector2(0f, 6f), new Vector2(236f, 24f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _lvl2StarsText = CreateText(_lvl2Btn.transform, "Stars", "LOCKED", 13, new Vector2(0f, -26f), new Vector2(236f, 24f), MutedTextCol, FontStyle.Bold, TextAnchor.MiddleLeft, true);

            _playBtn = CreateSkeetButton(inner, "PlayBtn", "START GAME", new Vector2(0f, -94f), new Vector2(588f, 44f), PlayBtnCol, Color.white, 14);
            _settingsBtn = CreateSkeetButton(inner, "SettingsBtn", "SETTINGS", new Vector2(0f, -156f), new Vector2(240f, 36f), BtnCol, Color.white, 12);

            BuildSettingsPanel(_menuPanel.transform);
        }

        private void BuildSettingsPanel(Transform parent)
        {
            _settingsPanel = CreateBackdrop(parent, "SettingsPanel", new Color(0f, 0f, 0f, 0f));
            CreateWindowFrame(_settingsPanel.transform, "Card", Vector2.zero, new Vector2(500f, 360f), true, out var sInner);

            CreateText(sInner, "Title", "SETTINGS", 22, new Vector2(-110f, 138f), new Vector2(220f, 30f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            CreateDivider(sInner, new Vector2(0f, 112f), 448f);

            var audioGroup = CreateGroupBox(sInner, "AudioGroup", "AUDIO", new Vector2(0f, 38f), new Vector2(448f, 122f));
            CreateText(audioGroup, "MusicTitle", "MUSIC VOLUME", 12, new Vector2(-95f, 30f), new Vector2(220f, 18f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _musicVolLabel = CreateText(audioGroup, "MusicVolLbl", "70%", 12, new Vector2(150f, 30f), new Vector2(110f, 18f), AeroCyan, FontStyle.Bold, TextAnchor.MiddleRight, true);
            _musicSlider = CreateSkeetSlider(audioGroup, "MusicSlider", new Vector2(0f, 11f), new Vector2(410f, 8f), AudioManager.Instance != null ? AudioManager.Instance.MusicVolume : 0.7f);

            CreateText(audioGroup, "SfxTitle", "GAME SOUND", 12, new Vector2(-95f, -18f), new Vector2(220f, 18f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _sfxVolLabel = CreateText(audioGroup, "SfxVolLbl", "70%", 12, new Vector2(150f, -18f), new Vector2(110f, 18f), AeroCyan, FontStyle.Bold, TextAnchor.MiddleRight, true);
            _sfxSlider = CreateSkeetSlider(audioGroup, "SfxSlider", new Vector2(0f, -37f), new Vector2(410f, 8f), AudioManager.Instance != null ? AudioManager.Instance.SfxVolume : 0.7f);

            var visualGroup = CreateGroupBox(sInner, "VisualGroup", "VISUALS", new Vector2(0f, -64f), new Vector2(448f, 64f));
            CreateText(visualGroup, "PaletteLbl", "COLOR PALETTE", 12, new Vector2(-115f, -4f), new Vector2(180f, 24f), Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, true);
            _colorModeBtn = CreateSkeetButton(visualGroup, "ColorModeBtn", "256 COLORS (RETRO)", new Vector2(98f, -4f), new Vector2(214f, 28f), BtnCol, Color.white, 11);

            _settingsBackBtn = CreateSkeetButton(sInner, "BackBtn", "BACK", new Vector2(0f, -132f), new Vector2(160f, 34f), BtnCol, Color.white, 12);
            _settingsPanel.SetActive(false);
        }
    }
}
