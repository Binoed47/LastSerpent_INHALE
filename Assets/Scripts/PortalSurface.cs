using System.Collections.Generic;
using UnityEngine;

namespace MonoPath
{
    public class PortalSurface : MonoBehaviour
    {
        public bool isBlue;
        public Vector2 exitNormal = Vector2.right;
        public PortalSurface linkedPortal;
        public Collider2D surfaceCollider;

        [Header("Acceleration")]
        public float speedMultiplier = 1.45f;
        public float minExitSpeed = 7.5f;
        public float maxExitSpeed = 34f;

        private class Traveller
        {
            public Rigidbody2D rb;
            public Collider2D col;
            public SpriteRenderer[] origRenderers;
            public Material[] origMaterials;
            public Material origClipMat;
            public Material cloneClipMat;
            public GameObject cloneRoot;
            public SpriteRenderer[] cloneRenderers;
        }

        private readonly List<Traveller> _travellers = new List<Traveller>();
        private static readonly Dictionary<SpriteRenderer, Material> TrueOriginalMaterials = new Dictionary<SpriteRenderer, Material>();
        private Vector3 _baseScale;
        private Shader _clipShader;
        private PlayerController2D _cachedPlayer;

        private static readonly int ClipOriginId = Shader.PropertyToID("_ClipOrigin");
        private static readonly int ClipNormalId = Shader.PropertyToID("_ClipNormal");
        private static readonly int ClipEnabledId = Shader.PropertyToID("_ClipEnabled");

        private void Awake()
        {
            _clipShader = Shader.Find("MonoPath/PortalClip2D");
        }

        private void Start()
        {
            _baseScale = transform.localScale;
        }

        private void OnDisable()
        {
            for (int i = _travellers.Count - 1; i >= 0; i--)
            {
                CleanupTraveller(_travellers[i]);
            }
            _travellers.Clear();
        }

        private void Update()
        {
            float pulse = 1f + 0.06f * Mathf.Sin(Time.time * 6f + (isBlue ? 0f : 3.14f));
            transform.localScale = new Vector3(_baseScale.x, _baseScale.y * pulse, _baseScale.z);

            if (_cachedPlayer == null) _cachedPlayer = FindAnyObjectByType<PlayerController2D>();
            Vector2 listenerPos = _cachedPlayer != null
                ? (Vector2)_cachedPlayer.transform.position
                : (Camera.main != null ? (Vector2)Camera.main.transform.position : (Vector2)transform.position);
            float dist = Vector2.Distance(listenerPos, transform.position);
            float prox = 1f - Mathf.Clamp01((dist - 0.8f) / 4.2f);
            prox = prox * prox * (3f - 2f * prox);
            AudioManager.Instance?.ReportPortalProximity(prox);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (linkedPortal == null || other.isTrigger) return;
            var rb = other.attachedRigidbody;
            if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic) return;

            TryTrackTraveller(rb, other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (rb == null) return;

            for (int i = _travellers.Count - 1; i >= 0; i--)
            {
                if (_travellers[i].rb == rb)
                {
                    CleanupTraveller(_travellers[i]);
                    _travellers.RemoveAt(i);
                }
            }
        }

