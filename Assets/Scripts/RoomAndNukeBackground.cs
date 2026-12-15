using UnityEngine;

namespace MonoPath
{
    public class RoomAndNukeBackground : MonoBehaviour
    {
        [SerializeField] public Transform[] rainDrops;
        [SerializeField] public SpriteRenderer rainAnimSr;
        [SerializeField] public Vector2 rainBoundsMin = new Vector2(-7.2f, -3.2f);
        [SerializeField] public Vector2 rainBoundsMax = new Vector2(7.2f, 4.8f);
        [SerializeField] public Transform sunGlow;
        [SerializeField] public SpriteRenderer[] sunBeams;
        [SerializeField] public Transform[] curtains;
        [SerializeField] public SpriteRenderer nukeFlash;
        [SerializeField] public Transform nukeRoot;
        [SerializeField] public SpriteRenderer nukeFireball;
        [SerializeField] public SpriteRenderer nukeStem;
        [SerializeField] public SpriteRenderer nukeCap;
        [SerializeField] public SpriteRenderer nukeCapSmoke;
        [SerializeField] public SpriteRenderer nukeWilsonRing;
        [SerializeField] public SpriteRenderer nukeGroundDust;
        [SerializeField] public SpriteRenderer nukeShockwave;

        private float _nextNukeTimer = 3.0f;
        private float _nukeElapsed = -1f;
        private const float NukeDuration = 9.0f;

        private Transform _missileRoot;
        private SpriteRenderer _missileExhaust;
        private Transform _missileContrail;
        private SpriteRenderer _missileContrailSr;
        private bool _missileFalling;
        private float _missileElapsed;
        private const float MissileFallDuration = 1.65f;
        private Vector3 _missileStartPos;
        private Vector3 _missileTargetPos;

        private float[] _curtainBaseScaleX;

        private void Start()
        {
            if (curtains != null && curtains.Length > 0)
            {
                _curtainBaseScaleX = new float[curtains.Length];
                for (int i = 0; i < curtains.Length; i++)
                    _curtainBaseScaleX[i] = curtains[i] != null ? curtains[i].localScale.x : 1f;
            }
            SetNukeAlpha(0f);
            if (nukeFlash != null)
            {
                var c = nukeFlash.color;
                c.a = 0f;
                nukeFlash.color = c;
            }
            BuildMissileVisual();
        }

        private void BuildMissileVisual()
        {
            Transform parent = (nukeRoot != null && nukeRoot.parent != null) ? nukeRoot.parent : transform;
            var rootGo = new GameObject("NukeMissile");
            rootGo.transform.SetParent(parent, false);
            _missileRoot = rootGo.transform;

            var bodyGo = new GameObject("Fuselage");
            bodyGo.transform.SetParent(_missileRoot, false);
            bodyGo.transform.localScale = new Vector3(0.14f, 0.56f, 1f);
            var bodySr = bodyGo.AddComponent<SpriteRenderer>();
            bodySr.sprite = ProceduralSprites.Square;
            bodySr.color = new Color(0.22f, 0.25f, 0.30f, 1f);
            bodySr.sortingOrder = -29;

            var noseGo = new GameObject("NoseCone");
            noseGo.transform.SetParent(_missileRoot, false);
            noseGo.transform.localPosition = new Vector3(0f, 0.36f, 0f);
            noseGo.transform.localScale = new Vector3(0.16f, 0.22f, 1f);
            var noseSr = noseGo.AddComponent<SpriteRenderer>();
            noseSr.sprite = ProceduralSprites.Triangle;
            noseSr.color = new Color(0.85f, 0.20f, 0.16f, 1f);
            noseSr.sortingOrder = -29;

            var finGo = new GameObject("TailFins");
            finGo.transform.SetParent(_missileRoot, false);
            finGo.transform.localPosition = new Vector3(0f, -0.24f, 0f);
            finGo.transform.localScale = new Vector3(0.28f, 0.12f, 1f);
            var finSr = finGo.AddComponent<SpriteRenderer>();
            finSr.sprite = ProceduralSprites.Triangle;
            finSr.color = new Color(0.15f, 0.17f, 0.21f, 1f);
            finSr.sortingOrder = -29;

            var exGo = new GameObject("ExhaustGlow");
            exGo.transform.SetParent(_missileRoot, false);
            exGo.transform.localPosition = new Vector3(0f, -0.44f, 0f);
            exGo.transform.localScale = new Vector3(0.32f, 0.55f, 1f);
            _missileExhaust = exGo.AddComponent<SpriteRenderer>();
            _missileExhaust.sprite = ProceduralSprites.Glow;
            _missileExhaust.color = new Color(2.0f, 1.05f, 0.35f, 0.9f);
            _missileExhaust.sortingOrder = -28;

            var trailGo = new GameObject("Contrail");
            trailGo.transform.SetParent(_missileRoot, false);
            trailGo.transform.localPosition = new Vector3(0f, -1.6f, 0f);
            trailGo.transform.localScale = new Vector3(0.16f, 2.6f, 1f);
            _missileContrail = trailGo.transform;
            _missileContrailSr = trailGo.AddComponent<SpriteRenderer>();
            _missileContrailSr.sprite = ProceduralSprites.Glow;
            _missileContrailSr.color = new Color(0.88f, 0.86f, 0.82f, 0.36f);
            _missileContrailSr.sortingOrder = -30;

            rootGo.SetActive(false);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            UpdateRain(dt);
            UpdateSun();
            UpdateCurtains();
            UpdateNuke(dt);
        }

