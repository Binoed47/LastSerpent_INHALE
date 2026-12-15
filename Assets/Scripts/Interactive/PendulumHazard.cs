using UnityEngine;

namespace MonoPath
{
    public class PendulumHazard : MonoBehaviour
    {
        public float maxAngle = 55f;
        public float speed = 2.0f;
        public float phaseOffset = 0f;
        public Transform spinTarget;
        public float spinSpeed = 520f;

        private void Update()
        {
            float angle = Mathf.Sin(Time.time * speed + phaseOffset) * maxAngle;
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            if (spinTarget != null)
            {
                spinTarget.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);
            }
        }
    }
}
