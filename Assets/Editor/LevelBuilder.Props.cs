using UnityEngine;

namespace MonoPath.Editor
{
    public static partial class LevelBuilder
    {
        private static PlayerController2D CreatePlayer(Transform root, Vector3 pos)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.55f, 1.25f);

            var shadow = new GameObject("ContactShadow");
            shadow.transform.SetParent(go.transform, false);
            shadow.transform.localPosition = new Vector3(0f, -0.60f, 0f);
            shadow.transform.localScale = new Vector3(0.9f, 0.25f, 1f);
            var ssr = shadow.AddComponent<SpriteRenderer>();
            ssr.sprite = ProceduralSprites.Glow;
            ssr.color = new Color(0f, 0f, 0f, 0.48f);
            ssr.sortingOrder = 2;

            var player = go.AddComponent<PlayerController2D>();
            player.BuildCharacterRig();
            go.AddComponent<PlayerInventoryTools>();
            return player;
        }

        private static GameObject CreateBlock(Transform root, string name, Vector2 pos, Vector2 size, Color col)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.color = col;
            sr.sortingOrder = 1;
            var mat = GetLitMaterial();
            if (mat != null) sr.material = mat;
            go.AddComponent<BoxCollider2D>();

            if (size.y < 1.2f)
            {
                var sh = new GameObject("DropShadow");
                sh.transform.SetParent(go.transform, false);
                sh.transform.localPosition = new Vector3(0f, -0.85f, 0f);
                sh.transform.localScale = new Vector3(1.04f, 1.4f, 1f);
                var ssr = sh.AddComponent<SpriteRenderer>();
                ssr.sprite = ProceduralSprites.Glow;
                ssr.color = new Color(0f, 0f, 0f, 0.42f);
                ssr.sortingOrder = 0;
            }

            return go;
        }

        private static void CreateCrate(Transform root, string name, Vector2 pos, Vector2 size, float mass, bool buoyant, bool windBlocker)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Crate;
            sr.color = buoyant ? new Color(0.85f, 0.72f, 0.45f, 1f) : AmberCol;
            sr.sortingOrder = 3;
            go.AddComponent<BoxCollider2D>();
            var rb = go.AddComponent<Rigidbody2D>();
            rb.mass = mass;
            rb.gravityScale = 2.5f;
            rb.linearDamping = 1.2f;

            var shadow = new GameObject("ContactShadow");
            shadow.transform.SetParent(go.transform, false);
            shadow.transform.localPosition = new Vector3(0f, -0.52f, 0f);
            shadow.transform.localScale = new Vector3(1.25f, 0.25f, 1f);
            var ssr = shadow.AddComponent<SpriteRenderer>();
            ssr.sprite = ProceduralSprites.Glow;
            ssr.color = new Color(0f, 0f, 0f, 0.45f);
            ssr.sortingOrder = 2;

            if (buoyant) go.AddComponent<BuoyantCrate>();
            if (windBlocker) go.AddComponent<WindBlocker>();
        }

        private static void CreateBoulder(Transform root, Vector2 pos, float radius, bool windBlocker = false)
        {
            var go = new GameObject("Boulder");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(radius * 2f, radius * 2f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            var stoneSprite = Resources.Load<Sprite>("Sprites/StoneBall");
            sr.sprite = stoneSprite != null ? stoneSprite : ProceduralSprites.Circle;
            sr.color = stoneSprite != null ? Color.white : new Color(0.65f, 0.65f, 0.70f, 1f);
            sr.sortingOrder = 3;
            go.AddComponent<CircleCollider2D>();
            var rb = go.AddComponent<Rigidbody2D>();
            rb.mass = 4f;
            rb.gravityScale = 2.5f;
            rb.angularDamping = 0.8f;
            if (windBlocker) go.AddComponent<WindBlocker>();
        }

        private static void CreateWheeledCart(Transform root, Vector2 pos)
        {
            var cart = new GameObject("WheeledCart");
            cart.transform.SetParent(root, false);
            cart.transform.position = pos;
            cart.transform.localScale = new Vector3(1.8f, 0.7f, 1f);
            var sr = cart.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Crate;
            sr.color = AmberCol;
            sr.sortingOrder = 3;
            cart.AddComponent<BoxCollider2D>();
            var rb = cart.AddComponent<Rigidbody2D>();
            rb.mass = 3f;
            rb.gravityScale = 2.5f;
            rb.freezeRotation = true;
            cart.AddComponent<WindBlocker>();

            for (int i = -1; i <= 1; i += 2)
            {
                var w = new GameObject("Wheel");
                w.transform.SetParent(cart.transform, false);
                w.transform.localPosition = new Vector3(i * 0.35f, -0.55f, 0f);
                w.transform.localScale = new Vector3(0.28f, 0.7f, 1f);
                var wsr = w.AddComponent<SpriteRenderer>();
                wsr.sprite = ProceduralSprites.Circle;
                wsr.color = new Color(0.35f, 0.35f, 0.40f, 1f);
                wsr.sortingOrder = 4;
            }
        }

        private static void CreateMovingPlatform(Transform root, Vector2 posA, Vector2 posB, Vector2 size, float speed)
        {
            var go = CreateBlock(root, "MovingPlatform", posA, size, PlatformCol);
            var mp = go.AddComponent<MovingPlatform>();
            mp.pointA = posA;
            mp.pointB = posB;
            mp.speed = speed;
        }

        private static void CreateRopePlatform(Transform root, Vector2 pos, Vector2 size, float ropeLen)
        {
            var anchor = new GameObject("RopeAnchor");
            anchor.transform.SetParent(root, false);
            anchor.transform.position = pos + Vector2.up * ropeLen;
            var anchorRb = anchor.AddComponent<Rigidbody2D>();
            anchorRb.bodyType = RigidbodyType2D.Static;

            var plat = CreateBlock(root, "RopePlatform", pos, size, PlatformCol);
            var rb = plat.AddComponent<Rigidbody2D>();
            rb.mass = 20f;
            rb.gravityScale = 2f;
            rb.linearDamping = 2.5f;
            rb.angularDamping = 3f;
            rb.freezeRotation = true;

            var joint = plat.AddComponent<HingeJoint2D>();
            joint.connectedBody = anchorRb;
            joint.anchor = Vector2.zero;
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = Vector2.down * ropeLen;

            var rope = new GameObject("RopeLine");
            rope.transform.SetParent(plat.transform, false);
            rope.transform.localPosition = new Vector3(0f, ropeLen * 0.5f / size.y, 0f);
            rope.transform.localScale = new Vector3(0.06f / size.x, ropeLen / size.y, 1f);
            var sr = rope.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.color = new Color(0.55f, 0.55f, 0.6f, 0.8f);
            sr.sortingOrder = 0;
        }

        private static void CreatePendulum(Transform root, Vector2 pivotPos, float length, float maxAngle, float speed, float phase)
        {
            var pivot = new GameObject("PendulumPivot");
            pivot.transform.SetParent(root, false);
            pivot.transform.position = pivotPos;
            var p = pivot.AddComponent<PendulumHazard>();
            p.maxAngle = maxAngle;
            p.speed = speed;
            p.phaseOffset = phase;

            var chain = new GameObject("Chain");
            chain.transform.SetParent(pivot.transform, false);
            chain.transform.localPosition = new Vector3(0f, -length * 0.5f, 0f);
            chain.transform.localScale = new Vector3(0.12f, length, 1f);
            var csr = chain.AddComponent<SpriteRenderer>();
            csr.sprite = ProceduralSprites.Square;
            csr.color = new Color(0.45f, 0.45f, 0.50f, 1f);
            csr.sortingOrder = 2;

            var ball = new GameObject("SpikeBall");
            ball.transform.SetParent(pivot.transform, false);
            ball.transform.localPosition = new Vector3(0f, -length, 0f);
            ball.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
            var bsr = ball.AddComponent<SpriteRenderer>();
            var sawSprite = Resources.Load<Sprite>("Sprites/SawBlade");
            bsr.sprite = sawSprite != null ? sawSprite : ProceduralSprites.SpikeBall;
            bsr.color = sawSprite != null ? Color.white : HazardCol;
            bsr.sortingOrder = 4;
            p.spinTarget = ball.transform;
            var col = ball.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
            var hz = ball.AddComponent<HazardZone>();
            hz.deathReason = "Hit by swinging spike ball";
        }

        private static void CreateGuillotine(Transform root, Vector2 pos, float bottomY, float topY, float cycle, float phase)
        {
            var assembly = new GameObject("GuillotineAssembly");
            assembly.transform.SetParent(root, false);

            float floorY = bottomY - 1.1f;
            float barTopY = topY + 1.35f;
            float barH = barTopY - floorY;
            float barCenterY = floorY + barH * 0.5f;

            CreateBarPiece(assembly.transform, "GuillotineBar", new Vector2(pos.x, barCenterY), new Vector2(0.34f, barH), new Color(0.18f, 0.20f, 0.24f, 1f), 2, true);
            CreateBarPiece(assembly.transform, "GuillotineSlot", new Vector2(pos.x, barCenterY), new Vector2(0.11f, Mathf.Max(0.5f, barH - 0.24f)), new Color(0.05f, 0.06f, 0.08f, 1f), 3, false);
            CreateBarPiece(assembly.transform, "GuillotineTopCap", new Vector2(pos.x, barTopY), new Vector2(0.78f, 0.32f), new Color(0.24f, 0.27f, 0.32f, 1f), 3, true);
            CreateBarPiece(assembly.transform, "GuillotineBase", new Vector2(pos.x, floorY + 0.08f), new Vector2(0.72f, 0.16f), new Color(0.22f, 0.24f, 0.29f, 1f), 3, true);

            var go = new GameObject("Guillotine");
            go.transform.SetParent(assembly.transform, false);
            go.transform.position = pos;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.96f;

            var g = go.AddComponent<GuillotineHazard>();
            g.bottomY = bottomY;
            g.topY = topY;
            g.cycleDuration = cycle;
            g.phaseOffset = phase;
            g.spinSpeed = 480f;

            var hz = go.AddComponent<HazardZone>();
            hz.deathReason = "Sliced by guillotine blade";

            var bladeVisual = new GameObject("BladeVisual");
            bladeVisual.transform.SetParent(go.transform, false);
            bladeVisual.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
            var bsr = bladeVisual.AddComponent<SpriteRenderer>();
            var bladeSprite = Resources.Load<Sprite>("Sprites/GuillotineBlade");
            bsr.sprite = bladeSprite != null ? bladeSprite : ProceduralSprites.SpikeBall;
            bsr.color = bladeSprite != null ? Color.white : HazardCol;
            bsr.sortingOrder = 4;
            g.spinTarget = bladeVisual.transform;

            var axleHub = new GameObject("AxleHub");
            axleHub.transform.SetParent(go.transform, false);
            axleHub.transform.localScale = new Vector3(0.28f, 0.28f, 1f);
            var hsr = axleHub.AddComponent<SpriteRenderer>();
            hsr.sprite = ProceduralSprites.Circle;
            hsr.color = new Color(0.38f, 0.42f, 0.48f, 1f);
            hsr.sortingOrder = 5;

            var axleBolt = new GameObject("AxleBolt");
            axleBolt.transform.SetParent(go.transform, false);
            axleBolt.transform.localScale = new Vector3(0.12f, 0.12f, 1f);
            var asr = axleBolt.AddComponent<SpriteRenderer>();
            asr.sprite = ProceduralSprites.Circle;
            asr.color = new Color(0.12f, 0.14f, 0.18f, 1f);
            asr.sortingOrder = 6;
        }

        private static void CreateBarPiece(Transform parent, string name, Vector2 pos, Vector2 size, Color col, int sortingOrder, bool useLit)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.color = col;
            sr.sortingOrder = sortingOrder;
            if (useLit)
            {
                var mat = GetLitMaterial();
                if (mat != null) sr.material = mat;
            }
        }

        private static void CreateSpikes(Transform root, Vector2 startPos, int count)
        {
            const string spikeTexPath = "Assets/Resources/Sprites/Spike.png";
            if (UnityEditor.AssetImporter.GetAtPath(spikeTexPath) is UnityEditor.TextureImporter ti &&
                (ti.textureType != UnityEditor.TextureImporterType.Sprite || ti.filterMode != FilterMode.Point || Mathf.Abs(ti.spritePixelsPerUnit - 16f) > 0.01f))
            {
                ti.textureType = UnityEditor.TextureImporterType.Sprite;
                ti.spriteImportMode = UnityEditor.SpriteImportMode.Single;
                ti.spritePixelsPerUnit = 16f;
                ti.filterMode = FilterMode.Point;
                ti.mipmapEnabled = false;
                ti.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
            var spikeSprite = Resources.Load<Sprite>("Sprites/Spike");

            for (int i = 0; i < count; i++)
            {
                var go = new GameObject($"Spike_{i}");
                go.transform.SetParent(root, false);
                go.transform.position = startPos + Vector2.down * 0.09f + Vector2.right * (i * 0.9f - (count - 1) * 0.45f);
                go.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = spikeSprite != null ? spikeSprite : ProceduralSprites.Triangle;
                sr.color = spikeSprite != null ? Color.white : HazardCol;
                sr.sortingOrder = 4;
                var col = go.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = new Vector2(0.6f, 0.6f);
                var hz = go.AddComponent<HazardZone>();
                hz.deathReason = "Impaled on spikes";
            }
        }

        private static void CreateWaterZone(Transform root, Vector2 pos, Vector2 size, float surfaceY)
        {
            var go = new GameObject("WaterZone");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = size;
            var wz = go.AddComponent<WaterZone2D>();
            wz.width = size.x;
            wz.height = size.y;
            wz.surfaceY = surfaceY;
        }

        private static void CreateWindZone(Transform root, Vector2 pos, Vector2 size, Vector2 dir, float force, Vector2 emitterPos)
        {
            var go = new GameObject("WindZone");
            go.transform.SetParent(root, false);
            go.transform.position = pos;

            var bg = new GameObject("WindBg");
            bg.transform.SetParent(go.transform, false);
            bg.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.color = WindCol;
            sr.sortingOrder = 0;

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = size;

            var emitter = new GameObject("WindEmitter");
            emitter.transform.SetParent(go.transform, false);
            emitter.transform.position = emitterPos;

            var wz = go.AddComponent<WindZone2D>();
            wz.windDirection = dir;
            wz.forceMagnitude = force;
            wz.zoneWidth = size.x;
            wz.zoneHeight = size.y;
            wz.emitterPoint = emitter.transform;
        }

        private static GateDoor CreateGate(Transform root, Vector2 closedPos, Vector2 size, Vector2 openPos)
        {
            var go = CreateBlock(root, "GateDoor", closedPos, size, AmberCol);
            var gd = go.AddComponent<GateDoor>();
            gd.closedPos = closedPos;
            gd.openPos = openPos;
            return gd;
        }

        private static void CreatePressurePlate(Transform root, Vector2 pos, GateDoor gate)
        {
            var go = new GameObject("PressurePlate");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(1.8f, 0.22f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.color = AmberCol;
            sr.sortingOrder = 4;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1f, 1.8f);
            var pp = go.AddComponent<PressurePlate>();
            pp.linkedGate = gate;
            pp.plateRenderer = sr;
        }

        private static void CreateRelic(Transform root, Vector2 pos, string relicName)
        {
            var go = new GameObject($"Relic_{relicName}");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Square;
            sr.color = AmberCol;
            sr.sortingOrder = 5;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.8f;

            var glow = new GameObject("Glow");
            glow.transform.SetParent(go.transform, false);
            glow.transform.localScale = new Vector3(2.4f, 2.4f, 1f);
            var gsr = glow.AddComponent<SpriteRenderer>();
            gsr.sprite = ProceduralSprites.Glow;
            gsr.color = new Color(AmberCol.r, AmberCol.g, AmberCol.b, 0.45f);
            gsr.sortingOrder = 4;

            var ap = go.AddComponent<AchievementPickup>();
            ap.relicName = relicName;
        }

        private static void CreateFinishPortal(Transform root, Vector3 pos)
        {
            var go = new GameObject("FinishPortal");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(1.6f, 2.4f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.Glow;
            sr.color = AmberCol;
            sr.sortingOrder = 5;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.9f, 1.1f);
            go.AddComponent<FinishPortal>();
        }
    }
}
