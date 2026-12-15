using System.Collections.Generic;
using UnityEngine;

namespace MonoPath
{
    /// <summary>
    /// Realistic 2D dismemberment, arterial spray jets, rebound spatter, wall rivulets, and coagulating floor puddles.
    /// </summary>
    public class BloodBurst2D : MonoBehaviour
    {
        private enum SurfaceType
        {
            None,
            Floor,
            Wall,
            Ceiling
        }

        private struct Droplet
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public Vector2 Velocity;
            public float Size;
            public float DragPerStep;
            public bool CanRebound;
            public bool Stuck;
            public SurfaceType Surface;
            public Color FreshColor;
            public float LandAge;
            public float FlowSpeed;
            public float SpreadWidth;
            public float TargetSpreadWidth;
            public float FloorY;
            public float WallNormalX;
            public float WallSlideSpeed;
            public float StretchY;
            public float DripTimer;
            public bool EdgeTrickled;
        }

        private struct Trickle
        {
            public Transform Streak;
            public SpriteRenderer StreakSr;
            public Transform Bead;
            public SpriteRenderer BeadSr;
            public Vector3 TopOrigin;
            public float Length;
            public float MaxLength;
            public float Speed;
            public float Width;
            public Color FreshColor;
            public float Age;
            public float DripTimer;
            public bool CanDripOff;
            public bool Stopped;
        }

        private struct BodyChunk
        {
            public Transform Transform;
            public Vector2 Velocity;
            public float AngularVelocity;
            public float Radius;
            public float DripTimer;
            public float DripDuration;
            public bool Resting;
        }