        private void UpdateCurtains()
        {
            if (curtains == null) return;
            float t = Time.time;
            for (int i = 0; i < curtains.Length; i++)
            {
                if (curtains[i] == null) continue;
                float sway = Mathf.Sin(t * 1.1f + i * 0.85f) * 1.1f + Mathf.Sin(t * 0.52f + i * 1.7f) * 0.45f;
                curtains[i].localRotation = Quaternion.Euler(0f, 0f, sway);
                if (_curtainBaseScaleX != null && i < _curtainBaseScaleX.Length)
                {
                    Vector3 s = curtains[i].localScale;
                    s.x = _curtainBaseScaleX[i] * (1f + Mathf.Sin(t * 1.4f + i * 1.1f) * 0.035f);
                    curtains[i].localScale = s;
                }
            }
        }

        private void UpdateRain(float dt)
        {
            if (rainDrops == null) return;
            float w = rainBoundsMax.x - rainBoundsMin.x;
            float h = rainBoundsMax.y - rainBoundsMin.y;
            for (int i = 0; i < rainDrops.Length; i++)
            {
                var drop = rainDrops[i];
                if (drop == null) continue;
                Vector3 p = drop.localPosition;
                float speedScale = 0.85f + (i % 5) * 0.08f;
                p.x -= 4.5f * speedScale * dt;
                p.y -= 18.0f * speedScale * dt;
                if (p.y < rainBoundsMin.y) p.y += h;
                if (p.x < rainBoundsMin.x) p.x += w;
                drop.localPosition = p;
            }
        }

        private void UpdateSun()
        {
            float t = Time.time;
            if (sunGlow != null)
            {
                float s = 6.2f + Mathf.Sin(t * 0.9f) * 0.45f;
                sunGlow.localScale = new Vector3(s, s, 1f);
            }
            if (sunBeams != null)
            {
                for (int i = 0; i < sunBeams.Length; i++)
                {
                    if (sunBeams[i] == null) continue;
                    var c = sunBeams[i].color;
                    c.a = 0.11f + 0.035f * Mathf.Sin(t * 0.75f + i * 1.1f);
                    sunBeams[i].color = c;
                }
            }
        }

