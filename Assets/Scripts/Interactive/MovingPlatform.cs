using UnityEngine;

namespace MonoPath
{
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3 pointA;
        public Vector3 pointB;
        public float speed = 2.2f;

        private Vector3 _lastPos;
        private Vector2 _currentVel;
        private float _t;

        private void Start()
        {
            _lastPos = transform.position;
        }

        private void FixedUpdate()
        {
            _t += Time.fixedDeltaTime * speed;
            float alpha = 0.5f - 0.5f * Mathf.Cos(_t);
            Vector3 nextPos = Vector3.Lerp(pointA, pointB, alpha);
            _currentVel = (nextPos - _lastPos) / Time.fixedDeltaTime;
            transform.position = nextPos;
            _lastPos = nextPos;
        }

        private void OnCollisionStay2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<PlayerController2D>(out var player))
            {
                foreach (var c in col.contacts)
                {
                    if (c.normal.y < -0.5f)
                    {
                        player.SetPlatformVelocity(_currentVel);
                        break;
                    }
                }
            }
        }
    }
}
