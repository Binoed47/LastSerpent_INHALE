using UnityEngine;

namespace MonoPath
{
    public class MenuSkaterBackground : MonoBehaviour
    {
        private Transform _skaterRoot;
        private Transform _bodyPivot;
        private Transform _head;
        private Transform _armLPivot, _armRPivot;
        private Transform _legLPivot, _legRPivot;
        private Transform _scarf;
        private Transform _boardPivot;
        private Transform _wheelL, _wheelR;

        private float _x = -12f;
        private float _y = -2.65f;
        private float _vy = 0f;
        private bool _grounded = true;
        private float _jumpCooldown = 1.2f;
        private float _trickTimer = 0f;
        private int _trickType = 0;
        private float _animTime = 0f;

        private SpriteRenderer _ninjaSr;
        private Sprite _ninjaIdle;
        private Sprite[] _ninjaRun;
        private Sprite[] _ninjaJump;
        private float _ninjaFrameTimer;

        private const float GroundY = -2.65f;
        private const float CruiseSpeed = 5.6f;

        private void Start()
        {
            BuildSceneBackdrop();
            BuildSkater();
        }

        private void BuildSceneBackdrop()
        {
            var cam = Camera.main;
            if (cam != null)
            {
                cam.orthographic = true;
                cam.orthographicSize = 6.5f;
                cam.backgroundColor = new Color(0.04f, 0.08f, 0.14f, 1f);
            }

            if (FindAnyObjectByType<RoomAndNukeBackground>() == null)
            {
                // Twilight gradient sky
                var sky = new GameObject("MenuSky");
                sky.transform.SetParent(transform, false);
                sky.transform.position = new Vector3(0f, 0f, 5f);
                sky.transform.localScale = new Vector3(60f, 24f, 1f);
                var skySr = sky.AddComponent<SpriteRenderer>();
                skySr.sprite = ProceduralSprites.GradientSky;
                skySr.sortingOrder = -20;

                // Distant silhouettes
                for (float x = -14f; x <= 14f; x += 4.5f)
                {
                    var p = new GameObject("Silhouette");
                    p.transform.SetParent(transform, false);
                    float h = Random.Range(6f, 13f);
                    p.transform.position = new Vector3(x, h * 0.3f - 3.2f, 3f);
                    p.transform.localScale = new Vector3(Random.Range(1.4f, 3.0f), h, 1f);
                    var sr = p.AddComponent<SpriteRenderer>();
                    sr.sprite = ProceduralSprites.Square;
                    sr.color = new Color(0.06f, 0.11f, 0.18f, 0.85f);
                    sr.sortingOrder = -12;
                }

                // Volumetric light shafts
                for (float x = -10f; x <= 10f; x += 6.5f)
                {
                    var ray = new GameObject("GodRay");
                    ray.transform.SetParent(transform, false);
                    ray.transform.position = new Vector3(x, 3.5f, 1f);
                    ray.transform.localRotation = Quaternion.Euler(0f, 0f, -22f);
                    ray.transform.localScale = new Vector3(2.8f, 22f, 1f);
                    var sr = ray.AddComponent<SpriteRenderer>();
                    sr.sprite = ProceduralSprites.Glow;
                    sr.color = new Color(0.45f, 0.85f, 1f, 0.11f);
                    sr.sortingOrder = -6;
                }
            }

            // Skate ground & glowing cyan rail
            var ground = new GameObject("MenuGround");
            ground.transform.SetParent(transform, false);
            ground.transform.position = new Vector3(0f, -4.8f, 0f);
            ground.transform.localScale = new Vector3(40f, 3.1f, 1f);
            var gsr = ground.AddComponent<SpriteRenderer>();
            gsr.sprite = ProceduralSprites.Square;
            gsr.color = new Color(0.09f, 0.13f, 0.20f, 1f);
            gsr.sortingOrder = 1;

            var rail = new GameObject("GlowRail");
            rail.transform.SetParent(transform, false);
            rail.transform.position = new Vector3(0f, -3.26f, 0f);
            rail.transform.localScale = new Vector3(40f, 0.06f, 1f);
            var rsr = rail.AddComponent<SpriteRenderer>();
            rsr.sprite = ProceduralSprites.Square;
            rsr.color = new Color(0.30f, 0.86f, 1f, 0.65f);
            rsr.sortingOrder = 2;
        }