        private void UpdateNuke(float dt)
        {
            if (_missileFalling)
            {
                _missileElapsed += dt;
                float p = Mathf.Clamp01(_missileElapsed / MissileFallDuration);
                float eased = Mathf.Lerp(p, p * p, 0.55f);

                if (_missileRoot != null)
                {
                    _missileRoot.localPosition = Vector3.Lerp(_missileStartPos, _missileTargetPos, eased);
                }
                if (_missileExhaust != null)
                {
                    float flicker = 0.85f + 0.35f * Mathf.Sin(Time.time * 55f);
                    _missileExhaust.transform.localScale = new Vector3(0.28f * flicker, 0.50f * flicker, 1f);
                }
                if (_missileContrail != null)
                {
                    float len = Mathf.Lerp(1.2f, 4.2f, p);
                    _missileContrail.localPosition = new Vector3(0f, -0.4f - len * 0.5f, 0f);
                    _missileContrail.localScale = new Vector3(0.16f + p * 0.08f, len, 1f);
                }

                if (_missileElapsed >= MissileFallDuration)
                {
                    _missileFalling = false;
                    if (_missileRoot != null) _missileRoot.gameObject.SetActive(false);
                    DetonateNuke();
                }
                return;
            }

            if (_nukeElapsed < 0f)
            {
                _nextNukeTimer -= dt;
                if (_nextNukeTimer <= 0f)
                {
                    LaunchMissile();
                }
                return;
            }

            _nukeElapsed += dt;
            if (_nukeElapsed >= NukeDuration)
            {
                _nukeElapsed = -1f;
                _nextNukeTimer = Random.Range(8f, 14f);
                SetNukeAlpha(0f);
                if (nukeFlash != null)
                {
                    var fc = nukeFlash.color;
                    fc.a = 0f;
                    nukeFlash.color = fc;
                }
                return;
            }

            float e = _nukeElapsed;

            // 1. Blinding double-flash (0..0.55s)
            if (nukeFlash != null)
            {
                float flash1 = e < 0.18f ? Mathf.Lerp(0.85f, 0.25f, e / 0.18f) : 0f;
                float flash2 = (e >= 0.18f && e < 0.55f) ? Mathf.Lerp(0.65f, 0f, (e - 0.18f) / 0.37f) : 0f;
                var fc = nukeFlash.color;
                fc.a = Mathf.Max(flash1, flash2);
                nukeFlash.color = fc;
            }

            float fadeOut = e > 5.5f ? Mathf.Clamp01(1f - (e - 5.5f) / (NukeDuration - 5.5f)) : 1f;
            float riseP = Mathf.Clamp01(e / 5.5f);
            float easeOut = 1f - Mathf.Pow(1f - riseP, 2.3f);
            float driftUp = e > 5.5f ? (e - 5.5f) * 0.22f : 0f;

            // 2. Incandescent fireball rising & cooling into smoky orange core
            if (nukeFireball != null)
            {
                float burstP = Mathf.Clamp01(e / 0.7f);
                float fScale = e < 0.55f
                    ? Mathf.Lerp(0.6f, 2.8f, burstP)
                    : Mathf.Lerp(2.8f, 2.2f, riseP);
                nukeFireball.transform.localScale = new Vector3(fScale * 1.15f, fScale, 1f);
                nukeFireball.transform.localPosition = new Vector3(0f, Mathf.Lerp(0.35f, 3.6f, easeOut) + driftUp, 0f);
                Color hot = new Color(2.2f, 1.8f, 1.2f, fadeOut);
                Color mid = new Color(1.65f, 0.65f, 0.18f, fadeOut * 0.92f);
                Color cool = new Color(0.55f, 0.22f, 0.14f, fadeOut * 0.65f);
                nukeFireball.color = e < 2.0f
                    ? Color.Lerp(hot, mid, e / 2.0f)
                    : Color.Lerp(mid, cool, Mathf.Clamp01((e - 2.0f) / 3.5f));
            }

            // 3. Soft turbulent thermal stem
            if (nukeStem != null)
            {
                float stemH = Mathf.Lerp(0.3f, 4.4f, easeOut);
                float stemW = Mathf.Lerp(0.55f, 1.45f, easeOut);
                nukeStem.transform.localScale = new Vector3(stemW, stemH, 1f);
                nukeStem.transform.localPosition = new Vector3(0f, stemH * 0.45f + driftUp * 0.5f, 0f);
                Color sHot = new Color(1.25f, 0.62f, 0.24f, fadeOut * Mathf.Clamp01(e / 0.6f) * 0.85f);
                Color sSmoke = new Color(0.36f, 0.28f, 0.28f, fadeOut * 0.78f);
                nukeStem.color = Color.Lerp(sHot, sSmoke, Mathf.Clamp01(e / 3.5f));
            }

            // 4. Inner fiery toroidal cap + outer dark billowing smoke cap
            float capP = Mathf.Clamp01((e - 0.3f) / 5.0f);
            float capEase = 1f - Mathf.Pow(1f - capP, 2.1f);
            float capY = Mathf.Lerp(1.6f, 4.4f, easeOut) + driftUp;

            if (nukeCap != null)
            {
                float capW = Mathf.Lerp(1.2f, 5.2f, capEase);
                float capH = Mathf.Lerp(0.8f, 2.4f, capEase);
                nukeCap.transform.localScale = new Vector3(capW, capH, 1f);
                nukeCap.transform.localPosition = new Vector3(0f, capY, 0f);
                Color cHot = new Color(1.85f, 0.88f, 0.30f, fadeOut * Mathf.Clamp01(capP * 3f));
                Color cCool = new Color(0.95f, 0.40f, 0.18f, fadeOut * 0.78f);
                nukeCap.color = Color.Lerp(cHot, cCool, Mathf.Clamp01(capP * 1.25f));
            }

            if (nukeCapSmoke != null)
            {
                float smW = Mathf.Lerp(1.6f, 6.4f, capEase);
                float smH = Mathf.Lerp(1.0f, 3.0f, capEase);
                nukeCapSmoke.transform.localScale = new Vector3(smW, smH, 1f);
                nukeCapSmoke.transform.localPosition = new Vector3(0f, capY + 0.25f, 0f);
                nukeCapSmoke.color = new Color(0.28f, 0.22f, 0.22f, fadeOut * Mathf.Clamp01((e - 0.5f) / 1.5f) * 0.86f);
            }

            // 5. White Wilson condensation vapor ring mid-stem
            if (nukeWilsonRing != null)
            {
                float wP = Mathf.Clamp01((e - 0.45f) / 2.2f);
                float wW = Mathf.Lerp(1.2f, 6.2f, wP);
                nukeWilsonRing.transform.localScale = new Vector3(wW, 0.55f, 1f);
                nukeWilsonRing.transform.localPosition = new Vector3(0f, Mathf.Lerp(1.5f, 2.8f, wP), 0f);
                float wAlpha = e >= 0.45f && e < 2.65f ? Mathf.Sin(wP * Mathf.PI) * 0.72f : 0f;
                nukeWilsonRing.color = new Color(1.25f, 1.30f, 1.40f, wAlpha);
            }

            // 6. Horizon ground dust surge & blast shockwave
            if (nukeGroundDust != null)
            {
                float gdP = Mathf.Clamp01(e / 4.5f);
                nukeGroundDust.transform.localScale = new Vector3(Mathf.Lerp(1.5f, 9.5f, 1f - Mathf.Pow(1f - gdP, 2f)), 1.15f, 1f);
                nukeGroundDust.transform.localPosition = new Vector3(0f, 0.1f, 0f);
                nukeGroundDust.color = new Color(0.55f, 0.36f, 0.28f, fadeOut * Mathf.Clamp01(e / 0.5f) * 0.75f);
            }

            if (nukeShockwave != null)
            {
                float swP = Mathf.Clamp01(e / 1.6f);
                float swW = Mathf.Lerp(0.8f, 13.5f, 1f - Mathf.Pow(1f - swP, 2f));
                nukeShockwave.transform.localScale = new Vector3(swW, 0.75f, 1f);
                nukeShockwave.transform.localPosition = new Vector3(0f, 0.18f, 0f);
                nukeShockwave.color = new Color(1.5f, 1.05f, 0.70f, (1f - swP) * 0.72f);
            }
        }

