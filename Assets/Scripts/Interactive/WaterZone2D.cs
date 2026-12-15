using UnityEngine;

namespace MonoPath
{
    public class WaterZone2D : MonoBehaviour
    {
        public float width = 15f;
        public float height = 4f;
        public float surfaceY = 1.0f;
        public float buoyancyForce = 28f;

        private const int Columns = 80;
        private float[] _heights;
        private float[] _velocities;
        private Mesh _mesh;
        private Vector3[] _verts;
        private Material _waterMat;
        private RenderTexture _sceneRT;
        private Camera _reflCam;
        private bool _playerSubmerged;
        private float _lastPlayerExitTime = -10f;

        private void Start()
        {
            gameObject.layer = 4; // Built-in Water layer

            _heights = new float[Columns];
            _velocities = new float[Columns];

            SetupMesh();
            SetupReflectionCamera();
        }

        private void SetupMesh()
        {
            var mf = gameObject.AddComponent<MeshFilter>();
            var mr = gameObject.AddComponent<MeshRenderer>();
            mr.sortingOrder = 8;

            var matAsset = Resources.Load<Material>("AeroWater2D");
            if (matAsset != null)
            {
                _waterMat = new Material(matAsset);
            }
            else
            {
                var sh = Shader.Find("MonoPath/AeroWater2D");
                _waterMat = sh != null ? new Material(sh) : new Material(Shader.Find("Sprites/Default"));
            }

            _waterMat.SetFloat("_SurfaceY", surfaceY);
            _waterMat.SetFloat("_WaterDepth", height);
            mr.material = _waterMat;

            _mesh = new Mesh { name = "WaterWaveMesh" };
            int vertCount = Columns * 2;
            _verts = new Vector3[vertCount];
            var uvs = new Vector2[vertCount];
            var tris = new int[(Columns - 1) * 6];

            float halfW = width * 0.5f;
            float halfH = height * 0.5f;

            for (int i = 0; i < Columns; i++)
            {
                float t = (float)i / (Columns - 1);
                float x = Mathf.Lerp(-halfW, halfW, t);
                _verts[i * 2] = new Vector3(x, -halfH, 0f);
                _verts[i * 2 + 1] = new Vector3(x, halfH, 0f);
                uvs[i * 2] = new Vector2(t, 0f);
                uvs[i * 2 + 1] = new Vector2(t, 1f);

                if (i < Columns - 1)
                {
                    int b = i * 6;
                    int v = i * 2;
                    tris[b] = v;
                    tris[b + 1] = v + 1;
                    tris[b + 2] = v + 3;
                    tris[b + 3] = v;
                    tris[b + 4] = v + 3;
                    tris[b + 5] = v + 2;
                }
            }

            _mesh.vertices = _verts;
            _mesh.uv = uvs;
            _mesh.triangles = tris;
            _mesh.RecalculateBounds();
            mf.mesh = _mesh;
        }

        private void SetupReflectionCamera()
        {
            _sceneRT = new RenderTexture(512, 288, 16, RenderTextureFormat.Default);
            _sceneRT.wrapMode = TextureWrapMode.Clamp;
            _sceneRT.filterMode = FilterMode.Bilinear;
            _sceneRT.Create();

            var camGo = new GameObject("WaterSceneRTCam");
            camGo.transform.SetParent(transform, false);
            _reflCam = camGo.AddComponent<Camera>();
            _reflCam.enabled = false;
            _reflCam.targetTexture = _sceneRT;
            _reflCam.orthographic = true;

            _waterMat.SetTexture("_SceneTex", _sceneRT);
        }

        private void OnDestroy()
        {
            if (_sceneRT != null)
            {
                _sceneRT.Release();
                Destroy(_sceneRT);
            }
            if (_waterMat != null) Destroy(_waterMat);
        }

        private void Update()
        {
            float t = Time.time;
            float dt = Mathf.Min(Time.deltaTime, 0.03f);

            const float k = 125f;
            const float damp = 4.0f;
            const float spread = 0.24f;

            for (int i = 0; i < Columns; i++)
            {
                float target = Mathf.Sin(t * 2.2f + i * 0.28f) * 0.06f + Mathf.Cos(t * 1.45f - i * 0.18f) * 0.038f;
                float accel = -k * (_heights[i] - target) - damp * _velocities[i];
                _velocities[i] += accel * dt;
                _heights[i] += _velocities[i] * dt;
            }

            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < Columns; i++)
                {
                    if (i > 0)
                    {
                        float d = spread * (_heights[i] - _heights[i - 1]);
                        _velocities[i - 1] += d;
                    }
                    if (i < Columns - 1)
                    {
                        float d = spread * (_heights[i] - _heights[i + 1]);
                        _velocities[i + 1] += d;
                    }
                }
            }

            float halfH = height * 0.5f;
            for (int i = 0; i < Columns; i++)
            {
                _verts[i * 2 + 1].y = halfH + _heights[i];
            }
            _mesh.vertices = _verts;

