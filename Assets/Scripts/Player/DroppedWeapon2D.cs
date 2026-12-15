using UnityEngine;

namespace MonoPath
{
    /// <summary>
    /// Simulates a dropped weapon visual tumbling and bouncing onto solid ground upon player death.
    /// </summary>
    public class DroppedWeapon2D : MonoBehaviour
    {
        private Vector2 _velocity;
        private float _angularVelocity;
        private float _radius;
        private bool _resting;

        private const float Gravity = -24f;
        private const float Restitution = 0.38f;
        private const float HorizontalDamping = 0.68f;

        /// <summary>
        /// Launches an already-built weapon visual <paramref name="weaponRoot"/> into world space.
        /// </summary>
        public static void Spawn(Transform weaponRoot, Vector3 worldPos, Quaternion worldRot, Vector3 worldScale, Vector2 velocity, float angularVelocity, float radius = 0.22f)
        {
            if (weaponRoot == null) return;
            weaponRoot.SetParent(null, false);
            weaponRoot.position = worldPos;
            weaponRoot.rotation = worldRot;
            weaponRoot.localScale = worldScale;
            weaponRoot.gameObject.SetActive(true);

            var dw = weaponRoot.gameObject.AddComponent<DroppedWeapon2D>();
            dw._velocity = velocity;
            dw._angularVelocity = angularVelocity;
            dw._radius = radius;
        }

        private void Update()
        {
            if (_resting) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            _velocity.y += Gravity * dt;
            Vector2 pos = transform.position;
            Vector2 step = _velocity * dt;
            float dist = step.magnitude;

            if (dist > 0.0005f && TryFindSolidHit(pos, step / dist, dist + _radius, out var hit))
            {
                transform.position = hit.point + hit.normal * _radius;
                Vector2 reflected = Vector2.Reflect(_velocity, hit.normal);
                _velocity = reflected * Restitution;
                _velocity.x *= HorizontalDamping;
                _angularVelocity *= 0.55f;

                if (hit.normal.y > 0.6f && _velocity.magnitude < 1.15f)
                {
                    _velocity = Vector2.zero;
                    _angularVelocity = 0f;
                    _resting = true;

                    float z = transform.eulerAngles.z;
                    float flatZ = Mathf.Abs(Mathf.DeltaAngle(z, 0f)) <= 90f ? 0f : 180f;
                    transform.rotation = Quaternion.Euler(0f, 0f, flatZ);
                    return;
                }
            }
            else
            {
                transform.position = pos + step;
                transform.Rotate(0f, 0f, _angularVelocity * dt);
            }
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
    }
}
