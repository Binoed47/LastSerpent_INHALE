using UnityEngine;

namespace MonoPath
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _ambientSource;
        private AudioSource _sfxSource;
        private AudioSource _pushSource;
        private AudioSource _waterLoopSource;
        private AudioSource _skateSource;
        private AudioSource _windSource;
        private AudioSource _portalBuzzSource;
        private AudioLowPassFilter _lowPass;

        private AudioClip _ambientClip;
        private AudioClip _jumpClip;
        private AudioClip _landClip;
        private AudioClip _stepClip;
        private AudioClip _swimClip;
        private AudioClip _pushClip;
        private AudioClip _splashClip;
        private AudioClip _waterLoopClip;
        private AudioClip _switchClip;
        private AudioClip _relicClip;
        private AudioClip _deathClip;
        private AudioClip _dubstepDeathClip;
        private AudioClip _screamClip;
        private AudioClip _winClip;
        private AudioClip _nukeRumbleClip;
        private AudioClip _customNukeClip;
        private AudioClip[] _customJumpClips;
        private AudioClip[] _customLandClips;
        private AudioClip _weaponSwitchClip;
        private AudioClip _customDeathClip;
        private AudioClip _customDeathGoreClip;
        private AudioClip _customRelicClip;
        private AudioClip _customWinClip;
        private AudioClip _skateClip;
        private AudioClip _windLoopClip;
        private AudioClip _waterSplashLoudClip;
        private AudioClip _waterSplashQuietClip;
        private AudioClip _portalPlaceClip;
        private AudioClip _portalTeleportClip;
        private AudioClip _portalBuzzClip;
        private AudioClip _sceneTransitionClip;
        private float _quietSplashCooldown;

        private float _targetSkateVol = 0f;
        private float _frameWindIntensity;
        private float _targetWindIntensity;
        private float _windSmoothedIntensity;
        private float _windFadeVel;
        private float _framePortalProx;
        private float _portalSmoothedProx;
        private float _portalFadeVel;
        private AudioClip[] _musicTracks;
        private int _currentTrackIndex;
        private float _screamCooldown;

        private const string VolPrefKey = "MonoPath_Volume";
        private const string MusicVolPrefKey = "MonoPath_MusicVol";
        private const string SfxVolPrefKey = "MonoPath_SfxVol";
        public float MusicVolume { get; private set; } = 0.7f;
        public float SfxVolume { get; private set; } = 0.7f;
        public float Volume => SfxVolume;

        public string CurrentTrackName => (_ambientSource != null && _ambientSource.clip != null) ? _ambientSource.clip.name : "";
        public float CurrentTrackTime => (_ambientSource != null && _ambientSource.clip != null) ? _ambientSource.time : 0f;
        public float CurrentTrackLength => (_ambientSource != null && _ambientSource.clip != null) ? _ambientSource.clip.length : 0f;
        public bool IsMusicPlaying => _ambientSource != null && _ambientSource.isPlaying;

        private float _targetCutoff = 22000f;
        private float _targetWaterVol = 0f;
        private float _targetMusicPitch = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            float legacy = PlayerPrefs.GetFloat(VolPrefKey, 0.7f);
            MusicVolume = PlayerPrefs.GetFloat(MusicVolPrefKey, legacy);
            SfxVolume = PlayerPrefs.GetFloat(SfxVolPrefKey, legacy);
            AudioListener.volume = 1f;

            _ambientSource = gameObject.AddComponent<AudioSource>();
            _ambientSource.loop = true;
            _ambientSource.volume = MusicVolume * 0.45f;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.volume = SfxVolume * 0.85f;

            _pushSource = gameObject.AddComponent<AudioSource>();
            _pushSource.loop = true;
            _pushSource.volume = 0f;

            _waterLoopSource = gameObject.AddComponent<AudioSource>();
            _waterLoopSource.loop = true;
            _waterLoopSource.volume = 0f;

            _skateSource = gameObject.AddComponent<AudioSource>();
            _skateSource.loop = true;
            _skateSource.volume = 0f;

            _windSource = gameObject.AddComponent<AudioSource>();
            _windSource.loop = true;
            _windSource.volume = 0f;

            _portalBuzzSource = gameObject.AddComponent<AudioSource>();
            _portalBuzzSource.loop = true;
            _portalBuzzSource.volume = 0f;

            _lowPass = gameObject.AddComponent<AudioLowPassFilter>();
            _lowPass.cutoffFrequency = 22000f;
            _lowPass.lowpassResonanceQ = 1.2f;

            GenerateClips();
            LoadCustomClips();
            StartAmbientLoops();
        }

        private void LoadCustomClips()
        {
            _weaponSwitchClip = Resources.Load<AudioClip>("SFX/WeaponSwitch");
            _customDeathClip = Resources.Load<AudioClip>("SFX/DeathSound");
            _customDeathGoreClip = Resources.Load<AudioClip>("SFX/DeathGore");
            _customRelicClip = Resources.Load<AudioClip>("SFX/RelicSound");
            _customWinClip = Resources.Load<AudioClip>("SFX/WinSound");
            _customNukeClip = Resources.Load<AudioClip>("SFX/NukeExplosion");
            _customJumpClips = new[]
            {
                Resources.Load<AudioClip>("SFX/Jump_0"),
                Resources.Load<AudioClip>("SFX/Jump_1")
            };
            _customLandClips = new[]
            {
                Resources.Load<AudioClip>("SFX/Land_0"),
                Resources.Load<AudioClip>("SFX/Land_1")
            };
            _skateClip = Resources.Load<AudioClip>("SFX/SkateRoll");
            if (_skateClip != null)
            {
                _skateSource.clip = _skateClip;
                _skateSource.Play();
            }

            _windLoopClip = Resources.Load<AudioClip>("SFX/WindLoop");
            if (_windLoopClip != null)
            {
                _windSource.clip = _windLoopClip;
                _windSource.Play();
            }

            _waterSplashLoudClip = Resources.Load<AudioClip>("SFX/WaterSplashLoud");
            _waterSplashQuietClip = Resources.Load<AudioClip>("SFX/WaterSplashQuiet");
            _portalPlaceClip = Resources.Load<AudioClip>("SFX/PortalPlace");
            _portalTeleportClip = Resources.Load<AudioClip>("SFX/PortalTeleport");
            _portalBuzzClip = Resources.Load<AudioClip>("SFX/PortalBuzz");
            _sceneTransitionClip = Resources.Load<AudioClip>("SFX/SceneTransition");
            if (_portalBuzzClip != null)
            {
                _portalBuzzSource.clip = _portalBuzzClip;
                _portalBuzzSource.Play();
            }

            _musicTracks = Resources.LoadAll<AudioClip>("Music");
        }

        private void StartAmbientLoops()
        {
            if (_musicTracks != null && _musicTracks.Length > 0)
            {
                _ambientSource.volume = 0.45f;
                _ambientSource.loop = (_musicTracks.Length == 1);
                _currentTrackIndex = 0;
                _ambientSource.clip = _musicTracks[0];
                _ambientSource.Play();
            }
            else
            {
                _ambientSource.clip = _ambientClip;
                _ambientSource.loop = true;
                _ambientSource.Play();
            }

            _pushSource.clip = _pushClip;
            _pushSource.Play();

            _waterLoopSource.clip = _waterLoopClip;
            _waterLoopSource.Play();
        }

        private void Update()
        {
            if (_musicTracks != null && _musicTracks.Length > 1 && _ambientSource != null && !_ambientSource.isPlaying)
            {
                _currentTrackIndex = (_currentTrackIndex + 1) % _musicTracks.Length;
                _ambientSource.clip = _musicTracks[_currentTrackIndex];
                _ambientSource.Play();
            }
            if (_screamCooldown > 0f) _screamCooldown -= Time.unscaledDeltaTime;
            if (_quietSplashCooldown > 0f) _quietSplashCooldown -= Time.unscaledDeltaTime;
            if (_lowPass != null)
            {
                _lowPass.cutoffFrequency = Mathf.Lerp(_lowPass.cutoffFrequency, _targetCutoff, Time.unscaledDeltaTime * 8f);
            }
            if (_waterLoopSource != null)
            {
                _waterLoopSource.volume = Mathf.MoveTowards(_waterLoopSource.volume, _targetWaterVol, Time.unscaledDeltaTime * 1.5f);
            }
            if (_skateSource != null)
            {
                _skateSource.volume = Mathf.MoveTowards(_skateSource.volume, _targetSkateVol, Time.unscaledDeltaTime * 2.2f);
            }
            if (_ambientSource != null)
            {
                _ambientSource.pitch = Mathf.Lerp(_ambientSource.pitch, _targetMusicPitch, Time.unscaledDeltaTime * 7f);
            }
        }

        private void LateUpdate()
        {
            _targetWindIntensity = _frameWindIntensity;
            _frameWindIntensity = 0f;

            float smoothTime = _targetWindIntensity > _windSmoothedIntensity ? 0.50f : 0.85f;
            _windSmoothedIntensity = Mathf.SmoothDamp(
                _windSmoothedIntensity,
                _targetWindIntensity,
                ref _windFadeVel,
                smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime);

            if (_windSmoothedIntensity < 0.001f && _targetWindIntensity <= 0f)
            {
                _windSmoothedIntensity = 0f;
                _windFadeVel = 0f;
            }

            if (_windSource != null && _windSource.clip != null)
            {
                float curved = Mathf.Pow(Mathf.Clamp01(_windSmoothedIntensity), 1.65f);
                _windSource.volume = curved * 0.72f * SfxVolume;
                _windSource.pitch = Mathf.Lerp(0.92f, 1.06f, _windSmoothedIntensity);
            }

            float targetPortalProx = _framePortalProx;
            _framePortalProx = 0f;
            float portalSmooth = targetPortalProx > _portalSmoothedProx ? 0.25f : 0.45f;
            _portalSmoothedProx = Mathf.SmoothDamp(
                _portalSmoothedProx,
                targetPortalProx,
                ref _portalFadeVel,
                portalSmooth,
                Mathf.Infinity,
                Time.unscaledDeltaTime);

            if (_portalSmoothedProx < 0.001f && targetPortalProx <= 0f)
            {
                _portalSmoothedProx = 0f;
                _portalFadeVel = 0f;
            }

            if (_portalBuzzSource != null && _portalBuzzSource.clip != null)
            {
                _portalBuzzSource.volume = Mathf.Pow(Mathf.Clamp01(_portalSmoothedProx), 1.4f) * 0.42f * SfxVolume;
            }
        }

        public void SetVolume(float v) => SetSfxVolume(v);

        public void SetMusicVolume(float v)
        {
            MusicVolume = Mathf.Clamp01(v);
            if (_ambientSource != null) _ambientSource.volume = MusicVolume * 0.45f;
            PlayerPrefs.SetFloat(MusicVolPrefKey, MusicVolume);
            PlayerPrefs.Save();
        }

        public void SetMusicPitch(float pitch) => _targetMusicPitch = Mathf.Clamp(pitch, 0.25f, 1.5f);

        public void SetSfxVolume(float v)
        {
            SfxVolume = Mathf.Clamp01(v);
            if (_sfxSource != null) _sfxSource.volume = SfxVolume * 0.85f;
            PlayerPrefs.SetFloat(SfxVolPrefKey, SfxVolume);
            PlayerPrefs.Save();
        }

        public void NextTrack()
        {
            if (_musicTracks == null || _musicTracks.Length == 0 || _ambientSource == null) return;
            _currentTrackIndex = (_currentTrackIndex + 1) % _musicTracks.Length;
            _ambientSource.clip = _musicTracks[_currentTrackIndex];
            _ambientSource.Play();
            UIManager.Instance?.ShowToast($"♫ {_musicTracks[_currentTrackIndex].name}");
        }

        public void SetUnderwaterAcoustic(bool submerged) => _targetCutoff = submerged ? 520f : 22000f;

        public void SetWaterProximity(float proximity01) => _targetWaterVol = Mathf.Clamp01(proximity01) * 0.28f * SfxVolume;

        public void ReportWindIntensity(float intensity01)
        {
            _frameWindIntensity = Mathf.Max(_frameWindIntensity, Mathf.Clamp01(intensity01));
        }

        public void ReportPortalProximity(float proximity01)
        {
            _framePortalProx = Mathf.Max(_framePortalProx, Mathf.Clamp01(proximity01));
        }

        public void PlayJump()
        {
            var clip = PickVariant(_customJumpClips, _jumpClip);
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = Random.Range(0.96f, 1.04f);
            _sfxSource.PlayOneShot(clip, 0.78f);
        }

        public void PlayLand()
        {
            var clip = PickVariant(_customLandClips, _landClip);
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = Random.Range(0.96f, 1.04f);
            _sfxSource.PlayOneShot(clip, 0.75f);
        }

        private static AudioClip PickVariant(AudioClip[] variants, AudioClip fallback)
        {
            if (variants != null && variants.Length > 0)
            {
                int idx = Random.Range(0, variants.Length);
                if (variants[idx] != null) return variants[idx];
                for (int i = 0; i < variants.Length; i++)
                {
                    if (variants[i] != null) return variants[i];
                }
            }
            return fallback;
        }

        public void PlayStep()
        {
            _sfxSource.pitch = Random.Range(0.92f, 1.08f);
            _sfxSource.PlayOneShot(_stepClip, 0.26f);
        }

        public void PlaySwimStroke()
        {
            _sfxSource.pitch = Random.Range(0.90f, 1.10f);
            _sfxSource.PlayOneShot(_swimClip, 0.44f);
        }

        public void PlaySplash(float intensity = 1f)
        {
            var clip = _waterSplashLoudClip != null ? _waterSplashLoudClip : _splashClip;
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = Random.Range(0.94f, 1.06f);
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(0.45f + intensity * 0.40f));
        }

        public void PlaySplashQuiet(float intensity = 0.5f)
        {
            if (_quietSplashCooldown > 0f) return;
            var clip = _waterSplashQuietClip != null ? _waterSplashQuietClip : _splashClip;
            if (clip == null || _sfxSource == null) return;
            _quietSplashCooldown = 0.22f;
            _sfxSource.pitch = Random.Range(0.92f, 1.08f);
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(0.28f + intensity * 0.25f));
        }

        public void PlaySwitch()
        {
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_switchClip, 0.75f);
        }

        public void PlayRelic()
        {
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_customRelicClip != null ? _customRelicClip : _relicClip, 0.90f);
        }

        public void PlayDeath()
        {
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_customDeathClip != null ? _customDeathClip : _deathClip, 0.95f);
            if (_customDeathGoreClip != null) _sfxSource.PlayOneShot(_customDeathGoreClip, 0.95f);
        }

        public void PlayDubstepDeathDrop()
        {
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_customDeathClip != null ? _customDeathClip : _dubstepDeathClip, 0.95f);
        }

        public void PlayWindScream()
        {
            ReportWindIntensity(1f);
        }

        public void PlayWin()
        {
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_customWinClip != null ? _customWinClip : _winClip, 0.95f);
        }

        public void PlayNukeRumble()
        {
            var clip = _customNukeClip != null ? _customNukeClip : _nukeRumbleClip;
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = Random.Range(0.95f, 1.05f);
            _sfxSource.PlayOneShot(clip, 0.72f);
        }

        public void PlayWeaponSwitch()
        {
            var clip = _weaponSwitchClip != null ? _weaponSwitchClip : _switchClip;
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(clip, 0.85f);
        }

        public void PlayPortalPlace()
        {
            var clip = _portalPlaceClip != null ? _portalPlaceClip : _switchClip;
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = Random.Range(0.96f, 1.04f);
            _sfxSource.PlayOneShot(clip, 0.85f);
        }

        public void PlayPortalTeleport()
        {
            var clip = _portalTeleportClip != null ? _portalTeleportClip : _switchClip;
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = Random.Range(0.95f, 1.05f);
            _sfxSource.PlayOneShot(clip, 0.90f);
        }

        public void PlaySceneTransition()
        {
            var clip = _sceneTransitionClip != null ? _sceneTransitionClip : _switchClip;
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(clip, 0.85f);
        }

        public void SetPushing(bool pushing)
        {
            if (_pushSource == null) return;
            _pushSource.volume = Mathf.MoveTowards(_pushSource.volume, pushing ? 0.32f * SfxVolume : 0f, Time.deltaTime * 4f);
        }

        public void SetSkating(bool skating) => _targetSkateVol = skating ? 0.55f * SfxVolume : 0f;

        private void GenerateClips()
        {
            _ambientClip = ProceduralAudioSynth.CreateWarmAmbientPad(6.0f);
            _jumpClip = ProceduralAudioSynth.CreateJumpWhoosh(0.18f, 0.40f);
            _landClip = ProceduralAudioSynth.CreateFilteredThud(0.11f, 0.45f, 110f);
            _stepClip = ProceduralAudioSynth.CreateMudFootstep(0.11f, 0.42f);
            _swimClip = ProceduralAudioSynth.CreateSwimStroke(0.24f, 0.45f);
            _pushClip = ProceduralAudioSynth.CreateFilteredNoiseLoop(1.5f, 0.28f, 0.90f);
            _splashClip = ProceduralAudioSynth.CreateWaterSplash(0.45f, 0.65f);
            _waterLoopClip = ProceduralAudioSynth.CreateFilteredNoiseLoop(2.5f, 0.22f, 0.94f);
            _switchClip = ProceduralAudioSynth.CreateMetallicClick(0.16f, 0.55f);
            _relicClip = ProceduralAudioSynth.CreateChord(new[] { 523.25f, 659.25f, 783.99f, 987.77f, 1174.66f }, 0.85f, 0.45f);
            _deathClip = ProceduralAudioSynth.CreateSweep(180f, 42f, 0.55f, 0.75f);
            _dubstepDeathClip = ProceduralAudioSynth.CreateDubstepDrop(2.2f, 0.85f);
            _screamClip = ProceduralAudioSynth.CreateWindScream(0.85f, 0.72f);
            _winClip = ProceduralAudioSynth.CreateArpeggio(new[] { 392f, 493.88f, 587.33f, 739.99f, 783.99f }, 1.1f, 0.5f);
            _nukeRumbleClip = ProceduralAudioSynth.CreateNukeRumble(2.2f, 0.65f);
        }
    }
}
