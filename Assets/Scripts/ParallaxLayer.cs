using UnityEngine;

namespace MonoPath
{
    public class ParallaxLayer : MonoBehaviour
    {
        public float parallaxFactor = 0.5f;
        public bool pinToCamera = false;
        public bool driftMotes = false;
        public float driftAmplitude = 0.35f;
        public float driftSpeed = 0.8f;

        private Vector3 _origin;
        private Transform _cam;
        private float _phase;

        private void Start()
        {
            _origin = transform.position;
            _phase = Random.Range(0f, Mathf.PI * 2f);
            if (Camera.main != null) _cam = Camera.main.transform;
        }

        private void LateUpdate()
        {
            if (_cam == null && Camera.main != null) _cam = Camera.main.transform;
            if (_cam == null) return;

            Vector3 pos = _origin;
            if (pinToCamera)
            {
                pos.x = _cam.position.x;
                pos.y = _cam.position.y;
            }
            else
            {
                pos.x = _origin.x + _cam.position.x * (1f - parallaxFactor);
            }

            if (driftMotes)
            {
                pos.x += Mathf.Sin(Time.time * driftSpeed + _phase) * driftAmplitude;
                pos.y += Mathf.Cos(Time.time * driftSpeed * 0.7f + _phase) * driftAmplitude;
            }

            transform.position = pos;
        }
    }
}
