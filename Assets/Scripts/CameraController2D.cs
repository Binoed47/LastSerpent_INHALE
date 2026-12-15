using UnityEngine;

namespace MonoPath
{
    public class CameraController2D : MonoBehaviour
    {
        public Transform target;
        public float smoothSpeed = 6f;
        public Vector2 offset = new Vector2(1.5f, 1.2f);
        public Vector2 minBounds = new Vector2(-10f, -5f);
        public Vector2 maxBounds = new Vector2(100f, 20f);

        private Vector3 _cutsceneTarget;
        private bool _inCutscene;
        private float _shakeTimer;
        private float _shakeMag;

        // 360 noscope death state
        private bool _inDeath360;
        private bool _lockOnDeath;
        private float _deathTimer;
        private float _deathDuration = 1.55f;
        private Vector3 _deathFocusPos;
        private Camera _cam;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
        }

        public void SetCutsceneTarget(Vector3 pos, bool active)
        {
            _cutsceneTarget = pos;
            _inCutscene = active;
        }

        public void Shake(float duration, float magnitude)
        {
            _shakeTimer = duration;
            _shakeMag = magnitude;
        }

        public void StartDeath360(Vector3 focusPos)
        {
            _lockOnDeath = true;
            _deathFocusPos = focusPos;
            Shake(0.65f, 0.14f);
        }

        public void ResetCinematic()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            _inDeath360 = false;
            _lockOnDeath = false;
            _inCutscene = false;
            _shakeTimer = 0f;
            transform.rotation = Quaternion.identity;
            if (_cam != null) _cam.orthographicSize = 6.5f;
        }

        private void LateUpdate()
        {
            if (_cam == null) _cam = GetComponent<Camera>();

            if (_inDeath360)
            {
                _deathTimer += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(_deathTimer / _deathDuration);

                // Smoothstep + slight overshoot on 360 barrel roll
                float ease = p * p * (3f - 2f * p);
                float overshoot = Mathf.Sin(p * Mathf.PI) * 14f;
                float angle = ease * 360f + overshoot;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);

                if (_cam != null)
                {
                    _cam.orthographicSize = Mathf.Lerp(6.5f, 3.2f, ease);
                }

                Vector3 desiredDeath = new Vector3(_deathFocusPos.x, _deathFocusPos.y, -10f);
                Vector3 posDeath = Vector3.Lerp(transform.position, desiredDeath, Time.unscaledDeltaTime * 10f);
                if (_shakeTimer > 0f)
                {
                    _shakeTimer -= Time.unscaledDeltaTime;
                    float beatPulse = 0.65f + 0.35f * Mathf.Abs(Mathf.Sin(_deathTimer * 18f));
                    posDeath += (Vector3)(Random.insideUnitCircle * (_shakeMag * beatPulse));
                }
                transform.position = posDeath;
                return;
            }

            Vector3 desired;
            if (_inCutscene)
            {
                desired = new Vector3(_cutsceneTarget.x, _cutsceneTarget.y, -10f);
            }
            else if (_lockOnDeath)
            {
                desired = new Vector3(_deathFocusPos.x + offset.x * 0.35f, _deathFocusPos.y + offset.y * 0.5f, -10f);
            }
            else if (target != null)
            {
                desired = new Vector3(target.position.x + offset.x, target.position.y + offset.y, -10f);
            }
            else
            {
                return;
            }

            desired.x = Mathf.Clamp(desired.x, minBounds.x, maxBounds.x);
            desired.y = Mathf.Clamp(desired.y, minBounds.y, maxBounds.y);

            Vector3 smoothed = Vector3.Lerp(transform.position, desired, Time.unscaledDeltaTime * smoothSpeed);

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.unscaledDeltaTime;
                smoothed += (Vector3)(Random.insideUnitCircle * _shakeMag);
            }

            transform.position = smoothed;
        }
    }
}