        private void BuildSkater()
        {
            _skaterRoot = new GameObject("MenuSkater").transform;
            _skaterRoot.SetParent(transform, false);
            _skaterRoot.position = new Vector3(_x, _y, 0f);

            var firstRun = Resources.Load<Sprite>("Sprites/NinjaSkater/Run_0");
            if (firstRun != null)
            {
                _ninjaIdle = Resources.Load<Sprite>("Sprites/NinjaSkater/Idle_0");
                _ninjaRun = new Sprite[8];
                _ninjaJump = new Sprite[8];
                for (int i = 0; i < 8; i++)
                {
                    _ninjaRun[i] = Resources.Load<Sprite>($"Sprites/NinjaSkater/Run_{i}");
                    _ninjaJump[i] = Resources.Load<Sprite>($"Sprites/NinjaSkater/Jump_{i}");
                }

                var go = new GameObject("NinjaSprite");
                go.transform.SetParent(_skaterRoot, false);
                go.transform.localPosition = new Vector3(0f, 0.19f, 0f);
                _ninjaSr = go.AddComponent<SpriteRenderer>();
                _ninjaSr.sprite = firstRun;
                _ninjaSr.sortingOrder = 6;
                return;
            }

            _bodyPivot = new GameObject("BodyPivot").transform;
            _bodyPivot.SetParent(_skaterRoot, false);

            Color bodyCol = new Color(0.13f, 0.17f, 0.27f, 1f);
            Color limbCol = new Color(0.10f, 0.13f, 0.22f, 1f);
            Color cloakCol = new Color(0.22f, 0.72f, 0.92f, 1f);
            Color eyeCol = new Color(0.78f, 0.97f, 1f, 1f);

            CreatePart("Aura", _bodyPivot, new Vector2(0f, 0.15f), new Vector2(1.55f, 1.85f), new Color(0.25f, 0.78f, 1f, 0.18f), ProceduralSprites.Glow, 3);
            CreatePart("Torso", _bodyPivot, new Vector2(0f, 0.05f), new Vector2(0.38f, 0.54f), bodyCol, ProceduralSprites.Square, 5);
            CreatePart("Collar", _bodyPivot, new Vector2(0f, 0.29f), new Vector2(0.42f, 0.10f), cloakCol, ProceduralSprites.Square, 6);

            _scarf = new GameObject("ScarfPivot").transform;
            _scarf.SetParent(_bodyPivot, false);
            _scarf.localPosition = new Vector2(-0.14f, 0.28f);
            CreatePart("ScarfTail", _scarf, new Vector2(-0.18f, 0f), new Vector2(0.44f, 0.12f), cloakCol, ProceduralSprites.Square, 7);

            _head = CreatePart("Head", _bodyPivot, new Vector2(0f, 0.49f), new Vector2(0.44f, 0.44f), bodyCol, ProceduralSprites.Circle, 6);
            CreatePart("EyeL", _head, new Vector2(0.10f, 0.05f), new Vector2(0.23f, 0.23f), eyeCol, ProceduralSprites.Circle, 7);
            CreatePart("EyeR", _head, new Vector2(0.24f, 0.05f), new Vector2(0.19f, 0.19f), eyeCol, ProceduralSprites.Circle, 7);

            _armLPivot = CreateJoint("ArmL", new Vector2(-0.18f, 0.24f), new Vector2(0.12f, 0.42f), new Vector2(0f, -0.18f), limbCol, 4);
            _armRPivot = CreateJoint("ArmR", new Vector2(0.18f, 0.24f), new Vector2(0.12f, 0.42f), new Vector2(0f, -0.18f), limbCol, 6);
            _legLPivot = CreateJoint("LegL", new Vector2(-0.10f, -0.18f), new Vector2(0.14f, 0.44f), new Vector2(0f, -0.20f), limbCol, 4);
            _legRPivot = CreateJoint("LegR", new Vector2(0.10f, -0.18f), new Vector2(0.14f, 0.44f), new Vector2(0f, -0.20f), limbCol, 6);

            _boardPivot = new GameObject("BoardPivot").transform;
            _boardPivot.SetParent(_skaterRoot, false);
            _boardPivot.localPosition = new Vector2(0f, -0.56f);

            Color deckCol = new Color(0.12f, 0.14f, 0.19f, 1f);
            Color wheelCol = new Color(0.85f, 0.92f, 0.98f, 1f);
            CreatePart("Deck", _boardPivot, Vector2.zero, new Vector2(0.86f, 0.08f), deckCol, ProceduralSprites.Square, 5);
            CreatePart("Stripe", _boardPivot, new Vector2(0f, 0.015f), new Vector2(0.76f, 0.03f), cloakCol, ProceduralSprites.Square, 6);
            var tail = CreatePart("Tail", _boardPivot, new Vector2(-0.46f, 0.035f), new Vector2(0.16f, 0.07f), deckCol, ProceduralSprites.Square, 5);
            tail.localRotation = Quaternion.Euler(0f, 0f, -26f);
            var nose = CreatePart("Nose", _boardPivot, new Vector2(0.46f, 0.035f), new Vector2(0.16f, 0.07f), deckCol, ProceduralSprites.Square, 5);
            nose.localRotation = Quaternion.Euler(0f, 0f, 26f);

            _wheelL = CreatePart("WheelL", _boardPivot, new Vector2(-0.26f, -0.06f), new Vector2(0.14f, 0.14f), wheelCol, ProceduralSprites.Circle, 6);
            _wheelR = CreatePart("WheelR", _boardPivot, new Vector2(0.26f, -0.06f), new Vector2(0.14f, 0.14f), wheelCol, ProceduralSprites.Circle, 6);
        }

