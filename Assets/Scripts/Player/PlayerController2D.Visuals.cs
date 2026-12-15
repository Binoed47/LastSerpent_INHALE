using UnityEngine;

namespace MonoPath
{
    public partial class PlayerController2D
    {
        public void BuildCharacterRig()
        {
            var oldVisual = transform.Find("Visual");
            if (oldVisual != null)
            {
                if (Application.isPlaying) Destroy(oldVisual.gameObject);
                else DestroyImmediate(oldVisual.gameObject);
            }

            _visualRoot = new GameObject("Visual").transform;
            _visualRoot.SetParent(transform, false);

            _bodyPivot = new GameObject("BodyPivot").transform;
            _bodyPivot.SetParent(_visualRoot, false);

            Color bodyCol = new Color(0.13f, 0.17f, 0.27f, 1f);
            Color limbCol = new Color(0.10f, 0.13f, 0.22f, 1f);
            Color cloakCol = new Color(0.22f, 0.72f, 0.92f, 1f);
            Color eyeCol = new Color(0.78f, 0.97f, 1f, 1f);

            _aura = CreateSprite("Aura", _bodyPivot, new Vector2(0f, 0.15f), new Vector2(1.55f, 1.85f), new Color(0.25f, 0.78f, 1f, 0.16f), ProceduralSprites.Glow, 3);
            _torso = CreateSprite("Torso", _bodyPivot, new Vector2(0f, 0.05f), new Vector2(0.38f, 0.54f), bodyCol, ProceduralSprites.Square, 5);

            CreateSprite("Collar", _bodyPivot, new Vector2(0f, 0.29f), new Vector2(0.42f, 0.10f), cloakCol, ProceduralSprites.Square, 6);
            _scarf = new GameObject("ScarfPivot").transform;
            _scarf.SetParent(_bodyPivot, false);
            _scarf.localPosition = new Vector2(-0.14f, 0.28f);
            CreateSprite("ScarfTail", _scarf, new Vector2(-0.18f, 0f), new Vector2(0.42f, 0.12f), cloakCol, ProceduralSprites.Square, 7);

            _head = CreateSprite("Head", _bodyPivot, new Vector2(0f, 0.49f), new Vector2(0.44f, 0.44f), bodyCol, ProceduralSprites.Circle, 6);
            var eyeL = CreateSprite("EyeL", _head, new Vector2(0.11f, 0.04f), new Vector2(0.23f, 0.23f), eyeCol, ProceduralSprites.Circle, 7);
            var eyeR = CreateSprite("EyeR", _head, new Vector2(0.25f, 0.04f), new Vector2(0.19f, 0.19f), eyeCol, ProceduralSprites.Circle, 7);
            eyeL.localPosition = new Vector3(0.10f, 0.05f, 0f);
            eyeR.localPosition = new Vector3(0.24f, 0.05f, 0f);

            _armLPivot = CreateJointPivot("ArmLPivot", new Vector2(-0.18f, 0.24f), new Vector2(0.12f, 0.42f), new Vector2(0f, -0.18f), limbCol, 4);
            _armRPivot = CreateJointPivot("ArmRPivot", new Vector2(0.18f, 0.24f), new Vector2(0.12f, 0.42f), new Vector2(0f, -0.18f), limbCol, 6);
            _legLPivot = CreateJointPivot("LegLPivot", new Vector2(-0.10f, -0.18f), new Vector2(0.14f, 0.44f), new Vector2(0f, -0.20f), limbCol, 4);
            _legRPivot = CreateJointPivot("LegRPivot", new Vector2(0.10f, -0.18f), new Vector2(0.14f, 0.44f), new Vector2(0f, -0.20f), limbCol, 6);

            _skateboardPivot = new GameObject("SkateboardPivot").transform;
            _skateboardPivot.SetParent(_visualRoot, false);
            _skateboardPivot.localPosition = new Vector2(0f, -0.56f);

            Color deckCol = new Color(0.12f, 0.14f, 0.19f, 1f);
            Color wheelCol = new Color(0.85f, 0.92f, 0.98f, 1f);
            CreateSprite("Deck", _skateboardPivot, Vector2.zero, new Vector2(0.86f, 0.08f), deckCol, ProceduralSprites.Square, 5);
            CreateSprite("DeckStripe", _skateboardPivot, new Vector2(0f, 0.015f), new Vector2(0.76f, 0.03f), cloakCol, ProceduralSprites.Square, 6);

            var tail = CreateSprite("TailTip", _skateboardPivot, new Vector2(-0.46f, 0.035f), new Vector2(0.16f, 0.07f), deckCol, ProceduralSprites.Square, 5);
            tail.localRotation = Quaternion.Euler(0f, 0f, -26f);
            var nose = CreateSprite("NoseTip", _skateboardPivot, new Vector2(0.46f, 0.035f), new Vector2(0.16f, 0.07f), deckCol, ProceduralSprites.Square, 5);
            nose.localRotation = Quaternion.Euler(0f, 0f, 26f);

            _wheelL = CreateSprite("WheelL", _skateboardPivot, new Vector2(-0.26f, -0.06f), new Vector2(0.14f, 0.14f), wheelCol, ProceduralSprites.Circle, 6);
            _wheelR = CreateSprite("WheelR", _skateboardPivot, new Vector2(0.26f, -0.06f), new Vector2(0.14f, 0.14f), wheelCol, ProceduralSprites.Circle, 6);
        }

