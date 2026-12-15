using UnityEngine;
using UnityEngine.InputSystem;

namespace MonoPath
{
    [RequireComponent(typeof(PlayerController2D))]
    public partial class PlayerInventoryTools : MonoBehaviour
    {
        public static bool PortalGunUnlocked => true;
        public int CurrentSlot { get; private set; } = 0; // 0 = Hands, 1 = Grav Gun, 2 = Portal Gun
        public bool IsHoldingCollider(Collider2D col) => col != null && _heldCol == col;

        private PlayerController2D _player;
        private Collider2D _playerCol;
        private Rigidbody2D _playerRb;

        private Rigidbody2D _heldRb;
        private Collider2D _heldCol;
        private float _heldOrigGravity;
        private float _heldOrigDamping;
        private float _heldOrigAngDamping;
        private bool _heldWithGravGun;

        private Vector2 _aimDir = Vector2.right;
        private Vector2 _handTargetPos;
        private Transform _toolPivot;
        private Transform _gravGunRoot;
        private Transform _portalGunRoot;
        private Transform _gravClawTop;
        private Transform _gravClawBottom;
        private Transform _gravMuzzleAnchor;
        private Transform _portalMuzzleAnchor;
        private SpriteRenderer _gravCoreSr;
        private SpriteRenderer _gravCoreGlow;
        private SpriteRenderer _portalCoreSr;
        private SpriteRenderer _portalCoreGlow;
        private SpriteRenderer _portalTipGlow;
        private LineRenderer _gravBeam;
        private LineRenderer _stretchArmL;
        private LineRenderer _stretchArmR;
        private Transform _handGripL;
        private Transform _handGripR;
        private bool _lastPortalWasBlue = true;
        private bool _weaponsDropped;

        private PortalSurface _bluePortal;
        private PortalSurface _orangePortal;

        private void Awake()
        {
            _player = GetComponent<PlayerController2D>();
            _playerCol = GetComponent<Collider2D>();
            _playerRb = GetComponent<Rigidbody2D>();
            BuildToolVisuals();
        }

        private void Start()
        {
            UpdateToolVisuals();
            UIManager.Instance?.UpdateInventoryUI(CurrentSlot, PortalGunUnlocked);
        }

        private void OnDisable() => ReleaseHeld(false, Vector2.zero);

        private void Update()
        {
            if (_player == null || _player.IsDead || _player.ControlsLocked)
            {
                if (_player != null) _player.OverrideArmAim = false;
                if (_heldRb != null) ReleaseHeld(false, Vector2.zero);
                if (_gravBeam != null) _gravBeam.enabled = false;
                if (_stretchArmL != null) _stretchArmL.enabled = false;
                if (_stretchArmR != null) _stretchArmR.enabled = false;
                if (_handGripL != null) _handGripL.gameObject.SetActive(false);
                if (_handGripR != null) _handGripR.gameObject.SetActive(false);
                return;
            }

            UpdateAimDirection();
            HandleSlotInput();
            HandleToolActions();
            UpdateToolVisuals();
        }

        private void FixedUpdate()
        {
            if (_heldRb == null) return;
            if (_player == null || _player.IsDead)
            {
                ReleaseHeld(false, Vector2.zero);
                return;
            }

            Vector2 targetPos = _heldWithGravGun ? (Vector2)transform.position + _aimDir * 3.2f : _handTargetPos;
            Vector2 delta = targetPos - _heldRb.position;
            float maxTether = _heldWithGravGun ? 13.5f : 3.2f;
            if (delta.magnitude > maxTether)
            {
                ReleaseHeld(false, Vector2.zero);
                return;
            }

            _heldRb.linearVelocity = Vector2.ClampMagnitude(delta * 16f, 22f);
            _heldRb.angularVelocity *= 0.85f;
        }

        private void UpdateAimDirection()
        {
            var mouse = Mouse.current;
            var cam = Camera.main;
            if (mouse != null && cam != null)
            {
                Vector2 screenPos = mouse.position.ReadValue();
                Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
                Vector2 diff = (Vector2)world - (Vector2)transform.position;
                if (diff.sqrMagnitude > 0.01f)
                {
                    _aimDir = diff.normalized;
                    _handTargetPos = (Vector2)transform.position + Vector2.ClampMagnitude(diff, 1.75f);
                    return;
                }
            }
            _aimDir = transform.localScale.x < 0f ? Vector2.left : Vector2.right;
            _handTargetPos = (Vector2)transform.position + _aimDir * 1.15f;
        }

        private void HandleSlotInput()
        {
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.digit1Key.wasPressedThisFrame) SelectSlot(0);
                else if (kb.digit2Key.wasPressedThisFrame) SelectSlot(1);
                else if (kb.digit3Key.wasPressedThisFrame) SelectSlot(2);
            }

