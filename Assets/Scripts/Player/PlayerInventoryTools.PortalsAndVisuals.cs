using UnityEngine;

namespace MonoPath
{
    public partial class PlayerInventoryTools
    {
        private void FirePortal(bool isBlue)
        {
            Vector2 origin = (Vector2)transform.position + _aimDir * 0.4f;
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, _aimDir, 45f);
            if (hits == null || hits.Length == 0) return;

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            RaycastHit2D chosen = default;
            bool found = false;
            for (int i = 0; i < hits.Length; i++)
            {
                var h = hits[i];
                if (h.collider == null || h.collider.isTrigger || h.collider == _playerCol) continue;
                var rb = h.collider.attachedRigidbody;
                if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic) continue;
                if (h.collider.GetComponent<PortalSurface>() != null) continue;
                chosen = h;
                found = true;
                break;
            }

            if (!found) return;

            PortalSurface portal = isBlue ? _bluePortal : _orangePortal;
            if (portal == null)
            {
                portal = CreatePortalObject(isBlue);
                if (isBlue) _bluePortal = portal;
                else _orangePortal = portal;
            }

            Vector2 n = chosen.normal.sqrMagnitude > 0.01f ? chosen.normal.normalized : -_aimDir;
            portal.transform.position = chosen.point + n * 0.08f;
            portal.transform.right = n;
            portal.exitNormal = n;
            portal.surfaceCollider = chosen.collider;

            if (_bluePortal != null && _orangePortal != null)
            {
                _bluePortal.linkedPortal = _orangePortal;
                _orangePortal.linkedPortal = _bluePortal;
            }