        private Transform CreateJointPivot(string name, Vector2 pivotPos, Vector2 limbScale, Vector2 limbOffset, Color col, int order)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(_bodyPivot, false);
            pivot.localPosition = pivotPos;
            CreateSprite(name + "_Mesh", pivot, limbOffset, limbScale, col, ProceduralSprites.Square, order);
            return pivot;
        }

        private Transform CreateSprite(string n, Transform parent, Vector2 pos, Vector2 scale, Color col, Sprite sprite, int order)
        {
            var go = new GameObject(n);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = col;
            sr.sortingOrder = order;
            return go.transform;
        }

        private void InitNinjaSprites()
        {
            var first = Resources.Load<Sprite>("Sprites/NinjaSkater/Idle_0");
            if (first == null) return;

            _ninjaIdle = new Sprite[8];
            _ninjaIdleAction = new Sprite[8];
            _ninjaRun = new Sprite[8];
            _ninjaJump = new Sprite[8];
            _ninjaSwim = new Sprite[8];
            _ninjaWindBlown = new Sprite[8];
            for (int i = 0; i < 8; i++)
            {
                _ninjaIdle[i] = Resources.Load<Sprite>($"Sprites/NinjaSkater/Idle_{i}");
                _ninjaIdleAction[i] = Resources.Load<Sprite>($"Sprites/NinjaSkater/IdleAction_{i}");
                _ninjaRun[i] = Resources.Load<Sprite>($"Sprites/NinjaSkater/Run_{i}");
                _ninjaJump[i] = Resources.Load<Sprite>($"Sprites/NinjaSkater/Jump_{i}");
                _ninjaSwim[i] = Resources.Load<Sprite>($"Sprites/NinjaSkater/Swim_{i}");
                _ninjaWindBlown[i] = Resources.Load<Sprite>($"Sprites/NinjaSkater/WindBlown_{i}");
            }

            var go = new GameObject("NinjaSprite");
            go.transform.SetParent(_visualRoot, false);
            go.transform.localPosition = new Vector3(0f, 0.16f, 0f);
            _ninjaSr = go.AddComponent<SpriteRenderer>();
            _ninjaSr.sprite = first;
            _ninjaSr.sortingOrder = 6;
            var rimShader = Shader.Find("MonoPath/SpriteRim2D");
            if (rimShader != null) _ninjaSr.material = new Material(rimShader);

            var halo = new GameObject("NinjaHalo");
            halo.transform.SetParent(_visualRoot, false);
            halo.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            halo.transform.localScale = new Vector3(2.1f, 2.5f, 1f);
            var hsr = halo.AddComponent<SpriteRenderer>();
            hsr.sprite = ProceduralSprites.Glow;
            hsr.color = new Color(0.30f, 0.76f, 1.0f, 0.26f);
            hsr.sortingOrder = 5;

            if (_bodyPivot != null) _bodyPivot.gameObject.SetActive(false);
            if (_skateboardPivot != null) _skateboardPivot.gameObject.SetActive(false);
        }

        private void AnimateRig()
        {
            _animTime += Time.deltaTime;
            if (_wakeProgress < 1f)
            {
                _visualRoot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(80f, 0f, _wakeProgress));
                return;
            }
            _visualRoot.localRotation = Quaternion.identity;

