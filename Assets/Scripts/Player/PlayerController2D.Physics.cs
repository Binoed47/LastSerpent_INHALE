using UnityEngine;

namespace MonoPath
{
    public partial class PlayerController2D
    {
        private void UpdateFacingAndSquash()
        {
            if (_moveInput > 0.05f) _facing = 1;
            else if (_moveInput < -0.05f) _facing = -1;

            _squashScale = Vector2.Lerp(_squashScale, Vector2.one, Time.deltaTime * 12f);
            _visualRoot.localScale = new Vector3(_facing * _squashScale.x, _squashScale.y, 1f);
        }

        private void UpdateGroundCheck()
        {
            Vector2 boxCenter = (Vector2)transform.position + new Vector2(0f, -_col.size.y * 0.5f - 0.03f);
            Vector2 boxSize = new Vector2(_col.size.x * 0.85f, 0.08f);
            Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f);
            IsGrounded = false;
            foreach (var h in hits)
            {
                if (IsValidGroundSurface(h))
                {
                    IsGrounded = true;
                    break;
                }
            }

            if (IsGrounded && !_wasGrounded && _rb.linearVelocity.y <= 0.1f && !IsInWater)
            {
                _squashScale = new Vector2(1.22f, 0.80f);
                AudioManager.Instance?.PlayLand();
            }
            _wasGrounded = IsGrounded;
        }

        private bool IsValidGroundSurface(Collider2D h)
        {
            if (h == null || h == _col || h.isTrigger) return false;
            if (Physics2D.GetIgnoreCollision(_col, h)) return false;

            if (_tools == null) _tools = GetComponent<PlayerInventoryTools>();
            if (_tools != null && _tools.IsHoldingCollider(h)) return false;

            var rb = h.attachedRigidbody;
            if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic) return true;
            if (rb.GetComponent<Joint2D>() != null) return true;

            Bounds b = h.bounds;
            Vector2 supportCenter = new Vector2(b.center.x, b.min.y - 0.04f);
            Vector2 supportSize = new Vector2(Mathf.Max(0.1f, b.size.x * 0.85f), 0.12f);
            Collider2D[] supportHits = Physics2D.OverlapBoxAll(supportCenter, supportSize, 0f);
            foreach (var p in supportHits)
            {
                if (p == null || p == h || p == _col) continue;
                if (!p.isTrigger)
                {
                    if (_tools != null && _tools.IsHoldingCollider(p)) continue;
                    return true;
                }
                if (p.GetComponent<WaterZone2D>() != null) return true;
            }
            return false;
        }

        private void HandleJumpUpdate()
        {
            if (IsGrounded) _coyoteCounter = coyoteTime;
            else _coyoteCounter -= Time.deltaTime;

            if (_jumpBufferCounter > 0f) _jumpBufferCounter -= Time.deltaTime;

            if (_coyoteCounter > 0f && _jumpBufferCounter > 0f)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpVelocity);
                _coyoteCounter = 0f;
                _jumpBufferCounter = 0f;
                _squashScale = new Vector2(0.82f, 1.24f);
                _trickTimer = 0.55f;
                _trickType = (_trickType + 1) % 3;
                AudioManager.Instance?.PlayJump();
            }
        }

        private void HandleWaterUpdate()
        {
            if (_jumpBufferCounter > 0f) _jumpBufferCounter -= Time.deltaTime;

            bool nearSurface = transform.position.y >= _waterSurfaceY - 0.65f;
            if (nearSurface && _jumpBufferCounter > 0f)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpVelocity * 0.88f);
                _jumpBufferCounter = 0f;
                _squashScale = new Vector2(0.84f, 1.20f);
                _activeWater?.SplashAt(transform.position.x, -2.5f);
                AudioManager.Instance?.PlayJump();
                AudioManager.Instance?.PlaySplashQuiet(0.5f);
                return;
            }

            if (Mathf.Abs(_moveInput) > 0.1f || Mathf.Abs(_verticalInput) > 0.1f)
            {
                _swimSoundTimer -= Time.deltaTime;
                if (_swimSoundTimer <= 0f)
                {
                    AudioManager.Instance?.PlaySwimStroke();
                    _activeWater?.SplashAt(transform.position.x, -0.55f);
                    _swimSoundTimer = 0.42f;
                }
            }
        }

        private void UpdatePushCheck()
        {
            IsPushing = false;
            if (!IsInWater && Mathf.Abs(_moveInput) > 0.1f)
            {
                Vector2 pushOrigin = (Vector2)transform.position + new Vector2(_facing * (_col.size.x * 0.5f + 0.08f), 0f);
                var pushHit = Physics2D.OverlapBox(pushOrigin, new Vector2(0.14f, _col.size.y * 0.7f), 0f);
                if (pushHit != null && pushHit.attachedRigidbody != null && pushHit.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
                {
                    IsPushing = true;
                }
            }
            AudioManager.Instance?.SetPushing(IsPushing && IsGrounded);
        }

        private void FixedUpdate()
        {
            if (IsDead) return;

            if (IsInWater)
            {
                FixedWaterPhysics();
                return;
            }

            float inputVel = ControlsLocked ? 0f : _moveInput * moveSpeed;

            // Prevent pushing into static walls when airborne so vertical fall is never impeded
            if (!IsGrounded && Mathf.Abs(inputVel) > 0.01f)
            {
                float dir = Mathf.Sign(inputVel);
                Vector2 sideOrigin = (Vector2)transform.position + new Vector2(dir * (_col.size.x * 0.5f + 0.05f), 0f);
                var wallHits = Physics2D.OverlapBoxAll(sideOrigin, new Vector2(0.08f, _col.size.y * 0.85f), 0f);
                foreach (var wh in wallHits)
                {
                    if (wh != _col && !wh.isTrigger && (wh.attachedRigidbody == null || wh.attachedRigidbody.bodyType == RigidbodyType2D.Static))
                    {
                        inputVel = 0f;
                        break;
                    }
                }
            }

            float finalVx;
            if (_windBlownTimer > 0f)
            {
                _windBlownTimer -= Time.fixedDeltaTime;
                finalVx = Mathf.Lerp(_rb.linearVelocity.x, inputVel * 0.45f, Time.fixedDeltaTime * 2.5f) + _platformVelocity.x;
            }
            else
            {
                finalVx = inputVel + _platformVelocity.x + _externalForce.x * Time.fixedDeltaTime;
            }
            float finalVy = _rb.linearVelocity.y + _externalForce.y * Time.fixedDeltaTime;

            _rb.linearVelocity = new Vector2(finalVx, finalVy);
            _externalForce = Vector2.zero;
            _platformVelocity = Vector2.zero;
        }

        private void FixedWaterPhysics()
        {
            float targetVx = ControlsLocked ? 0f : _moveInput * swimSpeed;
            float depth = _waterSurfaceY - transform.position.y;

            float buoyancy = Mathf.Clamp(depth * 24f, -6f, 22f);
            float swimVy = ControlsLocked ? 0f : _verticalInput * 18f;

            float vx = Mathf.Lerp(_rb.linearVelocity.x, targetVx, Time.fixedDeltaTime * 6f) + _externalForce.x * Time.fixedDeltaTime;
            float vy = _rb.linearVelocity.y + (buoyancy + swimVy) * Time.fixedDeltaTime + _externalForce.y * Time.fixedDeltaTime;
            vy = Mathf.Clamp(vy, -6.5f, 8.5f);

            _rb.linearVelocity = new Vector2(vx, vy);
            _externalForce = Vector2.zero;
            _platformVelocity = Vector2.zero;
        }
    }
}
