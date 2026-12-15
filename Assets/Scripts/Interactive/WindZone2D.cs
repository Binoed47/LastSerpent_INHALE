using System.Collections.Generic;
using UnityEngine;

namespace MonoPath
{
    public class WindZone2D : MonoBehaviour
    {
        public Vector2 windDirection = Vector2.left;
        public float forceMagnitude = 42f;
        public float zoneWidth = 8f;
        public float zoneHeight = 5f;
        public Transform emitterPoint;
        public float gustDuration = 3.5f;
        public float calmDuration = 2.2f;
        public float cycleOffset = 0f;

        private readonly List<Transform> _streaks = new List<Transform>();
        private readonly List<SpriteRenderer> _streakRenderers = new List<SpriteRenderer>();
        private float _gustStrength;

        public bool IsGustActive
        {
            get
            {
                float period = gustDuration + calmDuration;
                float t = (Time.time + cycleOffset) % period;
                return t < gustDuration;
            }
        }

        private void Start()
        {
            for (int i = 0; i < 12; i++)
            {
                var go = new GameObject("WindStreak");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralSprites.Square;
                sr.color = new Color(0.55f, 0.88f, 1f, 0.38f);
                sr.sortingOrder = 2;
                go.transform.localScale = new Vector3(1.2f, 0.055f, 1f);
                go.transform.localPosition = new Vector3(
                    Random.Range(-zoneWidth * 0.45f, zoneWidth * 0.45f),
                    Random.Range(-zoneHeight * 0.4f, zoneHeight * 0.4f),
                    0f);
                _streaks.Add(go.transform);
                _streakRenderers.Add(sr);
            }
        }

        private void Update()
        {
            bool active = IsGustActive;
            _gustStrength = Mathf.MoveTowards(_gustStrength, active ? 1f : 0f, Time.deltaTime * 3.2f);
            float streakSpeed = Mathf.Lerp(1.6f, 10.5f, _gustStrength);
            float streakAlpha = Mathf.Lerp(0.06f, 0.55f, _gustStrength);

            Vector2 dir = windDirection.normalized;
            for (int i = 0; i < _streaks.Count; i++)
            {
                var s = _streaks[i];
                _streakRenderers[i].color = new Color(0.55f, 0.88f, 1f, streakAlpha);
                s.localPosition += (Vector3)(dir * streakSpeed * Time.deltaTime);
                if (dir.x < 0 && s.localPosition.x < -zoneWidth * 0.5f)
                    s.localPosition = new Vector3(zoneWidth * 0.5f, Random.Range(-zoneHeight * 0.4f, zoneHeight * 0.4f), 0f);
                else if (dir.x > 0 && s.localPosition.x > zoneWidth * 0.5f)
                    s.localPosition = new Vector3(-zoneWidth * 0.5f, Random.Range(-zoneHeight * 0.4f, zoneHeight * 0.4f), 0f);
                else if (dir.y > 0 && s.localPosition.y > zoneHeight * 0.5f)
                    s.localPosition = new Vector3(Random.Range(-zoneWidth * 0.45f, zoneWidth * 0.45f), -zoneHeight * 0.5f, 0f);
            }

            var mainCam = Camera.main;
            if (mainCam != null)
            {
                float dist = Mathf.Abs(mainCam.transform.position.x - transform.position.x);
                float prox = 1f - Mathf.Clamp01((dist - zoneWidth * 0.5f) / 14f);
                prox = prox * prox * (3f - 2f * prox);
                float gustSmooth = _gustStrength * _gustStrength * (3f - 2f * _gustStrength);
                float windIntensity = prox * Mathf.Lerp(0.12f, 0.72f, gustSmooth);
                AudioManager.Instance?.ReportWindIntensity(windIntensity);
            }
        }

        private bool IsBlockedFor(Vector2 targetPos)
        {
            if (emitterPoint == null) return false;
            Vector2 origin = emitterPoint.position;
            Vector2 toTarget = targetPos - origin;
            float dist = toTarget.magnitude;
            if (dist < 0.1f) return false;
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, toTarget.normalized, dist);
            foreach (var h in hits)
            {
                if (h.collider != null && h.collider.GetComponent<WindBlocker>() != null)
                    return true;
            }
            return false;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!IsGustActive) return;

            if (other.TryGetComponent<PlayerController2D>(out var player))
            {
                if (!IsBlockedFor(player.transform.position))
                {
                    player.ApplyWindBlowback(windDirection.normalized * forceMagnitude);
                }
            }
            else if (other.attachedRigidbody != null && other.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic && other.GetComponent<WindBlocker>() == null)
            {
                if (!IsBlockedFor(other.transform.position))
                {
                    other.attachedRigidbody.AddForce(windDirection.normalized * (forceMagnitude * 0.4f), ForceMode2D.Force);
                }
            }
        }
    }
}
