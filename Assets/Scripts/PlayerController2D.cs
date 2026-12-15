using UnityEngine;
using UnityEngine.InputSystem;

namespace MonoPath
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public partial class PlayerController2D : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 6.5f;
        public float swimSpeed = 4.6f;
        public float jumpVelocity = 13.5f;
        public float coyoteTime = 0.12f;
        public float jumpBufferTime = 0.12f;

        [Header("Oxygen")]
        public float maxOxygen = 10f;
        public float oxygenRecoverRate = 3.2f;

        [Header("State")]
        public bool ControlsLocked { get; set; }
        public bool IsDead { get; private set; }
        public bool IsGrounded { get; private set; }
        public bool IsPushing { get; private set; }
        public bool IsInWater { get; private set; }
        public bool IsSubmerged { get; private set; }
        public float Oxygen01 => maxOxygen > 0f ? Mathf.Clamp01(_oxygen / maxOxygen) : 1f;
        public bool OverrideArmAim { get; set; }
        public float OverrideArmAngle { get; set; }
        public bool HoldingTwoHanded { get; set; }

        private Rigidbody2D _rb;
        private BoxCollider2D _col;
        private PlayerInventoryTools _tools;

        private float _moveInput;
        private float _verticalInput;
        private float _coyoteCounter;
        private float _jumpBufferCounter;
        private bool _wasGrounded;
        private float _stepTimer;
        private float _swimSoundTimer;
        private float _windBlownTimer;
        private Vector2 _externalForce;
        private Vector2 _platformVelocity;
        private int _facing = 1;

        private float _waterSurfaceY;
        private WaterZone2D _activeWater;
        private float _oxygen;

        // Hierarchical rig with joint pivots (serialized into scene)
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private Transform _bodyPivot;
        [SerializeField] private Transform _head;
        [SerializeField] private Transform _torso;
        [SerializeField] private Transform _armLPivot;
        [SerializeField] private Transform _armRPivot;
        [SerializeField] private Transform _legLPivot;
        [SerializeField] private Transform _legRPivot;
        [SerializeField] private Transform _scarf;
        [SerializeField] private Transform _aura;
        [SerializeField] private Transform _skateboardPivot;
        [SerializeField] private Transform _wheelL;
        [SerializeField] private Transform _wheelR;

        private float _animTime;
        private float _wakeProgress = 1f;
        private Vector2 _squashScale = Vector2.one;
        private float _trickTimer;
        private int _trickType;

        private float _curBodyTilt;
        private float _curBodyY;
        private float _curArmL, _curArmR;
        private float _curLegL, _curLegR;
        private float _curHeadRot;

        private SpriteRenderer _ninjaSr;
        private Sprite[] _ninjaIdle;
        private Sprite[] _ninjaIdleAction;
        private Sprite[] _ninjaRun;
        private Sprite[] _ninjaJump;
        private Sprite[] _ninjaSwim;
        private Sprite[] _ninjaWindBlown;
        private float _ninjaFrameTimer;
        private float _windAnimTimer;
        private int _windBlownFacing = 1;
        private float _idleStayTimer;
        private int _ninjaFrame;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _col = GetComponent<BoxCollider2D>();
            _tools = GetComponent<PlayerInventoryTools>();
            _rb.gravityScale = 3.0f;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var zeroFriction = new PhysicsMaterial2D("PlayerZeroFriction")
            {
                friction = 0f,
                bounciness = 0f
            };
            _col.sharedMaterial = zeroFriction;

            if (_visualRoot == null)
            {
                BuildCharacterRig();
            }
            InitNinjaSprites();
            _oxygen = maxOxygen;
        }

        public void SetInWater(bool inWater, float surfaceY, WaterZone2D zone)
        {
            if (IsDead) return;
            IsInWater = inWater;
            if (inWater) _windBlownTimer = 0f;
            _waterSurfaceY = surfaceY;
            _activeWater = zone;
            _rb.gravityScale = inWater ? 0.55f : 3.0f;
            _rb.linearDamping = inWater ? 3.6f : 0f;
        }

        public void PlayWakeUp(float progress01) => _wakeProgress = 1f;

        public void AddExternalForce(Vector2 force) => _externalForce += force;

        public void ApplyWindBlowback(Vector2 windForce)
        {
            if (IsDead) return;
            _windBlownTimer = 0.25f;
            if (Mathf.Abs(windForce.x) > 0.01f)
                _windBlownFacing = windForce.x < 0f ? 1 : -1;
            _rb.AddForce(windForce + Vector2.up * 4.5f, ForceMode2D.Force);
        }

        public void SetPlatformVelocity(Vector2 vel) => _platformVelocity = vel;

        public void Die(string reason = "")
        {
            if (IsDead) return;
            bool wasInWater = IsInWater;
            Vector2 deathVel = _rb.linearVelocity;
            IsDead = true;
            IsInWater = false;
            IsSubmerged = false;
            ControlsLocked = true;
            UIManager.Instance?.UpdateOxygen(0f, false);
            BloodBurst2D.Spawn(transform.position, _ninjaSr, _facing, wasInWater, deathVel);
            if (_tools == null) _tools = GetComponent<PlayerInventoryTools>();
            _tools?.DropWeaponsOnDeath(deathVel);
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0f;
            _rb.gravityScale = 0f;
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.freezeRotation = true;
            _col.enabled = false;
            if (_visualRoot != null) _visualRoot.gameObject.SetActive(false);
            var shadow = transform.Find("ContactShadow");
            if (shadow != null) shadow.gameObject.SetActive(false);
            AudioManager.Instance?.SetPushing(false);
            AudioManager.Instance?.SetSkating(false);
            AudioManager.Instance?.SetUnderwaterAcoustic(false);
            AudioManager.Instance?.PlayDeath();
            GameManager.Instance?.OnPlayerDied(reason);
        }

        private void Update()
        {
            if (IsDead) return;

            ReadInput();
            UpdateFacingAndSquash();
            UpdateGroundCheck();

            if (IsInWater)
            {
                HandleWaterUpdate();
            }
            else
            {
                HandleJumpUpdate();
            }

            UpdatePushCheck();
            AnimateRig();
            if (_windBlownTimer > 0f)
                AudioManager.Instance?.ReportWindIntensity(1f);

            UpdateOxygen();
        }

        private void UpdateOxygen()
        {
            IsSubmerged = IsInWater && (transform.position.y + 0.35f < _waterSurfaceY);
            if (IsSubmerged && !ControlsLocked)
            {
                _oxygen = Mathf.Max(0f, _oxygen - Time.deltaTime);
                if (_oxygen <= 0f)
                {
                    Die("Drowned");
                    return;
                }
            }
            else
            {
                _oxygen = Mathf.Min(maxOxygen, _oxygen + oxygenRecoverRate * Time.deltaTime);
            }

            UIManager.Instance?.UpdateOxygen(Oxygen01, IsSubmerged || Oxygen01 < 0.995f);
        }

        private void ReadInput()
        {
            var kb = Keyboard.current;
            if (!ControlsLocked && kb != null)
            {
                float right = (kb.dKey.isPressed || kb.rightArrowKey.isPressed) ? 1f : 0f;
                float left = (kb.aKey.isPressed || kb.leftArrowKey.isPressed) ? 1f : 0f;
                _moveInput = right - left;

                float up = (kb.wKey.isPressed || kb.upArrowKey.isPressed || kb.spaceKey.isPressed) ? 1f : 0f;
                float down = (kb.sKey.isPressed || kb.downArrowKey.isPressed) ? 1f : 0f;
                _verticalInput = up - down;

                if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
                    _jumpBufferCounter = jumpBufferTime;

                if (!IsInWater && (kb.spaceKey.wasReleasedThisFrame || kb.wKey.wasReleasedThisFrame || kb.upArrowKey.wasReleasedThisFrame) && _rb.linearVelocity.y > 0f)
                    _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * 0.5f);

                if (kb.rKey.wasPressedThisFrame)
                    GameManager.Instance?.RestartLevel();
            }
            else
            {
                _moveInput = 0f;
                _verticalInput = 0f;
            }
        }
    }
}