        private void TryTrackTraveller(Rigidbody2D rb, Collider2D col)
        {
            if (linkedPortal == null || rb == null || col == null) return;
            for (int i = 0; i < _travellers.Count; i++)
            {
                if (_travellers[i].rb == rb) return;
            }

            if (surfaceCollider != null) Physics2D.IgnoreCollision(col, surfaceCollider, true);
            if (linkedPortal.surfaceCollider != null) Physics2D.IgnoreCollision(col, linkedPortal.surfaceCollider, true);

            var origRenderers = rb.GetComponentsInChildren<SpriteRenderer>(true);
            var origMaterials = new Material[origRenderers.Length];
            Material origClipMat = _clipShader != null ? new Material(_clipShader) : null;
            Material cloneClipMat = _clipShader != null ? new Material(_clipShader) : null;

            for (int i = 0; i < origRenderers.Length; i++)
            {
                var sr = origRenderers[i];
                var curMat = sr.sharedMaterial;
                if (!TrueOriginalMaterials.ContainsKey(sr) && curMat != null &&
                    (curMat.shader == null || curMat.shader.name != "MonoPath/PortalClip2D"))
                {
                    TrueOriginalMaterials[sr] = curMat;
                }
                origMaterials[i] = TrueOriginalMaterials.TryGetValue(sr, out var trueMat) ? trueMat : curMat;
                if (origClipMat != null) sr.material = origClipMat;
            }

            var cloneRoot = new GameObject($"PortalClone_{rb.name}");
            var cloneRenderers = new SpriteRenderer[origRenderers.Length];
            for (int i = 0; i < origRenderers.Length; i++)
            {
                var orig = origRenderers[i];
                var cGo = new GameObject(orig.name);
                cGo.transform.SetParent(cloneRoot.transform, false);
                var csr = cGo.AddComponent<SpriteRenderer>();
                csr.sprite = orig.sprite;
                csr.color = orig.color;
                csr.flipX = orig.flipX;
                csr.flipY = orig.flipY;
                csr.sortingLayerID = orig.sortingLayerID;
                csr.sortingOrder = orig.sortingOrder;
                if (cloneClipMat != null) csr.material = cloneClipMat;
                cloneRenderers[i] = csr;
            }

            var t = new Traveller
            {
                rb = rb,
                col = col,
                origRenderers = origRenderers,
                origMaterials = origMaterials,
                origClipMat = origClipMat,
                cloneClipMat = cloneClipMat,
                cloneRoot = cloneRoot,
                cloneRenderers = cloneRenderers
            };

            _travellers.Add(t);
            SyncTravellerVisuals(t);
        }

        private void LateUpdate()
        {
            if (linkedPortal == null) return;

            for (int i = _travellers.Count - 1; i >= 0; i--)
            {
                var t = _travellers[i];
                if (t.rb == null || t.col == null)
                {
                    CleanupTraveller(t);
                    _travellers.RemoveAt(i);
                    continue;
                }

                Vector2 entryNormal = exitNormal.sqrMagnitude > 0.001f ? exitNormal.normalized : Vector2.right;
                Vector2 tangent = new Vector2(-entryNormal.y, entryNormal.x);
                Vector2 relToPortal = t.rb.position - (Vector2)transform.position;
                float signedDist = Vector2.Dot(relToPortal, entryNormal);
                float lateralDist = Mathf.Abs(Vector2.Dot(relToPortal, tangent));
                float approachDot = Vector2.Dot(t.rb.linearVelocity, -entryNormal);

                if (lateralDist < 0.78f && signedDist < 0f && approachDot > 0.05f)
                {
                    Vector2 outNormal = linkedPortal.exitNormal.sqrMagnitude > 0.001f
                        ? linkedPortal.exitNormal.normalized
                        : Vector2.right;
                    float angleDelta = Vector2.SignedAngle(-entryNormal, outNormal);
                    Quaternion rotDelta = Quaternion.Euler(0f, 0f, angleDelta);

                    Vector2 offset = t.rb.position - (Vector2)transform.position;
                    t.rb.position = (Vector2)linkedPortal.transform.position + (Vector2)(rotDelta * offset);

                    Vector2 rotatedVel = rotDelta * t.rb.linearVelocity;
                    float boostedSpeed = Mathf.Clamp(Mathf.Max(rotatedVel.magnitude * speedMultiplier, minExitSpeed), minExitSpeed, maxExitSpeed);
                    Vector2 dir = rotatedVel.sqrMagnitude > 0.01f ? rotatedVel.normalized : outNormal;
                    t.rb.linearVelocity = dir * boostedSpeed;

                    if ((t.rb.constraints & RigidbodyConstraints2D.FreezeRotation) == 0)
                    {
                        t.rb.rotation += angleDelta;
                    }

                    AudioManager.Instance?.PlayPortalTeleport();

                    Rigidbody2D movedRb = t.rb;
                    Collider2D movedCol = t.col;
                    PortalSurface dest = linkedPortal;

                    CleanupTraveller(t);
                    _travellers.RemoveAt(i);
                    dest.TryTrackTraveller(movedRb, movedCol);
                    continue;
                }

                SyncTravellerVisuals(t);
            }
        }