        private void LaunchMissile()
        {
            float impactX = Random.Range(-5.0f, 4.5f);
            if (nukeRoot != null)
            {
                nukeRoot.localPosition = new Vector3(impactX, -2.2f, 0f);
                float randScale = Random.Range(1.05f, 1.45f);
                nukeRoot.localScale = new Vector3(randScale, randScale, 1f);
            }

            _missileTargetPos = new Vector3(impactX, -2.0f, 0f);
            _missileStartPos = new Vector3(impactX + Random.Range(-3.2f, 3.2f), 9.8f, 0f);
            _missileElapsed = 0f;
            _missileFalling = true;

            if (_missileRoot != null)
            {
                Vector2 dir = ((Vector2)(_missileTargetPos - _missileStartPos)).normalized;
                float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                _missileRoot.localPosition = _missileStartPos;
                _missileRoot.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
                _missileRoot.gameObject.SetActive(true);
            }
        }

        private void DetonateNuke()
        {
            _nukeElapsed = 0f;
            AudioManager.Instance?.PlayNukeRumble();
        }

        private void SetNukeAlpha(float a)
        {
            if (nukeFireball != null) { var c = nukeFireball.color; c.a = a; nukeFireball.color = c; }
            if (nukeStem != null) { var c = nukeStem.color; c.a = a; nukeStem.color = c; }
            if (nukeCap != null) { var c = nukeCap.color; c.a = a; nukeCap.color = c; }
            if (nukeCapSmoke != null) { var c = nukeCapSmoke.color; c.a = a; nukeCapSmoke.color = c; }
            if (nukeWilsonRing != null) { var c = nukeWilsonRing.color; c.a = a; nukeWilsonRing.color = c; }
            if (nukeGroundDust != null) { var c = nukeGroundDust.color; c.a = a; nukeGroundDust.color = c; }
            if (nukeShockwave != null) { var c = nukeShockwave.color; c.a = a; nukeShockwave.color = c; }
        }
    }
}