        private Transform CreateJoint(string name, Vector2 pos, Vector2 scale, Vector2 offset, Color col, int order)
        {
            var p = new GameObject(name).transform;
            p.SetParent(_bodyPivot, false);
            p.localPosition = pos;
            CreatePart(name + "_Mesh", p, offset, scale, col, ProceduralSprites.Square, order);
            return p;
        }

        private Transform CreatePart(string name, Transform parent, Vector2 pos, Vector2 scale, Color col, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = col;
            sr.sortingOrder = order;
            return go.transform;
        }

        private void Update()
        {
            if (_skaterRoot == null) return;
            float dt = Time.deltaTime;
            _animTime += dt;

            _x += CruiseSpeed * dt;
            if (_x > 13.5f) _x = -13.5f;

            if (_grounded)
            {
                _jumpCooldown -= dt;
                if (_jumpCooldown <= 0f)
                {
                    _grounded = false;
                    _vy = 11.2f;
                    _trickTimer = 0.62f;
                    _trickType = (_trickType + 1) % 3;
                    _jumpCooldown = Random.Range(1.4f, 2.3f);
                }
            }
            else
            {
                _vy -= 26f * dt;
                _y += _vy * dt;
                if (_y <= GroundY)
                {
                    _y = GroundY;
                    _vy = 0f;
                    _grounded = true;
                }
            }

            _skaterRoot.position = new Vector3(_x, _y, 0f);

            if (_ninjaSr != null)
            {
                if (!_grounded)
                {
                    if (_trickTimer > 0f) _trickTimer -= dt;
                    float vyNorm = Mathf.InverseLerp(11.2f, -11.2f, _vy);
                    int jIdx = Mathf.Clamp(Mathf.RoundToInt(vyNorm * 7f), 0, 7);
                    _ninjaSr.sprite = _ninjaJump[jIdx] != null ? _ninjaJump[jIdx] : _ninjaIdle;
                }
                else
                {
                    _ninjaFrameTimer += dt * 12f;
                    int frame = Mathf.FloorToInt(_ninjaFrameTimer) % 8;
                    _ninjaSr.sprite = _ninjaRun[frame] != null ? _ninjaRun[frame] : _ninjaIdle;
                }
                return;
            }

            float wheelRot = -CruiseSpeed * dt * 420f;
            _wheelL.Rotate(0f, 0f, wheelRot);
            _wheelR.Rotate(0f, 0f, wheelRot);

            float pushCycle = Mathf.Sin(_animTime * 2.2f);
            bool pushing = _grounded && pushCycle > 0.72f;

            float bodyTilt;
            float bodyY;
            float armL, armR, legL, legR;

            if (!_grounded && _trickTimer > 0f)
            {
                _trickTimer -= dt;
                float tp = 1f - Mathf.Clamp01(_trickTimer / 0.62f);
                bodyY = 0.04f;
                if (_trickType == 1)
                {
                    bodyTilt = tp * 360f;
                    armL = 115f; armR = 125f;
                    legL = 32f; legR = 26f;
                    _boardPivot.localRotation = Quaternion.Euler(0f, 0f, tp * 360f);
                    _boardPivot.localScale = Vector3.one;
                }
                else if (_trickType == 2)
                {
                    bodyTilt = -22f;
                    armL = -52f; armR = 64f;
                    legL = 34f; legR = -24f;
                    _boardPivot.localRotation = Quaternion.Euler(0f, 0f, -tp * 720f);
                    _boardPivot.localScale = new Vector3(1f, Mathf.Cos(tp * Mathf.PI * 4f), 1f);
                }
                else
                {
                    bodyTilt = -12f;
                    armL = 70f; armR = -55f;
                    legL = 28f; legR = -20f;
                    _boardPivot.localRotation = Quaternion.Euler(0f, 0f, tp * 360f);
                    _boardPivot.localScale = new Vector3(1f, Mathf.Cos(tp * Mathf.PI * 2f), 1f);
                }
            }
            else if (pushing)
            {
                float kick = Mathf.Sin(_animTime * 11f);
                bodyTilt = -14f;
                bodyY = -0.05f + Mathf.Abs(kick) * 0.02f;
                legL = 22f;
                legR = -28f + kick * 36f;
                armL = -35f - kick * 24f;
                armR = 45f + kick * 24f;
                _boardPivot.localRotation = Quaternion.Lerp(_boardPivot.localRotation, Quaternion.Euler(0f, 0f, -2f), dt * 12f);
                _boardPivot.localScale = Vector3.Lerp(_boardPivot.localScale, Vector3.one, dt * 12f);
            }
            else
            {
                float carve = Mathf.Sin(_animTime * 4.5f);
                bodyTilt = -10f + carve * 3f;
                bodyY = -0.06f + Mathf.Abs(carve) * 0.02f;
                legL = 24f;
                legR = -22f;
                armL = -46f + carve * 12f;
                armR = 48f - carve * 12f;
                _boardPivot.localRotation = Quaternion.Lerp(_boardPivot.localRotation, Quaternion.Euler(0f, 0f, carve * 2.5f), dt * 12f);
                _boardPivot.localScale = Vector3.Lerp(_boardPivot.localScale, Vector3.one, dt * 12f);
            }

            _bodyPivot.localPosition = new Vector3(0f, bodyY, 0f);
            _bodyPivot.localRotation = Quaternion.Euler(0f, 0f, bodyTilt);
            _armLPivot.localRotation = Quaternion.Euler(0f, 0f, armL);
            _armRPivot.localRotation = Quaternion.Euler(0f, 0f, armR);
            _legLPivot.localRotation = Quaternion.Euler(0f, 0f, legL);
            _legRPivot.localRotation = Quaternion.Euler(0f, 0f, legR);
            _scarf.localRotation = Quaternion.Euler(0f, 0f, 8f + Mathf.Sin(_animTime * 14f) * 12f);
        }
    }
}