            if (_ninjaSr != null)
            {
                AnimateNinjaSprites();
                return;
            }

            AnimateProceduralRig();
        }

        private void AnimateNinjaSprites()
        {
            _visualRoot.localScale = new Vector3(_facing, 1f, 1f);
            bool moving = Mathf.Abs(_moveInput) > 0.08f || Mathf.Abs(_rb.linearVelocity.x) > 0.6f;
            AudioManager.Instance?.SetSkating(IsGrounded && !IsInWater && _windBlownTimer <= 0f && !ControlsLocked && moving);

            if (IsInWater)
            {
                _idleStayTimer = 0f;
                _windAnimTimer = 0f;
                bool swimming = Mathf.Abs(_moveInput) > 0.08f || Mathf.Abs(_verticalInput) > 0.08f;
                _ninjaFrameTimer += Time.deltaTime * (swimming ? 10f : 4.5f);
                _ninjaFrame = Mathf.FloorToInt(_ninjaFrameTimer) % 8;
                _ninjaSr.sprite = (_ninjaSwim != null && _ninjaSwim[_ninjaFrame] != null) ? _ninjaSwim[_ninjaFrame] : _ninjaIdle[0];
                float swimPitch = Mathf.Clamp(_rb.linearVelocity.y * 3.5f, -18f, 18f) + Mathf.Sin(_animTime * 4.5f) * 3f;
                _ninjaSr.transform.localRotation = Quaternion.Euler(0f, 0f, swimPitch);
                _ninjaSr.transform.localPosition = new Vector3(0f, Mathf.Sin(_animTime * 4f) * 0.05f, 0f);
                return;
            }

            if (_windBlownTimer > 0f)
            {
                _idleStayTimer = 0f;
                _visualRoot.localScale = new Vector3(_windBlownFacing, 1f, 1f);
                _windAnimTimer += Time.deltaTime * 11f;
                int rawFrame = Mathf.FloorToInt(_windAnimTimer);
                int windIdx = rawFrame < 2 ? rawFrame : 2 + ((rawFrame - 2) % 6);
                _ninjaSr.sprite = (_ninjaWindBlown != null && _ninjaWindBlown[windIdx] != null) ? _ninjaWindBlown[windIdx] : _ninjaIdle[0];
                _ninjaSr.transform.localRotation = Quaternion.identity;
                _ninjaSr.transform.localPosition = new Vector3(0f, 0.16f, 0f);
                return;
            }

            _windAnimTimer = 0f;
            _ninjaSr.transform.localRotation = Quaternion.identity;
            _ninjaSr.transform.localPosition = new Vector3(0f, 0.16f, 0f);

            if (!IsGrounded)
            {
                _idleStayTimer = 0f;
                float vyNorm = Mathf.InverseLerp(12f, -12f, _rb.linearVelocity.y);
                int jIdx = Mathf.Clamp(Mathf.RoundToInt(vyNorm * 7f), 0, 7);
                _ninjaSr.sprite = _ninjaJump[jIdx] != null ? _ninjaJump[jIdx] : _ninjaIdle[0];
            }
            else if (moving)
            {
                _idleStayTimer = 0f;
                _ninjaFrameTimer += Time.deltaTime * 12f;
                _ninjaFrame = Mathf.FloorToInt(_ninjaFrameTimer) % 8;
                _ninjaSr.sprite = _ninjaRun[_ninjaFrame] != null ? _ninjaRun[_ninjaFrame] : _ninjaIdle[0];
            }
            else
            {
                _idleStayTimer += Time.deltaTime;
                _ninjaFrameTimer += Time.deltaTime * 7f;
                _ninjaFrame = Mathf.FloorToInt(_ninjaFrameTimer) % 8;
                bool playAction = (_idleStayTimer % 5.5f) > 3.2f;
                var bank = playAction ? _ninjaIdleAction : _ninjaIdle;
                _ninjaSr.sprite = bank[_ninjaFrame] != null ? bank[_ninjaFrame] : _ninjaIdle[0];
            }
        }

        private void AnimateProceduralRig()
        {
            float targetTilt = 0f, targetY = 0f, targetArmL = 0f, targetArmR = 0f, targetLegL = 0f, targetLegR = 0f, targetHeadRot = 0f;

            if (_windBlownTimer > 0f)
            {
                targetTilt = 24f;
                targetArmL = 135f + Mathf.Sin(_animTime * 22f) * 20f;
                targetArmR = 145f - Mathf.Sin(_animTime * 22f) * 20f;
                targetLegL = 22f;
                targetLegR = -18f;
            }
            else if (IsInWater)
            {
                float strokePhase = _animTime * (Mathf.Abs(_moveInput) > 0.1f ? 7.5f : 3.5f);
                targetTilt = Mathf.Abs(_moveInput) > 0.1f ? -52f : -12f;
                targetY = Mathf.Sin(_animTime * 3.2f) * 0.04f;
                targetHeadRot = -targetTilt * 0.65f;
                targetArmL = 95f + Mathf.Sin(strokePhase) * 55f;
                targetArmR = 95f + Mathf.Sin(strokePhase + Mathf.PI) * 55f;
                targetLegL = -25f + Mathf.Sin(strokePhase * 1.4f) * 28f;
                targetLegR = -25f - Mathf.Sin(strokePhase * 1.4f) * 28f;
            }
            else if (!IsGrounded)
            {
                float vyNorm = Mathf.Clamp(_rb.linearVelocity.y / jumpVelocity, -1f, 1f);
                if (_trickTimer > 0f)
                {
                    _trickTimer -= Time.deltaTime;
                    float tp = 1f - Mathf.Clamp01(_trickTimer / 0.55f);
                    if (_trickType == 1) { targetTilt = tp * 360f; targetArmL = 115f; targetArmR = 125f; targetLegL = 32f; targetLegR = 28f; }
                    else if (_trickType == 2) { targetTilt = -24f; targetArmL = -55f; targetArmR = 65f; targetLegL = 35f; targetLegR = -25f; }
                    else { targetTilt = -12f; targetArmL = 70f; targetArmR = -55f; targetLegL = 30f; targetLegR = -20f; }
                }
                else
                {
                    targetTilt = -_moveInput * 8f + vyNorm * 4f;
                    targetArmL = Mathf.Lerp(-35f, 125f, (vyNorm + 1f) * 0.5f);
                    targetArmR = Mathf.Lerp(30f, 140f, (vyNorm + 1f) * 0.5f);
                    targetLegL = Mathf.Lerp(-12f, 26f, (vyNorm + 1f) * 0.5f);
                    targetLegR = Mathf.Lerp(15f, -22f, (vyNorm + 1f) * 0.5f);
                }
            }
            else if (IsPushing)
            {
                float pPhase = _animTime * 10f;
                targetTilt = -16f;
                targetY = Mathf.Abs(Mathf.Sin(pPhase)) * 0.025f;
                targetArmL = 82f + Mathf.Sin(pPhase) * 6f;
                targetArmR = 88f - Mathf.Sin(pPhase) * 6f;
                targetLegL = Mathf.Sin(pPhase) * 32f;
                targetLegR = -Mathf.Sin(pPhase) * 32f;
                targetHeadRot = 8f;
            }
            else if (Mathf.Abs(_moveInput) > 0.1f)
            {
                float pushCycle = Mathf.Sin(_animTime * 2.4f);
                if (pushCycle > 0.72f)
                {
                    float kick = Mathf.Sin(_animTime * 11f);
                    targetTilt = -14f; targetY = -0.05f + Mathf.Abs(kick) * 0.02f;
                    targetLegL = 22f; targetLegR = -28f + kick * 36f;
                    targetArmL = -36f - kick * 22f; targetArmR = 44f + kick * 22f; targetHeadRot = 6f;
                }
                else
                {
                    float carve = Mathf.Sin(_animTime * 5.0f);
                    targetTilt = -10f + carve * 3f; targetY = -0.065f + Mathf.Abs(carve) * 0.018f;
                    targetLegL = 24f; targetLegR = -22f;
                    targetArmL = -46f + carve * 12f; targetArmR = 48f - carve * 12f; targetHeadRot = 5f;
                }
                _stepTimer -= Time.deltaTime;
                if (_stepTimer <= 0f) { AudioManager.Instance?.PlayStep(); _stepTimer = 0.27f; }
            }
            else
            {
                float breathe = Mathf.Sin(_animTime * 2.4f);
                targetY = breathe * 0.018f; targetArmL = breathe * 4f; targetArmR = -breathe * 4f;
            }

            if (OverrideArmAim)
            {
                float localAim = _facing < 0 ? (180f - OverrideArmAngle) : OverrideArmAngle;
                float armAngle = localAim + 90f;
                targetArmL = armAngle + (HoldingTwoHanded ? -10f : -6f);
                targetArmR = armAngle + (HoldingTwoHanded ? 8f : 6f);
            }

            float lerpSpeed = Time.deltaTime * 16f;
            _curBodyTilt = Mathf.LerpAngle(_curBodyTilt, targetTilt, lerpSpeed);
            _curBodyY = Mathf.Lerp(_curBodyY, targetY, lerpSpeed);
            _curArmL = Mathf.LerpAngle(_curArmL, targetArmL, lerpSpeed);
            _curArmR = Mathf.LerpAngle(_curArmR, targetArmR, lerpSpeed);
            _curLegL = Mathf.LerpAngle(_curLegL, targetLegL, lerpSpeed);
            _curLegR = Mathf.LerpAngle(_curLegR, targetLegR, lerpSpeed);
            _curHeadRot = Mathf.LerpAngle(_curHeadRot, targetHeadRot, lerpSpeed);

            _bodyPivot.localPosition = new Vector3(0f, _curBodyY, 0f);
            _bodyPivot.localRotation = Quaternion.Euler(0f, 0f, _curBodyTilt);
            _head.localRotation = Quaternion.Euler(0f, 0f, _curHeadRot);
            _armLPivot.localRotation = Quaternion.Euler(0f, 0f, _curArmL);
            _armRPivot.localRotation = Quaternion.Euler(0f, 0f, _curArmR);
            _legLPivot.localRotation = Quaternion.Euler(0f, 0f, _curLegL);
            _legRPivot.localRotation = Quaternion.Euler(0f, 0f, _curLegR);

            AnimateSkateboardAndScarf();
        }

        private void AnimateSkateboardAndScarf()
        {
            if (_skateboardPivot != null)
            {
                _skateboardPivot.gameObject.SetActive(!IsInWater);
                if (!IsInWater)
                {
                    float wheelDelta = -_rb.linearVelocity.x * Time.deltaTime * 420f;
                    if (_wheelL != null) _wheelL.Rotate(0f, 0f, wheelDelta);
                    if (_wheelR != null) _wheelR.Rotate(0f, 0f, wheelDelta);

                    if (!IsGrounded && _trickTimer > 0f)
                    {
                        float tp = 1f - Mathf.Clamp01(_trickTimer / 0.55f);
                        if (tp < 0.14f)
                        {
                            _skateboardPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 18f, tp / 0.14f));
                            _skateboardPivot.localScale = Vector3.one;
                        }
                        else
                        {
                            float spinT = (tp - 0.14f) / 0.86f;
                            if (_trickType == 0) { _skateboardPivot.localRotation = Quaternion.Euler(0f, 0f, spinT * 360f); _skateboardPivot.localScale = new Vector3(1f, Mathf.Cos(spinT * Mathf.PI * 2f), 1f); }
                            else if (_trickType == 1) { _skateboardPivot.localRotation = Quaternion.Euler(0f, 0f, spinT * 360f); _skateboardPivot.localScale = Vector3.one; }
                            else { _skateboardPivot.localRotation = Quaternion.Euler(0f, 0f, -spinT * 720f); _skateboardPivot.localScale = new Vector3(1f, Mathf.Cos(spinT * Mathf.PI * 4f), 1f); }
                        }
                    }
                    else
                    {
                        float boardPitch = IsGrounded ? Mathf.Clamp(-_moveInput * 3.5f + Mathf.Sin(_animTime * 5f) * 1.5f, -5f, 5f) : 0f;
                        _skateboardPivot.localRotation = Quaternion.Lerp(_skateboardPivot.localRotation, Quaternion.Euler(0f, 0f, boardPitch), Time.deltaTime * 18f);
                        _skateboardPivot.localScale = Vector3.Lerp(_skateboardPivot.localScale, Vector3.one, Time.deltaTime * 18f);
                    }
                }
            }

            if (_scarf != null)
            {
                float speedNorm = Mathf.Clamp01(Mathf.Abs(_rb.linearVelocity.x) / moveSpeed);
                float flutter = Mathf.Sin(_animTime * (6f + speedNorm * 10f)) * (5f + speedNorm * 11f);
                _scarf.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-26f, 8f, speedNorm) + flutter);
            }
        }
    }
}