            var mainCam = Camera.main;
            if (mainCam != null)
            {
                float dist = Mathf.Abs(mainCam.transform.position.x - transform.position.x);
                float prox = 1f - Mathf.Clamp01((dist - width * 0.5f) / 14f);
                AudioManager.Instance?.SetWaterProximity(prox);

                if (dist < width + 22f && _reflCam != null && (Time.frameCount & 1) == 0)
                {
                    _reflCam.transform.position = mainCam.transform.position;
                    _reflCam.orthographicSize = mainCam.orthographicSize;
                    _reflCam.aspect = mainCam.aspect;
                    _reflCam.backgroundColor = mainCam.backgroundColor;
                    _reflCam.clearFlags = mainCam.clearFlags;
                    _reflCam.cullingMask = mainCam.cullingMask & ~(1 << 4);
                    _reflCam.Render();
                }
            }
        }

        public float GetWaveSurfaceY(float worldX)
        {
            float localX = worldX - transform.position.x;
            float t = Mathf.Clamp01((localX + width * 0.5f) / width);
            int idx = Mathf.Clamp(Mathf.RoundToInt(t * (Columns - 1)), 0, Columns - 1);
            return surfaceY + _heights[idx];
        }

        public void SplashAt(float worldX, float velocity)
        {
            float localX = worldX - transform.position.x;
            float t = Mathf.Clamp01((localX + width * 0.5f) / width);
            int idx = Mathf.Clamp(Mathf.RoundToInt(t * (Columns - 1)), 0, Columns - 1);
            float impulse = Mathf.Clamp(velocity * 0.45f, -3.5f, 3.5f);
            _velocities[idx] += impulse;
            if (idx > 0) _velocities[idx - 1] += impulse * 0.55f;
            if (idx < Columns - 1) _velocities[idx + 1] += impulse * 0.55f;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            float vy = rb != null ? rb.linearVelocity.y : -3f;
            SplashAt(other.transform.position.x, vy);
            if (other.TryGetComponent<PlayerController2D>(out var player))
            {
                float waveY = GetWaveSurfaceY(player.transform.position.x);
                player.SetInWater(true, waveY, this);
                float intensity = Mathf.Clamp01(Mathf.Abs(vy) / 10f);
                bool isReEnter = (Time.time - _lastPlayerExitTime) < 2.5f || Mathf.Abs(vy) < 4.0f;
                if (isReEnter)
                    AudioManager.Instance?.PlaySplashQuiet(intensity);
                else
                    AudioManager.Instance?.PlaySplash(intensity);
            }
            else if (other.GetComponent<BuoyantCrate>() != null)
            {
                float intensity = Mathf.Clamp01(Mathf.Abs(vy) / 10f);
                if (Mathf.Abs(vy) >= 4.5f)
                    AudioManager.Instance?.PlaySplash(intensity);
                else
                    AudioManager.Instance?.PlaySplashQuiet(intensity);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.TryGetComponent<BuoyantCrate>(out var crate))
            {
                var rb = crate.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    float halfW = crate.transform.localScale.x * 0.35f;
                    Vector2 leftPt = (Vector2)crate.transform.position + new Vector2(-halfW, 0f);
                    Vector2 rightPt = (Vector2)crate.transform.position + new Vector2(halfW, 0f);

                    float depthL = GetWaveSurfaceY(leftPt.x) - leftPt.y;
                    float depthR = GetWaveSurfaceY(rightPt.x) - rightPt.y;

                    if (depthL > 0f)
                        rb.AddForceAtPosition(Vector2.up * (buoyancyForce * Mathf.Clamp(depthL + 0.35f, 0.1f, 1.8f)), leftPt, ForceMode2D.Force);
                    if (depthR > 0f)
                        rb.AddForceAtPosition(Vector2.up * (buoyancyForce * Mathf.Clamp(depthR + 0.35f, 0.1f, 1.8f)), rightPt, ForceMode2D.Force);

                    rb.linearDamping = (depthL > 0f || depthR > 0f) ? 3.2f : 0.6f;
                    rb.angularDamping = 4.5f;
                    float angle = Mathf.DeltaAngle(0f, crate.transform.eulerAngles.z);
                    rb.AddTorque(-angle * 0.45f, ForceMode2D.Force);

                    if (Mathf.Abs(rb.linearVelocity.x) > 0.8f)
                        SplashAt(crate.transform.position.x, -0.35f);
                }
            }
            else if (other.TryGetComponent<PlayerController2D>(out var player))
            {
                float waveY = GetWaveSurfaceY(player.transform.position.x);
                player.SetInWater(true, waveY, this);

                bool sub = player.transform.position.y + 0.35f < waveY;
                if (sub != _playerSubmerged)
                {
                    _playerSubmerged = sub;
                    AudioManager.Instance?.SetUnderwaterAcoustic(sub);
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<PlayerController2D>(out var player))
            {
                SplashAt(player.transform.position.x, -1.8f);
                player.SetInWater(false, 0f, null);
                _playerSubmerged = false;
                _lastPlayerExitTime = Time.time;
                AudioManager.Instance?.SetUnderwaterAcoustic(false);
                AudioManager.Instance?.PlaySplashQuiet(0.45f);
            }
            if (other.TryGetComponent<BuoyantCrate>(out var crate))
            {
                var rb = crate.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearDamping = 0.8f;
                    rb.angularDamping = 1.5f;
                }
            }
        }
    }
}