            _lastPortalWasBlue = isBlue;
            UpdatePortalGunTint();
            AudioManager.Instance?.PlayPortalPlace();
        }

        private PortalSurface CreatePortalObject(bool isBlue)
        {
            var go = new GameObject(isBlue ? "BluePortal" : "OrangePortal");
            go.transform.localScale = new Vector3(0.42f, 1.95f, 1f);

            Color col = isBlue ? new Color(0.15f, 0.92f, 2.4f, 1f) : new Color(2.4f, 0.62f, 0.10f, 1f);
            Color secCol = isBlue ? new Color(0.45f, 0.25f, 2.1f, 1f) : new Color(2.2f, 0.22f, 0.35f, 1f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Circle;
            sr.sortingOrder = 5;

            var rtxShader = Shader.Find("MonoPath/PortalRTX2D");
            if (rtxShader != null)
            {
                var mat = new Material(rtxShader);
                mat.SetColor("_PortalColor", col);
                mat.SetColor("_SecondaryColor", secCol);
                mat.SetFloat("_SwirlSpeed", 3.2f);
                sr.material = mat;
                sr.color = Color.white;
            }
            else
            {
                sr.color = col;
            }

            var glowGo = new GameObject("OuterGlow");
            glowGo.transform.SetParent(go.transform, false);
            glowGo.transform.localScale = new Vector3(3.2f, 1.65f, 1f);
            var gsr = glowGo.AddComponent<SpriteRenderer>();
            gsr.sprite = ProceduralSprites.Glow;
            gsr.color = new Color(col.r, col.g, col.b, 0.55f);
            gsr.sortingOrder = 4;

            var col2d = go.AddComponent<BoxCollider2D>();
            col2d.isTrigger = true;
            col2d.size = new Vector2(1.4f, 0.72f);

            var ps = go.AddComponent<PortalSurface>();
            ps.isBlue = isBlue;
            return ps;
        }

        private void BuildToolVisuals()
        {
            _toolPivot = new GameObject("EquippedToolPivot").transform;
            _toolPivot.SetParent(transform, false);
            _toolPivot.localPosition = new Vector3(0f, 0.14f, 0f);

            BuildGravityGunModel();
            BuildPortalGunModel();

            var mat = new Material(Shader.Find("Sprites/Default"));
            var beamGo = new GameObject("GravBeam");
            beamGo.transform.SetParent(transform, false);
            _gravBeam = beamGo.AddComponent<LineRenderer>();
            _gravBeam.positionCount = 2;
            _gravBeam.startWidth = 0.09f;
            _gravBeam.endWidth = 0.04f;
            _gravBeam.sortingOrder = 7;
            _gravBeam.material = mat;
            _gravBeam.startColor = new Color(0.25f, 0.85f, 1.4f, 0.9f);
            _gravBeam.endColor = new Color(1.4f, 0.65f, 0.2f, 0.9f);
            _gravBeam.enabled = false;

            _stretchArmL = CreateStretchArm("StretchArmL", mat);
            _stretchArmR = CreateStretchArm("StretchArmR", mat);
            _handGripL = CreateGripHand("HandGripL");
            _handGripR = CreateGripHand("HandGripR");
        }

        private void BuildGravityGunModel()
        {
            _gravGunRoot = new GameObject("GravityGunModel").transform;
            _gravGunRoot.SetParent(_toolPivot, false);

            Color gunmetal = new Color(0.28f, 0.30f, 0.34f, 1f);
            Color darkSteel = new Color(0.14f, 0.16f, 0.20f, 1f);
            Color amberMetal = new Color(0.82f, 0.52f, 0.16f, 1f);
            Color coreOrange = new Color(1.45f, 0.68f, 0.16f, 1f);

            // Rear grip & battery pack
            CreatePart(_gravGunRoot, "Grip", new Vector2(0.14f, -0.10f), new Vector2(0.11f, 0.18f), darkSteel, ProceduralSprites.Square, 7, -14f);
            CreatePart(_gravGunRoot, "Battery", new Vector2(0.17f, 0.04f), new Vector2(0.15f, 0.11f), darkSteel, ProceduralSprites.Square, 7);
            // Main chassis & top caution stripe
            CreatePart(_gravGunRoot, "Chassis", new Vector2(0.35f, 0.01f), new Vector2(0.32f, 0.15f), gunmetal, ProceduralSprites.Square, 7);
            CreatePart(_gravGunRoot, "TopAccent", new Vector2(0.35f, 0.075f), new Vector2(0.28f, 0.035f), amberMetal, ProceduralSprites.Square, 8);
            // Zero-point glowing energy core
            _gravCoreGlow = CreatePart(_gravGunRoot, "CoreGlow", new Vector2(0.45f, 0.01f), new Vector2(0.34f, 0.34f), new Color(1.4f, 0.65f, 0.18f, 0.55f), ProceduralSprites.Glow, 7);
            _gravCoreSr = CreatePart(_gravGunRoot, "Core", new Vector2(0.45f, 0.01f), new Vector2(0.13f, 0.13f), coreOrange, ProceduralSprites.Circle, 8);
            // 3 articulated front prongs
            _gravClawTop = CreatePart(_gravGunRoot, "ClawTop", new Vector2(0.56f, 0.09f), new Vector2(0.18f, 0.045f), gunmetal, ProceduralSprites.Square, 8, -16f).transform;
            _gravClawBottom = CreatePart(_gravGunRoot, "ClawBottom", new Vector2(0.56f, -0.07f), new Vector2(0.18f, 0.045f), gunmetal, ProceduralSprites.Square, 8, 16f).transform;
            CreatePart(_gravGunRoot, "ClawCenter", new Vector2(0.57f, 0.01f), new Vector2(0.14f, 0.035f), darkSteel, ProceduralSprites.Square, 8);

            var muzzleGo = new GameObject("GravMuzzleAnchor");
            muzzleGo.transform.SetParent(_gravGunRoot, false);
            muzzleGo.transform.localPosition = new Vector3(0.64f, 0.01f, 0f);
            _gravMuzzleAnchor = muzzleGo.transform;
        }

        private void BuildPortalGunModel()
        {
            _portalGunRoot = new GameObject("PortalGunModel").transform;
            _portalGunRoot.SetParent(_toolPivot, false);

            Color blackFrame = new Color(0.10f, 0.11f, 0.14f, 1f);
            Color apWhite = new Color(0.93f, 0.95f, 0.98f, 1f);
            Color apSilver = new Color(0.72f, 0.76f, 0.82f, 1f);
            Color blueCore = new Color(0.22f, 0.85f, 1.45f, 1f);

            // Handle & rear black frame
            CreatePart(_portalGunRoot, "Handle", new Vector2(0.13f, -0.09f), new Vector2(0.10f, 0.17f), blackFrame, ProceduralSprites.Square, 7, -15f);
            CreatePart(_portalGunRoot, "InnerFrame", new Vector2(0.36f, -0.01f), new Vector2(0.36f, 0.11f), blackFrame, ProceduralSprites.Square, 7);
            // Sleek white Aperture upper shell & rear cap
            CreatePart(_portalGunRoot, "ShellRear", new Vector2(0.23f, 0.03f), new Vector2(0.17f, 0.14f), apWhite, ProceduralSprites.Circle, 8);
            CreatePart(_portalGunRoot, "ShellTop", new Vector2(0.38f, 0.055f), new Vector2(0.28f, 0.09f), apWhite, ProceduralSprites.Square, 8);
            CreatePart(_portalGunRoot, "ShellTrim", new Vector2(0.38f, 0.02f), new Vector2(0.26f, 0.025f), apSilver, ProceduralSprites.Square, 8);
            // Glowing center energy chamber
            _portalCoreGlow = CreatePart(_portalGunRoot, "ChamberGlow", new Vector2(0.37f, 0.01f), new Vector2(0.28f, 0.24f), new Color(0.2f, 0.85f, 1.4f, 0.50f), ProceduralSprites.Glow, 8);
            _portalCoreSr = CreatePart(_portalGunRoot, "ChamberCore", new Vector2(0.37f, 0.01f), new Vector2(0.16f, 0.07f), blueCore, ProceduralSprites.Circle, 9);
            // 3 dark front prongs + emitter muzzle
            CreatePart(_portalGunRoot, "ProngTop", new Vector2(0.56f, 0.08f), new Vector2(0.15f, 0.038f), blackFrame, ProceduralSprites.Square, 8, -14f);
            CreatePart(_portalGunRoot, "ProngBottom", new Vector2(0.56f, -0.06f), new Vector2(0.15f, 0.038f), blackFrame, ProceduralSprites.Square, 8, 14f);
            CreatePart(_portalGunRoot, "ProngCenter", new Vector2(0.55f, 0.01f), new Vector2(0.12f, 0.032f), apSilver, ProceduralSprites.Square, 8);
            _portalTipGlow = CreatePart(_portalGunRoot, "MuzzleGlow", new Vector2(0.62f, 0.01f), new Vector2(0.22f, 0.22f), new Color(0.22f, 0.85f, 1.45f, 0.65f), ProceduralSprites.Glow, 9);

            var muzzleGo = new GameObject("PortalMuzzleAnchor");
            muzzleGo.transform.SetParent(_portalGunRoot, false);
            muzzleGo.transform.localPosition = new Vector3(0.62f, 0.01f, 0f);
            _portalMuzzleAnchor = muzzleGo.transform;
        }

        private static SpriteRenderer CreatePart(Transform parent, string name, Vector2 pos, Vector2 scale, Color col, Sprite sprite, int order, float rotZ = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, 0f, rotZ);
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = col;
            sr.sortingOrder = order;
            return sr;
        }

        private LineRenderer CreateStretchArm(string armName, Material mat)
        {
            var armGo = new GameObject(armName);
            armGo.transform.SetParent(transform, false);
            var lr = armGo.AddComponent<LineRenderer>();
            lr.positionCount = 2;
            lr.startWidth = 0.13f;
            lr.endWidth = 0.11f;
            lr.numCapVertices = 4;
            lr.sortingOrder = 7;
            lr.material = mat;
            var col = new Color(0.12f, 0.15f, 0.23f, 1f);
            lr.startColor = col;
            lr.endColor = col;
            lr.enabled = false;
            return lr;
        }

        private Transform CreateGripHand(string handName)
        {
            var root = new GameObject(handName).transform;
            root.SetParent(transform, false);

            // Shinobi wrist wrap cuff + fingerless glove + skin knuckles
            CreatePart(root, "WrapCuff", new Vector2(-0.08f, 0f), new Vector2(0.11f, 0.13f), new Color(0.36f, 0.39f, 0.44f, 1f), ProceduralSprites.Square, 8);
            CreatePart(root, "Glove", new Vector2(0.01f, 0f), new Vector2(0.13f, 0.13f), new Color(0.13f, 0.16f, 0.24f, 1f), ProceduralSprites.Circle, 8);
            CreatePart(root, "Fingers", new Vector2(0.07f, 0f), new Vector2(0.09f, 0.10f), new Color(0.84f, 0.58f, 0.42f, 1f), ProceduralSprites.Circle, 9);

            root.gameObject.SetActive(false);
            return root;
        }

        private void UpdatePortalGunTint()
        {
            Color mainCol = _lastPortalWasBlue ? new Color(0.22f, 0.85f, 1.45f, 1f) : new Color(1.55f, 0.62f, 0.12f, 1f);
            Color glowCol = new Color(mainCol.r, mainCol.g, mainCol.b, 0.55f);
            if (_portalCoreSr != null) _portalCoreSr.color = mainCol;
            if (_portalCoreGlow != null) _portalCoreGlow.color = glowCol;
            if (_portalTipGlow != null) _portalTipGlow.color = new Color(mainCol.r, mainCol.g, mainCol.b, 0.70f);
        }

        private void UpdateToolVisuals()
        {
            if (_weaponsDropped) return;

            if (_player != null)
            {
                Vector2 armDir = _aimDir;
                if (CurrentSlot == 0 && _heldRb != null)
                {
                    Vector2 toHeld = _heldRb.position - (Vector2)transform.position;
                    if (toHeld.sqrMagnitude > 0.01f) armDir = toHeld.normalized;
                }
                _player.OverrideArmAim = (CurrentSlot == 1 || CurrentSlot == 2 || _heldRb != null);
                _player.OverrideArmAngle = Mathf.Atan2(armDir.y, armDir.x) * Mathf.Rad2Deg;
                _player.HoldingTwoHanded = (CurrentSlot == 1 || CurrentSlot == 2);
            }

            if (_toolPivot == null) return;

            bool showTool = CurrentSlot == 1 || CurrentSlot == 2;
            _toolPivot.gameObject.SetActive(showTool);
            if (_gravGunRoot != null) _gravGunRoot.gameObject.SetActive(CurrentSlot == 1);
            if (_portalGunRoot != null) _portalGunRoot.gameObject.SetActive(CurrentSlot == 2);

            if (showTool)
            {
                float angle = Mathf.Atan2(_aimDir.y, _aimDir.x) * Mathf.Rad2Deg;
                _toolPivot.rotation = Quaternion.Euler(0f, 0f, angle);
                _toolPivot.localScale = new Vector3(1f, _aimDir.x < 0f ? -1f : 1f, 1f);

                if (CurrentSlot == 1)
                {
                    bool holding = _heldRb != null;
                    float pulse = 0.85f + 0.20f * Mathf.Sin(Time.time * (holding ? 14f : 5f));
                    if (_gravClawTop != null) _gravClawTop.localRotation = Quaternion.Euler(0f, 0f, holding ? -26f : -16f);
                    if (_gravClawBottom != null) _gravClawBottom.localRotation = Quaternion.Euler(0f, 0f, holding ? 26f : 16f);
                    if (_gravCoreGlow != null) _gravCoreGlow.color = new Color(1.45f, 0.68f, 0.18f, (holding ? 0.80f : 0.45f) * pulse);
                    if (_gravCoreSr != null) _gravCoreSr.color = new Color(1.5f * pulse, 0.72f * pulse, 0.2f, 1f);
                }
                else
                {
                    UpdatePortalGunTint();
                }
            }

            if (_gravBeam != null)
            {
                bool showBeam = CurrentSlot == 1 && _heldRb != null;
                _gravBeam.enabled = showBeam;
                if (showBeam)
                {
                    Vector3 muzzle = _gravMuzzleAnchor != null ? _gravMuzzleAnchor.position : transform.position;
                    _gravBeam.SetPosition(0, muzzle);
                    _gravBeam.SetPosition(1, _heldRb.position);
                }
            }

            bool showArms = CurrentSlot == 0 && _heldRb != null;
            if (_stretchArmL != null)
            {
                _stretchArmL.enabled = showArms;
                if (showArms)
                {
                    Vector2 startL = (Vector2)transform.position + new Vector2(-0.16f, 0.14f);
                    Vector2 endL = _heldRb.position + new Vector2(-0.34f, 0f);
                    _stretchArmL.SetPosition(0, startL);
                    _stretchArmL.SetPosition(1, endL);
                    UpdateGripHand(_handGripL, startL, endL, true);
                }
                else if (_handGripL != null) _handGripL.gameObject.SetActive(false);
            }
            if (_stretchArmR != null)
            {
                _stretchArmR.enabled = showArms;
                if (showArms)
                {
                    Vector2 startR = (Vector2)transform.position + new Vector2(0.16f, 0.14f);
                    Vector2 endR = _heldRb.position + new Vector2(0.34f, 0f);
                    _stretchArmR.SetPosition(0, startR);
                    _stretchArmR.SetPosition(1, endR);
                    UpdateGripHand(_handGripR, startR, endR, true);
                }
                else if (_handGripR != null) _handGripR.gameObject.SetActive(false);
            }
        }

        private static void UpdateGripHand(Transform hand, Vector2 shoulder, Vector2 gripPos, bool active)
        {
            if (hand == null) return;
            hand.gameObject.SetActive(active);
            if (!active) return;

            hand.position = gripPos;
            Vector2 dir = gripPos - shoulder;
            float angle = dir.sqrMagnitude > 0.001f ? Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg : 0f;
            hand.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void DropWeaponsOnDeath(Vector2 inheritVelocity)
        {
            if (_weaponsDropped) return;
            _weaponsDropped = true;

            ReleaseHeld(false, Vector2.zero);
            if (_gravBeam != null) _gravBeam.enabled = false;
            if (_stretchArmL != null) _stretchArmL.enabled = false;
            if (_stretchArmR != null) _stretchArmR.enabled = false;
            if (_handGripL != null) _handGripL.gameObject.SetActive(false);
            if (_handGripR != null) _handGripR.gameObject.SetActive(false);

            if (_gravGunRoot != null)
            {
                bool equipped = CurrentSlot == 1 && _toolPivot != null && _toolPivot.gameObject.activeSelf;
                Vector3 pos = equipped ? _gravGunRoot.position : transform.position + new Vector3(-0.18f, 0.16f, 0f);
                Quaternion rot = equipped ? _gravGunRoot.rotation : Quaternion.Euler(0f, 0f, Random.Range(-30f, 30f));
                Vector3 scale = equipped ? _gravGunRoot.lossyScale : Vector3.one;
                Vector2 vel = inheritVelocity * 0.45f + new Vector2(Random.Range(1.4f, 3.4f), Random.Range(3.2f, 5.4f));
                DroppedWeapon2D.Spawn(_gravGunRoot, pos, rot, scale, vel, Random.Range(-480f, 480f), 0.22f);
            }

            if (_portalGunRoot != null)
            {
                bool equipped = CurrentSlot == 2 && _toolPivot != null && _toolPivot.gameObject.activeSelf;
                Vector3 pos = equipped ? _portalGunRoot.position : transform.position + new Vector3(0.18f, 0.20f, 0f);
                Quaternion rot = equipped ? _portalGunRoot.rotation : Quaternion.Euler(0f, 0f, Random.Range(-30f, 30f));
                Vector3 scale = equipped ? _portalGunRoot.lossyScale : Vector3.one;
                Vector2 vel = inheritVelocity * 0.45f + new Vector2(Random.Range(-3.4f, -1.4f), Random.Range(3.6f, 5.8f));
                DroppedWeapon2D.Spawn(_portalGunRoot, pos, rot, scale, vel, Random.Range(-480f, 480f), 0.22f);
            }

            if (_toolPivot != null) _toolPivot.gameObject.SetActive(false);
        }
    }
}
