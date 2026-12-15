using UnityEngine;

namespace MonoPath
{
    public class GuillotineHazard : MonoBehaviour
    {
        public float topY;
        public float bottomY;
        public float cycleDuration = 3.2f;
        public float phaseOffset = 0f;
        public Transform spinTarget;
        public float spinSpeed = 480f;

        private void Update()
        {
            float t = (Time.time + phaseOffset) % cycleDuration;
            float p = t / cycleDuration;
            float y;
            float speedMult;
            if (p < 0.55f)
            {
                y = Mathf.Lerp(bottomY, topY, p / 0.55f);
                speedMult = 0.75f;
            }
            else if (p < 0.70f)
            {
                y = topY;
                speedMult = 1.2f;
            }
            else if (p < 0.80f)
            {
                float k = (p - 0.70f) / 0.10f;
                y = Mathf.Lerp(topY, bottomY, k * k);
                speedMult = 2.2f;
            }
            else
            {
                y = bottomY;
                speedMult = 0.9f;
            }

            Vector3 pos = transform.position;
            pos.y = y;
            transform.position = pos;

            if (spinTarget != null)
            {
                spinTarget.Rotate(0f, 0f, -spinSpeed * speedMult * Time.deltaTime);
            }
        }
    }
}