            var mouse = Mouse.current;
            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.1f)
                {
                    int dir = scroll > 0f ? -1 : 1;
                    SelectSlot((CurrentSlot + dir + 3) % 3);
                }
            }
        }

        public void SelectSlot(int slot)
        {
            slot = Mathf.Clamp(slot, 0, 2);
            if (slot == CurrentSlot)
            {
                UIManager.Instance?.UpdateInventoryUI(CurrentSlot, PortalGunUnlocked);
                return;
            }

            ReleaseHeld(false, Vector2.zero);
            CurrentSlot = slot;
            UpdateToolVisuals();
            UIManager.Instance?.UpdateInventoryUI(CurrentSlot, PortalGunUnlocked);
            AudioManager.Instance?.PlayWeaponSwitch();
        }

        private void HandleToolActions()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            bool ePressed = kb != null && kb.eKey.wasPressedThisFrame;
            bool leftClick = mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool rightClick = mouse != null && mouse.rightButton.wasPressedThisFrame;

            if (CurrentSlot == 0) HandleHandsAction(ePressed, leftClick, rightClick);
            else if (CurrentSlot == 1) HandleGravGunAction(ePressed, leftClick, rightClick);
            else if (CurrentSlot == 2)
            {
                if (leftClick) FirePortal(true);
                else if (rightClick) FirePortal(false);
            }
        }

        private void HandleHandsAction(bool ePressed, bool leftClick, bool rightClick)
        {
            if (ePressed || leftClick)
            {
                if (_heldRb != null) ReleaseHeld(true, _aimDir * 4.5f);
                else if (_player.IsGrounded)
                {
                    var target = FindNearestGrabbable(transform.position, 1.6f, 1.85f, false);
                    if (target != null) GrabRigidbody(target, false);
                }
            }
            else if (rightClick && _heldRb != null)
            {
                ReleaseHeld(false, Vector2.zero);
            }
        }

        private void HandleGravGunAction(bool ePressed, bool leftClick, bool rightClick)
        {
            if (rightClick || ePressed)
            {
                if (_heldRb != null) ReleaseHeld(false, Vector2.zero);
                else if (_player.IsGrounded)
                {
                    var target = FindNearestGrabbable((Vector2)transform.position + _aimDir * 4.5f, 7.5f, 11.5f, true);
                    if (target != null) GrabRigidbody(target, true);
                }
            }
            else if (leftClick)
            {
                if (_heldRb != null)
                {
                    ReleaseHeld(true, _aimDir * 24f);
                    AudioManager.Instance?.PlayJump();
                }
                else
                {
                    var target = FindNearestGrabbable((Vector2)transform.position + _aimDir * 4.5f, 6.5f, 11.5f, true);
                    if (target != null)
                    {
                        target.linearVelocity = Vector2.zero;
                        target.AddForce(_aimDir * 20f, ForceMode2D.Impulse);
                        AudioManager.Instance?.PlayJump();
                    }
                }
            }
        }

        private Rigidbody2D FindNearestGrabbable(Vector2 searchCenter, float radius, float maxDist, bool preferAimLine)
        {
            Collider2D[] cols = Physics2D.OverlapCircleAll(searchCenter, radius);
            Rigidbody2D best = null;
            float bestScore = float.MaxValue;
            Vector2 playerPos = transform.position;

            for (int i = 0; i < cols.Length; i++)
            {
                var c = cols[i];
                if (c == null || c.isTrigger || c == _playerCol) continue;
                var rb = c.attachedRigidbody;
                if (rb == null || rb == _playerRb || rb.bodyType != RigidbodyType2D.Dynamic) continue;

                Vector2 toObj = rb.position - playerPos;
                float dist = toObj.magnitude;
                if (dist > maxDist) continue;

                float score = dist;
                if (preferAimLine && dist > 0.1f)
                {
                    float dot = Vector2.Dot(_aimDir, toObj.normalized);
                    if (dot < 0.25f) continue;
                    score -= dot * 2.5f;
                }

                if (score < bestScore) { bestScore = score; best = rb; }
            }
            return best;
        }

        private void GrabRigidbody(Rigidbody2D rb, bool withGravGun)
        {
            _heldRb = rb;
            _heldCol = rb.GetComponent<Collider2D>();
            _heldOrigGravity = rb.gravityScale;
            _heldOrigDamping = rb.linearDamping;
            _heldOrigAngDamping = rb.angularDamping;
            _heldWithGravGun = withGravGun;

            rb.gravityScale = 0f;
            rb.linearDamping = 8f;
            rb.angularDamping = 6f;

            if (_heldCol != null && _playerCol != null)
                Physics2D.IgnoreCollision(_heldCol, _playerCol, true);
            AudioManager.Instance?.PlaySwitch();
        }

        private void ReleaseHeld(bool applyImpulse, Vector2 velocityOrImpulse)
        {
            if (_heldRb != null)
            {
                _heldRb.gravityScale = _heldOrigGravity;
                _heldRb.linearDamping = _heldOrigDamping;
                _heldRb.angularDamping = _heldOrigAngDamping;
                if (_heldCol != null && _playerCol != null)
                    Physics2D.IgnoreCollision(_heldCol, _playerCol, false);
                if (applyImpulse)
                {
                    _heldRb.linearVelocity = Vector2.zero;
                    _heldRb.AddForce(velocityOrImpulse, ForceMode2D.Impulse);
                }
            }
            _heldRb = null;
            _heldCol = null;
            _heldWithGravGun = false;
        }
    }
}