        private void SyncTravellerVisuals(Traveller t)
        {
            if (linkedPortal == null || t.rb == null) return;

            Vector2 entryNormal = exitNormal.sqrMagnitude > 0.001f ? exitNormal.normalized : Vector2.right;
            Vector2 outNormal = linkedPortal.exitNormal.sqrMagnitude > 0.001f ? linkedPortal.exitNormal.normalized : Vector2.right;
            float angleDelta = Vector2.SignedAngle(-entryNormal, outNormal);
            Quaternion rotDelta = Quaternion.Euler(0f, 0f, angleDelta);

            if (t.origClipMat != null)
            {
                t.origClipMat.SetVector(ClipOriginId, new Vector4(transform.position.x, transform.position.y, 0f, 0f));
                t.origClipMat.SetVector(ClipNormalId, new Vector4(entryNormal.x, entryNormal.y, 0f, 0f));
                t.origClipMat.SetFloat(ClipEnabledId, 1f);
            }

            if (t.cloneClipMat != null)
            {
                t.cloneClipMat.SetVector(ClipOriginId, new Vector4(linkedPortal.transform.position.x, linkedPortal.transform.position.y, 0f, 0f));
                t.cloneClipMat.SetVector(ClipNormalId, new Vector4(outNormal.x, outNormal.y, 0f, 0f));
                t.cloneClipMat.SetFloat(ClipEnabledId, 1f);
            }

            if (t.cloneRoot != null)
            {
                Vector2 rbOffset = t.rb.position - (Vector2)transform.position;
                t.cloneRoot.transform.position = (Vector2)linkedPortal.transform.position + (Vector2)(rotDelta * rbOffset);
            }

            Vector3 srcCenter = t.rb.transform.position;
            Vector3 dstCenter = t.cloneRoot != null ? t.cloneRoot.transform.position : Vector3.zero;
            for (int i = 0; i < t.origRenderers.Length; i++)
            {
                var orig = t.origRenderers[i];
                var clone = t.cloneRenderers[i];
                if (orig == null || clone == null) continue;

                clone.enabled = orig.enabled && orig.gameObject.activeInHierarchy;
                clone.sprite = orig.sprite;
                clone.color = orig.color;
                clone.flipX = orig.flipX;
                clone.flipY = orig.flipY;

                Vector3 relPos = orig.transform.position - srcCenter;
                clone.transform.position = dstCenter + rotDelta * relPos;
                clone.transform.rotation = rotDelta * orig.transform.rotation;
                clone.transform.localScale = orig.transform.lossyScale;
            }
        }

        private void CleanupTraveller(Traveller t)
        {
            if (t == null) return;

            if (t.col != null)
            {
                if (surfaceCollider != null) Physics2D.IgnoreCollision(t.col, surfaceCollider, false);
                if (linkedPortal != null && linkedPortal.surfaceCollider != null)
                    Physics2D.IgnoreCollision(t.col, linkedPortal.surfaceCollider, false);
            }

            if (t.origRenderers != null)
            {
                for (int i = 0; i < t.origRenderers.Length; i++)
                {
                    var sr = t.origRenderers[i];
                    if (sr == null) continue;
                    Material restoreMat = null;
                    if (TrueOriginalMaterials.TryGetValue(sr, out var trueMat) && trueMat != null)
                        restoreMat = trueMat;
                    else if (t.origMaterials != null && i < t.origMaterials.Length && t.origMaterials[i] != null &&
                             (t.origMaterials[i].shader == null || t.origMaterials[i].shader.name != "MonoPath/PortalClip2D"))
                        restoreMat = t.origMaterials[i];

                    if (restoreMat != null)
                        sr.sharedMaterial = restoreMat;
                    else
                        sr.material = new Material(Shader.Find("Sprites/Default"));
                }
            }

            if (t.cloneRoot != null) Destroy(t.cloneRoot);
            if (t.origClipMat != null) Destroy(t.origClipMat);
            if (t.cloneClipMat != null) Destroy(t.cloneClipMat);
        }
    }
}