        private struct MistPuff
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public Vector2 Drift;
            public float StartScale;
            public float EndScale;
            public float Age;
            public float Duration;
        }

        private static readonly Color[] BloodPalette =
        {
            new Color(0.561f, 0.027f, 0.047f, 1f), // #8F070C arterial
            new Color(0.420f, 0.016f, 0.031f, 1f), // #6B0408 deep crimson
            new Color(0.302f, 0.008f, 0.020f, 1f), // #4D0205 venous
            new Color(0.200f, 0.004f, 0.012f, 1f)  // #330103 dark clot
        };

        private static readonly Color CoagulatedColor = new Color(0.149f, 0.004f, 0.012f, 1f); // #260103

        private const int MistCount = 3;
        private const float Gravity = -24f;
        private const float DefaultDragPerStep = 0.985f;
        private const float TrailDuration = 0.65f;
        private const float TrailInterval = 0.035f;
        private const float CoagulateDuration = 2.5f;
        private const float ActiveDripDuration = 7.5f;

        private static Sprite _tearSprite;
        private static Sprite _splatSprite;
        private static Sprite _poolSprite;

        private readonly List<Droplet> _droplets = new List<Droplet>(220);
        private readonly List<BodyChunk> _chunks = new List<BodyChunk>(8);
        private readonly List<Trickle> _trickles = new List<Trickle>(32);
        private readonly List<MistPuff> _mists = new List<MistPuff>(MistCount);
        private readonly List<Sprite> _runtimeSprites = new List<Sprite>(8);

        private Vector3 _origin;
        private Transform _followBody;
        private float _trailTimer;
        private float _trailEmitAccum;
        private float _lifeTimer;

        private static Sprite TearSprite
        {
            get
            {
                if (_tearSprite == null) _tearSprite = CreateTearSprite();
                return _tearSprite;
            }
        }

        private static Sprite SplatSprite
        {
            get
            {
                if (_splatSprite == null) _splatSprite = CreateSplatSprite();
                return _splatSprite;
            }
        }

        private static Sprite PoolSprite
        {
            get
            {
                if (_poolSprite == null) _poolSprite = CreatePoolSprite();
                return _poolSprite;
            }
        }

        /// <summary>
        /// Spawns a blood burst without sprite dismemberment (fallback).
        /// </summary>
        public static void Spawn(Vector3 origin, Transform followBody, Vector2 inheritVelocity)
        {
            var go = new GameObject("BloodBurst2D");
            go.transform.position = origin;
            var burst = go.AddComponent<BloodBurst2D>();
            burst.Init(origin, followBody, null, 1, false, inheritVelocity);
        }

        /// <summary>
        /// Spawns character dismemberment chunks and realistic blood spray/puddles from <paramref name="sourceSprite"/>.
        /// </summary>
        public static void Spawn(Vector3 origin, SpriteRenderer sourceSprite, int facing, bool isHorizontalPose, Vector2 inheritVelocity)
        {
            var go = new GameObject("BloodBurst2D");
            go.transform.position = origin;
            var burst = go.AddComponent<BloodBurst2D>();
            burst.Init(origin, null, sourceSprite, facing == 0 ? 1 : facing, isHorizontalPose, inheritVelocity);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _runtimeSprites.Count; i++)
            {
                if (_runtimeSprites[i] != null) Destroy(_runtimeSprites[i]);
            }
            _runtimeSprites.Clear();
        }

        private void Init(Vector3 origin, Transform followBody, SpriteRenderer sourceSprite, int facing, bool isHorizontalPose, Vector2 inheritVelocity)
        {
            _origin = origin;
            _followBody = followBody;
            _trailTimer = followBody != null ? TrailDuration : 0f;

            SpawnDismemberedChunks(origin, sourceSprite, facing, isHorizontalPose, inheritVelocity);
            SpawnArterialJets(origin, facing, inheritVelocity);
            SpawnAerosolAndGlobs(origin, inheritVelocity);
            SeedCentralFloorPool(origin);
            SpawnAerosolMist(origin);
        }

        private void SpawnArterialJets(Vector3 origin, int facing, Vector2 inheritVelocity)
        {
            float baseAngle = facing >= 0 ? 0.55f : Mathf.PI - 0.55f;
            float[] jetAngles =
            {
                baseAngle + Random.Range(-0.22f, 0.22f),
                Mathf.PI * 0.5f + Random.Range(-0.35f, 0.35f),
                Mathf.PI - baseAngle + Random.Range(-0.30f, 0.30f)
            };

            for (int j = 0; j < jetAngles.Length; j++)
            {
                int count = Random.Range(8, 11);
                float jetDir = jetAngles[j];
                for (int i = 0; i < count; i++)
                {
                    float spread = Random.Range(-0.14f, 0.14f);
                    float a = jetDir + spread;
                    float speed = Mathf.Lerp(4.5f, 12.5f, (float)i / (count - 1)) * Random.Range(0.88f, 1.12f);
                    Vector2 vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed + inheritVelocity * 0.35f;
                    float size = Random.Range(0.085f, 0.16f);
                    SpawnDroplet(origin + (Vector3)(Random.insideUnitCircle * 0.10f), vel, size, DefaultDragPerStep, i > count / 2);
                }
            }
        }

        private void SpawnAerosolAndGlobs(Vector3 origin, Vector2 inheritVelocity)
        {
            // Fine aerosol micro-droplets with stronger air drag.
            for (int i = 0; i < 24; i++)
            {
                float a = Random.Range(0f, Mathf.PI * 2f);
                float speed = Random.Range(2.0f, 8.2f);
                Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a) + 0.35f).normalized;
                Vector2 vel = dir * speed + inheritVelocity * 0.25f;
                SpawnDroplet(origin + (Vector3)(Random.insideUnitCircle * 0.18f), vel, Random.Range(0.03f, 0.075f), 0.94f, false);
            }

            // Heavy globs that burst into rebound micro-spatter upon floor impact.
            for (int i = 0; i < 14; i++)
            {
                float a = Random.Range(0f, Mathf.PI * 2f);
                float speed = Random.Range(3.2f, 9.6f);
                Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a) + 0.50f).normalized;
                Vector2 vel = dir * speed + inheritVelocity * 0.40f;
                SpawnDroplet(origin + (Vector3)(Random.insideUnitCircle * 0.14f), vel, Random.Range(0.11f, 0.19f), 0.99f, true);
            }
        }

        private void SeedCentralFloorPool(Vector3 origin)
        {
            if (!TryFindSolidHit(origin, Vector2.down, 4.5f, out var floorHit) || floorHit.normal.y <= 0.6f)
                return;

            float[] poolFlows = { -0.95f, 0.95f, -0.35f, 0.35f };
            for (int i = 0; i < poolFlows.Length; i++)
            {
                float poolSize = Random.Range(0.15f, 0.24f);
                float targetW = Random.Range(1.6f, 2.8f);
                float initW = poolSize * 2.4f;
                float floorY = floorHit.point.y + 0.015f;
                Vector3 poolPos = new Vector3(floorHit.point.x + Random.Range(-0.18f, 0.18f), floorY, 0f);

                var go = new GameObject("BloodFloorPool");
                go.transform.SetParent(transform, false);
                go.transform.position = poolPos;
                go.transform.localScale = new Vector3(initW, Mathf.Max(0.04f, poolSize * 0.46f), 1f);

                Color fresh = BloodPalette[(i + 1) % BloodPalette.Length];
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = PoolSprite;
                sr.color = fresh;
                sr.sortingOrder = 7;

                _droplets.Add(new Droplet
                {
                    Transform = go.transform,
                    Renderer = sr,
                    Velocity = Vector2.zero,
                    Size = poolSize,
                    DragPerStep = DefaultDragPerStep,
                    CanRebound = false,
                    Stuck = true,
                    Surface = SurfaceType.Floor,
                    FreshColor = fresh,
                    LandAge = 0f,
                    FlowSpeed = poolFlows[i],
                    SpreadWidth = initW,
                    TargetSpreadWidth = targetW,
                    FloorY = floorY
                });
            }

            // Seed staggered rivulets trickling down the front face of the floor block.
            float floorYTop = floorHit.point.y + 0.015f;
            for (int i = 0; i < 7; i++)
            {
                float tx = floorHit.point.x + Random.Range(-0.95f, 0.95f);
                if (!HasFloorAt(tx, floorYTop)) continue;
                SpawnTrickle(
                    new Vector3(tx, floorYTop, 0f),
                    Random.Range(0.03f, 0.065f),
                    Random.Range(0.35f, 1.65f),
                    Random.Range(0.25f, 0.75f),
                    BloodPalette[i % BloodPalette.Length],
                    false);
            }
        }

        private void SpawnAerosolMist(Vector3 origin)
        {
            for (int i = 0; i < MistCount; i++)
            {
                var puffGo = new GameObject("BloodMist");
                puffGo.transform.SetParent(transform, false);
                puffGo.transform.position = origin + (Vector3)(Random.insideUnitCircle * 0.20f);
                float startScale = Random.Range(0.42f, 0.62f);
                puffGo.transform.localScale = new Vector3(startScale, startScale, 1f);

                var sr = puffGo.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralSprites.Glow;
                sr.color = new Color(0.32f, 0.012f, 0.024f, 0.30f);
                sr.sortingOrder = 8;

                _mists.Add(new MistPuff
                {
                    Transform = puffGo.transform,
                    Renderer = sr,
                    Drift = Random.insideUnitCircle * 0.7f + Vector2.up * 0.3f,
                    StartScale = startScale,
                    EndScale = Random.Range(1.25f, 1.75f),
                    Age = 0f,
                    Duration = Random.Range(0.32f, 0.44f)
                });
            }
        }

        private void SpawnDismemberedChunks(Vector3 origin, SpriteRenderer sourceSprite, int facing, bool isHorizontalPose, Vector2 inheritVelocity)
        {
            if (sourceSprite == null || sourceSprite.sprite == null || sourceSprite.sprite.texture == null)
                return;

            Sprite src = sourceSprite.sprite;
            Texture2D tex = src.texture;
            float ppu = src.pixelsPerUnit > 0f ? src.pixelsPerUnit : 72f;
            Rect srcRect = src.rect;

            int cols = isHorizontalPose ? 3 : 2;
            int rows = isHorizontalPose ? 2 : 3;
            float minX = srcRect.x + (isHorizontalPose ? 8f : 16f);
            float maxX = srcRect.x + (isHorizontalPose ? 120f : 112f);
            float minY = srcRect.y + (isHorizontalPose ? 28f : 4f);
            float maxY = srcRect.y + (isHorizontalPose ? 100f : 104f);

            float cellW = (maxX - minX) / cols;
            float cellH = (maxY - minY) / rows;
            Vector2 spriteCenterPx = srcRect.center;
            Vector3 spriteWorldPos = sourceSprite.transform.position;
            Quaternion spriteRot = sourceSprite.transform.rotation;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Rect subRect = new Rect(minX + c * cellW, minY + r * cellH, cellW, cellH);
                    Sprite chunkSprite = Sprite.Create(tex, subRect, new Vector2(0.5f, 0.5f), ppu);
                    _runtimeSprites.Add(chunkSprite);

                    Vector2 localPx = subRect.center - spriteCenterPx;
                    Vector3 localWorldOffset = new Vector3((localPx.x / ppu) * facing, localPx.y / ppu, 0f);
                    Vector3 chunkPos = spriteWorldPos + (spriteRot * localWorldOffset);

                    var chunkGo = new GameObject($"BodyChunk_{r}_{c}");
                    chunkGo.transform.SetParent(transform, false);
                    chunkGo.transform.position = chunkPos;
                    chunkGo.transform.rotation = spriteRot;
                    chunkGo.transform.localScale = new Vector3(facing, 1f, 1f);

                    var sr = chunkGo.AddComponent<SpriteRenderer>();
                    sr.sprite = chunkSprite;
                    sr.sortingOrder = 8;

                    var stumpGo = new GameObject("Stump");
                    stumpGo.transform.SetParent(chunkGo.transform, false);
                    float cutDirX = c < cols * 0.5f ? 0.10f : -0.10f;
                    float cutDirY = r < rows * 0.5f ? 0.10f : -0.10f;
                    stumpGo.transform.localPosition = new Vector3(cutDirX, cutDirY, 0f);
                    float stumpSize = Random.Range(0.14f, 0.21f);
                    stumpGo.transform.localScale = new Vector3(stumpSize, stumpSize, 1f);
                    var stumpSr = stumpGo.AddComponent<SpriteRenderer>();
                    stumpSr.sprite = SplatSprite;
                    stumpSr.color = BloodPalette[2];
                    stumpSr.sortingOrder = 7;

                    Vector2 outward = ((Vector2)(chunkPos - origin));
                    if (outward.sqrMagnitude < 0.001f)
                        outward = Random.insideUnitCircle.normalized;
                    else
                        outward.Normalize();

                    Vector2 launchDir = (outward + Vector2.up * Random.Range(0.45f, 0.95f) + Random.insideUnitCircle * 0.25f).normalized;
                    float speed = Random.Range(3.0f, 8.5f);
                    Vector2 vel = launchDir * speed + inheritVelocity * 0.4f;

                    _chunks.Add(new BodyChunk
                    {
                        Transform = chunkGo.transform,
                        Velocity = vel,
                        AngularVelocity = Random.Range(-560f, 560f),
                        Radius = Mathf.Min(cellW, cellH) / ppu * 0.34f,
                        DripTimer = Random.Range(0.02f, 0.06f),
                        DripDuration = 2.6f,
                        Resting = false
                    });
                }
            }
        }

        private void SpawnDroplet(Vector3 pos, Vector2 velocity, float size, float dragPerStep = DefaultDragPerStep, bool canRebound = false)
        {
            var go = new GameObject("BloodDroplet");
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(size, size, 1f);

            Color fresh = BloodPalette[Random.Range(0, BloodPalette.Length)];
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = TearSprite;
            sr.color = fresh;
            sr.sortingOrder = 9;

            _droplets.Add(new Droplet
            {
                Transform = go.transform,
                Renderer = sr,
                Velocity = velocity,
                Size = size,
                DragPerStep = dragPerStep,
                CanRebound = canRebound,
                Stuck = false,
                Surface = SurfaceType.None,
                FreshColor = fresh
            });
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            _lifeTimer += dt;

            UpdateTrail(dt);
            UpdateChunks(dt);
            UpdateMist(dt);
            UpdateDroplets(dt);
            UpdateTrickles(dt);
        }

        private void UpdateTrail(float dt)
        {
            if (_followBody == null || _trailTimer <= 0f) return;

            _trailTimer -= dt;
            _trailEmitAccum += dt;
            while (_trailEmitAccum >= TrailInterval)
            {
                _trailEmitAccum -= TrailInterval;
                Vector3 pos = _followBody.position + (Vector3)(Random.insideUnitCircle * 0.14f);
                Vector2 vel = Random.insideUnitCircle * 1.6f + Vector2.up * Random.Range(0.4f, 1.8f);
                SpawnDroplet(pos, vel, Random.Range(0.06f, 0.13f));
            }
        }

        private void UpdateChunks(float dt)
        {
            for (int i = 0; i < _chunks.Count; i++)
            {
                var ch = _chunks[i];
                if (ch.Transform == null) continue;

                if (ch.DripDuration > 0f)
                {
                    ch.DripDuration -= dt;
                    ch.DripTimer -= dt;
                    if (ch.DripTimer <= 0f)
                    {
                        ch.DripTimer = ch.Resting ? Random.Range(0.14f, 0.22f) : Random.Range(0.045f, 0.065f);
                        Vector3 dripPos = ch.Transform.position + new Vector3(Random.Range(-0.10f, 0.10f), -0.05f, 0f);
                        Vector2 dripVel = ch.Resting
                            ? new Vector2(Random.Range(-0.35f, 0.35f), Random.Range(-0.4f, -1.2f))
                            : ch.Velocity * 0.25f + Random.insideUnitCircle * 0.8f;
                        SpawnDroplet(dripPos, dripVel, Random.Range(0.05f, 0.11f));
                    }
                }

                if (ch.Resting)
                {
                    _chunks[i] = ch;
                    continue;
                }

                ch.Velocity.y += Gravity * dt;
                Vector2 pos = ch.Transform.position;
                Vector2 step = ch.Velocity * dt;
                float dist = step.magnitude;

                if (dist > 0.0005f && TryFindSolidHit(pos, step / dist, dist + ch.Radius, out var hit))
                {
                    float impactSpeed = ch.Velocity.magnitude;
                    ch.Transform.position = hit.point + hit.normal * ch.Radius;

                    if (impactSpeed > 2.2f)
                    {
                        int splashCount = Random.Range(3, 5);
                        for (int s = 0; s < splashCount; s++)
                        {
                            Vector2 sDir = (hit.normal + Random.insideUnitCircle * 0.75f).normalized;
                            SpawnDroplet(hit.point + hit.normal * 0.03f, sDir * Random.Range(1.5f, 4.5f), Random.Range(0.05f, 0.12f));
                        }
                    }

                    Vector2 reflected = Vector2.Reflect(ch.Velocity, hit.normal);
                    ch.Velocity = reflected * 0.42f;
                    ch.Velocity.x *= 0.68f;
                    ch.AngularVelocity *= 0.55f;

                    if (hit.normal.y > 0.6f && ch.Velocity.magnitude < 1.1f)
                    {
                        ch.Velocity = Vector2.zero;
                        ch.AngularVelocity = 0f;
                        ch.Resting = true;
                    }
                }
                else
                {
                    ch.Transform.position = pos + step;
                    ch.Transform.Rotate(0f, 0f, ch.AngularVelocity * dt);
                }

                _chunks[i] = ch;
            }
        }

        private void UpdateMist(float dt)
        {
            for (int i = 0; i < _mists.Count; i++)
            {
                var m = _mists[i];
                if (m.Transform == null || m.Age >= m.Duration) continue;

                m.Age += dt;
                float t = Mathf.Clamp01(m.Age / m.Duration);
                float scale = Mathf.Lerp(m.StartScale, m.EndScale, t);
                m.Transform.position += (Vector3)(m.Drift * dt);
                m.Transform.localScale = new Vector3(scale, scale, 1f);

                Color c = m.Renderer.color;
                c.a = Mathf.Lerp(0.30f, 0f, t * t);
                m.Renderer.color = c;
                _mists[i] = m;
            }
        }

        private void UpdateDroplets(float dt)
        {
            float floorViscousDrag = Mathf.Pow(0.955f, dt * 60f);

            // Iterate using current count so rebound droplets spawned mid-frame update cleanly next frame.
            int count = _droplets.Count;
            for (int i = 0; i < count; i++)
            {
                var d = _droplets[i];
                if (d.Transform == null) continue;

                if (d.Stuck)
                {
                    d.LandAge += dt;
                    float clotT = Mathf.Clamp01(d.LandAge / CoagulateDuration);
                    d.Renderer.color = Color.Lerp(d.FreshColor, CoagulatedColor, clotT);

                    if (d.Surface == SurfaceType.Floor)
                    {
                        UpdateFloorDroplet(ref d, dt, floorViscousDrag);
                    }
                    else if (d.Surface == SurfaceType.Wall)
                    {
                        UpdateWallDroplet(ref d, dt);
                    }
                    else if (d.Surface == SurfaceType.Ceiling)
                    {
                        UpdateCeilingDroplet(ref d, dt);
                    }
                    _droplets[i] = d;
                    continue;
                }

                float drag = Mathf.Pow(d.DragPerStep, dt * 60f);
                d.Velocity.y += Gravity * dt;
                d.Velocity *= drag;

                Vector2 pos = d.Transform.position;
                Vector2 step = d.Velocity * dt;
                float dist = step.magnitude;

                if (dist > 0.0005f && TryFindSolidHit(pos, step / dist, dist, out var hit))
                {
                    float impactSpeed = d.Velocity.magnitude;
                    d.Stuck = true;
                    d.LandAge = 0f;
                    d.Velocity = Vector2.zero;
                    d.Renderer.sortingOrder = 7;

                    if (hit.normal.y > 0.6f)
                    {
                        if (d.CanRebound && impactSpeed > 3.5f)
                        {
                            int reboundCount = Random.Range(2, 4);
                            for (int r = 0; r < reboundCount; r++)
                            {
                                Vector2 rDir = (Vector2.up * Random.Range(0.7f, 1.2f) + new Vector2(Random.Range(-0.9f, 0.9f), 0f)).normalized;
                                SpawnDroplet(hit.point + Vector2.up * 0.03f, rDir * Random.Range(1.4f, 3.6f), Random.Range(0.035f, 0.065f), 0.96f, false);
                            }
                        }

                        d.Surface = SurfaceType.Floor;
                        d.Renderer.sprite = PoolSprite;
                        d.FloorY = hit.point.y + 0.015f;
                        float flowDir = Mathf.Abs(d.Velocity.x) > 0.25f
                            ? Mathf.Sign(d.Velocity.x)
                            : (hit.point.x >= _origin.x ? 1f : -1f);
                        d.FlowSpeed = flowDir * Random.Range(0.55f, 1.85f);
                        d.SpreadWidth = d.Size * 2.2f;
                        d.TargetSpreadWidth = d.Size * Random.Range(5.0f, 9.0f);
                        d.Transform.position = new Vector3(hit.point.x, d.FloorY, 0f);
                        d.Transform.localRotation = Quaternion.identity;
                        d.Transform.localScale = new Vector3(d.SpreadWidth, Mathf.Max(0.035f, d.Size * 0.45f), 1f);
                        if (d.Size > 0.09f && Random.value < 0.45f)
                        {
                            SpawnTrickle(
                                new Vector3(hit.point.x, d.FloorY, 0f),
                                Random.Range(0.025f, 0.055f),
                                Random.Range(0.28f, 1.25f),
                                Random.Range(0.22f, 0.65f),
                                d.FreshColor,
                                false);
                        }
                    }
                    else if (Mathf.Abs(hit.normal.x) > 0.5f)
                    {
                        d.Surface = SurfaceType.Wall;
                        d.Renderer.sprite = SplatSprite;
                        d.WallNormalX = Mathf.Sign(hit.normal.x);
                        d.WallSlideSpeed = Random.Range(0.25f, 0.85f);
                        d.StretchY = d.Size * 2.1f;
                        d.DripTimer = Random.Range(0.35f, 0.85f);
                        d.Transform.position = hit.point + hit.normal * 0.02f;
                        d.Transform.localRotation = Quaternion.identity;
                        d.Transform.localScale = new Vector3(d.Size * 0.85f, d.StretchY, 1f);
                        SpawnTrickle(
                            hit.point + hit.normal * 0.02f,
                            Random.Range(0.028f, 0.058f),
                            Random.Range(0.50f, 1.80f),
                            Random.Range(0.30f, 0.80f),
                            d.FreshColor,
                            true);
                    }
                    else if (hit.normal.y < -0.5f)
                    {
                        d.Surface = SurfaceType.Ceiling;
                        d.Renderer.sprite = SplatSprite;
                        d.DripTimer = Random.Range(0.25f, 0.55f);
                        d.Transform.position = hit.point + hit.normal * 0.02f;
                        d.Transform.localRotation = Quaternion.identity;
                        d.Transform.localScale = new Vector3(d.Size * 2.0f, d.Size * 0.70f, 1f);
                    }
                    else
                    {
                        d.Surface = SurfaceType.None;
                        d.Renderer.sprite = SplatSprite;
                        d.Transform.position = hit.point + hit.normal * 0.02f;
                        float surfAngle = Mathf.Atan2(hit.normal.y, hit.normal.x) * Mathf.Rad2Deg - 90f;
                        d.Transform.localRotation = Quaternion.Euler(0f, 0f, surfAngle);
                        d.Transform.localScale = new Vector3(d.Size * 2.1f, d.Size * 0.75f, 1f);
                    }

                    _droplets[i] = d;
                    continue;
                }

                d.Transform.position = pos + step;
                float speed = d.Velocity.magnitude;
                if (speed > 0.1f)
                {
                    float angleDeg = Mathf.Atan2(d.Velocity.y, d.Velocity.x) * Mathf.Rad2Deg;
                    d.Transform.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
                    float stretch = Mathf.Clamp(1f + speed * 0.09f, 1f, 2.4f);
                    d.Transform.localScale = new Vector3(d.Size * stretch, d.Size * 0.85f, 1f);
                }

                _droplets[i] = d;
            }
        }

        private void UpdateFloorDroplet(ref Droplet d, float dt, float viscousDrag)
        {
            float nextWidth = Mathf.Lerp(d.SpreadWidth, d.TargetSpreadWidth, 1f - Mathf.Exp(-2.2f * dt));
            float posX = d.Transform.position.x;
            float candidateHalfW = nextWidth * 0.5f;
            if (HasFloorAt(posX - candidateHalfW, d.FloorY) && HasFloorAt(posX + candidateHalfW, d.FloorY))
            {
                d.SpreadWidth = nextWidth;
            }

            if (Mathf.Abs(d.FlowSpeed) > 0.01f)
            {
                float stepX = d.FlowSpeed * dt;
                float flowDir = Mathf.Sign(d.FlowSpeed);
                float nextX = posX + stepX;
                float edgeX = nextX + flowDir * (d.SpreadWidth * 0.5f);

                bool blockedByWall = TryFindSolidHit(new Vector2(posX, d.FloorY + 0.04f), new Vector2(flowDir, 0f), Mathf.Abs(stepX) + d.SpreadWidth * 0.5f, out _);
                if (!blockedByWall && HasFloorAt(edgeX, d.FloorY))
                {
                    d.Transform.position = new Vector3(nextX, d.FloorY, 0f);
                    d.FlowSpeed *= viscousDrag;
                }
                else
                {
                    if (!blockedByWall && !d.EdgeTrickled)
                    {
                        d.EdgeTrickled = true;
                        Vector3 rimPos = new Vector3(posX + flowDir * (d.SpreadWidth * 0.45f), d.FloorY, 0f);
                        SpawnTrickle(rimPos, Random.Range(0.03f, 0.06f), Random.Range(0.45f, 1.50f), Random.Range(0.32f, 0.78f), d.FreshColor, true);
                        SpawnDroplet(rimPos + new Vector3(flowDir * 0.05f, -0.02f, 0f), new Vector2(flowDir * 0.35f, -0.7f), Random.Range(0.045f, 0.085f));
                    }
                    d.FlowSpeed = 0f;
                }
            }

            d.Transform.localScale = new Vector3(d.SpreadWidth, Mathf.Max(0.035f, d.Size * 0.45f), 1f);
        }

        private void SpawnTrickle(Vector3 topOrigin, float width, float maxLength, float speed, Color freshColor, bool canDripOff)
        {
            const float initLen = 0.04f;

            var streakGo = new GameObject("BloodTrickle");
            streakGo.transform.SetParent(transform, false);
            streakGo.transform.position = new Vector3(topOrigin.x, topOrigin.y - initLen * 0.5f, 0f);
            streakGo.transform.localScale = new Vector3(width, initLen, 1f);
            var streakSr = streakGo.AddComponent<SpriteRenderer>();
            streakSr.sprite = ProceduralSprites.Square;
            streakSr.color = freshColor;
            streakSr.sortingOrder = 7;

            var beadGo = new GameObject("BloodTrickleBead");
            beadGo.transform.SetParent(transform, false);
            beadGo.transform.position = new Vector3(topOrigin.x, topOrigin.y - initLen, 0f);
            beadGo.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
            float beadSize = width * 2.1f;
            beadGo.transform.localScale = new Vector3(beadSize, beadSize * 0.9f, 1f);
            var beadSr = beadGo.AddComponent<SpriteRenderer>();
            beadSr.sprite = TearSprite;
            beadSr.color = freshColor;
            beadSr.sortingOrder = 7;

            _trickles.Add(new Trickle
            {
                Streak = streakGo.transform,
                StreakSr = streakSr,
                Bead = beadGo.transform,
                BeadSr = beadSr,
                TopOrigin = topOrigin,
                Length = initLen,
                MaxLength = maxLength,
                Speed = speed,
                Width = width,
                FreshColor = freshColor,
                Age = 0f,
                DripTimer = canDripOff ? Random.Range(0.25f, 0.65f) : 0f,
                CanDripOff = canDripOff,
                Stopped = false
            });
        }

        private void UpdateTrickles(float dt)
        {
            float viscousDrag = Mathf.Pow(0.985f, dt * 60f);

            for (int i = 0; i < _trickles.Count; i++)
            {
                var tr = _trickles[i];
                if (tr.Streak == null || tr.Bead == null) continue;

                tr.Age += dt;
                Color clot = Color.Lerp(tr.FreshColor, CoagulatedColor, Mathf.Clamp01(tr.Age / 3.0f));
                tr.StreakSr.color = clot;
                tr.BeadSr.color = clot;

                if (!tr.Stopped)
                {
                    float step = tr.Speed * dt;
                    if (tr.CanDripOff && TryFindSolidHit(new Vector2(tr.TopOrigin.x, tr.TopOrigin.y - tr.Length), Vector2.down, step + 0.04f, out _))
                    {
                        tr.Stopped = true;
                    }
                    else
                    {
                        tr.Length = Mathf.Min(tr.MaxLength, tr.Length + step);
                        tr.Speed = Mathf.Max(0.03f, tr.Speed * viscousDrag);
                        if (tr.Length >= tr.MaxLength) tr.Stopped = true;
                    }

                    tr.Streak.position = new Vector3(tr.TopOrigin.x, tr.TopOrigin.y - tr.Length * 0.5f, 0f);
                    tr.Streak.localScale = new Vector3(tr.Width, tr.Length, 1f);
                    tr.Bead.position = new Vector3(tr.TopOrigin.x, tr.TopOrigin.y - tr.Length, 0f);
                }

                if (tr.CanDripOff && _lifeTimer < ActiveDripDuration)
                {
                    tr.DripTimer -= dt;
                    if (tr.DripTimer <= 0f)
                    {
                        tr.DripTimer = Random.Range(0.45f, 1.05f);
                        SpawnDroplet(
                            tr.Bead.position + Vector3.down * 0.02f,
                            new Vector2(Random.Range(-0.18f, 0.18f), -0.65f),
                            Random.Range(0.045f, 0.085f));
                    }
                }

                _trickles[i] = tr;
            }
        }

        private void UpdateWallDroplet(ref Droplet d, float dt)
        {
            Vector3 p = d.Transform.position;
            float slide = d.WallSlideSpeed * dt;
            if (slide > 0.0001f && !TryFindSolidHit(p, Vector2.down, slide + 0.05f, out _))
            {
                bool wallStillBehind = TryFindSolidHit(new Vector2(p.x, p.y - slide), new Vector2(-d.WallNormalX, 0f), 0.14f, out _);
                if (wallStillBehind)
                {
                    // Anchor top of rivulet streak while downward tip slides.
                    p.y -= slide * 0.5f;
                    d.Transform.position = p;
                    d.StretchY = Mathf.Min(d.Size * 6.5f, d.StretchY + slide * 1.4f);
                    d.Transform.localScale = new Vector3(d.Size * 0.70f, d.StretchY, 1f);
                }
            }

            if (d.DripTimer > 0f && _lifeTimer < ActiveDripDuration)
            {
                d.DripTimer -= dt;
                if (d.DripTimer <= 0f)
                {
                    d.DripTimer = Random.Range(0.45f, 1.0f);
                    SpawnDroplet(p + new Vector3(d.WallNormalX * 0.03f, -d.StretchY * 0.4f, 0f),
                        new Vector2(d.WallNormalX * Random.Range(0.15f, 0.45f), -0.8f),
                        Random.Range(0.045f, 0.09f));
                }
            }
        }

        private void UpdateCeilingDroplet(ref Droplet d, float dt)
        {
            if (d.DripTimer <= 0f || _lifeTimer >= ActiveDripDuration) return;

            d.DripTimer -= dt;
            if (d.DripTimer <= 0f)
            {
                d.DripTimer = Random.Range(0.25f, 0.55f);
                SpawnDroplet(d.Transform.position + Vector3.down * 0.04f,
                    new Vector2(Random.Range(-0.15f, 0.15f), -0.6f),
                    Random.Range(0.06f, 0.12f));
            }
        }

        private static bool HasFloorAt(float x, float floorY)
        {
            return TryFindSolidHit(new Vector2(x, floorY + 0.08f), Vector2.down, 0.24f, out var hit)
                && hit.normal.y > 0.6f;
        }

        private static bool TryFindSolidHit(Vector2 origin, Vector2 dir, float dist, out RaycastHit2D solidHit)
        {
            var hits = Physics2D.RaycastAll(origin, dir, dist);
            for (int i = 0; i < hits.Length; i++)
            {
                var col = hits[i].collider;
                if (col == null || col.isTrigger) continue;
                if (col.attachedRigidbody == null || col.attachedRigidbody.bodyType == RigidbodyType2D.Static)
                {
                    solidHit = hits[i];
                    return true;
                }
            }

            solidHit = default;
            return false;
        }

        private static Sprite CreateTearSprite()
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size; // 0 = tail left, 1 = head right
                    float v = ((y + 0.5f) / size - 0.5f) * 2f;
                    float radius = u < 0.72f
                        ? Mathf.Pow(Mathf.Clamp01(u / 0.72f), 0.75f) * 0.44f
                        : Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((u - 0.72f) / 0.26f, 2f))) * 0.44f;

                    float dist = Mathf.Abs(v);
                    if (u >= 0.05f && u <= 0.98f && dist <= radius && radius > 0.02f)
                    {
                        float shade = Mathf.Lerp(0.78f, 0.96f, 1f - dist / radius);
                        // Wet specular highlight near top-front of teardrop head.
                        if (u > 0.66f && u < 0.84f && v > 0.12f && v < 0.28f)
                            pixels[y * size + x] = Color.white;
                        else
                            pixels[y * size + x] = new Color(shade, shade, shade, 1f);
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreateSplatSprite()
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - 15.5f) / 14f;
                    float dy = (y - 15.5f) / 14f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float lobe = 0.56f + 0.16f * Mathf.Sin(ang * 3f + 0.8f) + 0.12f * Mathf.Cos(ang * 5f - 0.5f);

                    bool inside = r <= lobe;
                    // Satellite spatter specks around the irregular blotch.
                    if (!inside)
                    {
                        float d1 = Vector2.Distance(new Vector2(x, y), new Vector2(26f, 23f));
                        float d2 = Vector2.Distance(new Vector2(x, y), new Vector2(5f, 22f));
                        float d3 = Vector2.Distance(new Vector2(x, y), new Vector2(25f, 7f));
                        float d4 = Vector2.Distance(new Vector2(x, y), new Vector2(7f, 6f));
                        inside = d1 <= 1.6f || d2 <= 1.4f || d3 <= 1.5f || d4 <= 1.3f;
                    }

                    if (inside)
                    {
                        float shade = Mathf.Lerp(0.95f, 0.72f, Mathf.Clamp01(r / 0.8f));
                        pixels[y * size + x] = new Color(shade, shade, shade, 1f);
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreatePoolSprite()
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x - 15.5f) / 14.5f;
                    float ny = (y - 9.0f) / 11.0f; // Flat bottom, gently domed puddle top
                    float wave = 0.08f * Mathf.Sin(nx * 5.2f + 0.6f);
                    float maxH = Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx)) * (0.95f + wave);

                    if (Mathf.Abs(nx) <= 0.98f && y >= 5 && ny <= maxH)
                    {
                        float edgeFade = Mathf.Clamp01(1f - Mathf.Abs(nx));
                        float shade = Mathf.Lerp(0.72f, 0.92f, edgeFade);
                        // Subtle wet specular sheen near top meniscus.
                        if (ny > maxH - 0.16f && Mathf.Abs(nx) < 0.55f)
                            shade = 1.0f;
                        pixels[y * size + x] = new Color(shade, shade, shade, 1f);
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
