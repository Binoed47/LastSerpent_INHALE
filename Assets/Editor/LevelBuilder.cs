using UnityEngine;

namespace MonoPath.Editor
{
    public class LevelData
    {
        public string levelName;
        public Transform root;
        public PlayerController2D player;
        public Vector3 startPos;
        public Vector3 finishPos;
        public float minX;
        public float maxX;
    }

    public static partial class LevelBuilder
    {
        private static readonly Color GroundCol = new Color(0.13f, 0.14f, 0.17f, 1f);
        private static readonly Color PlatformCol = new Color(0.22f, 0.24f, 0.28f, 1f);
        private static readonly Color AmberCol = new Color(0.96f, 0.65f, 0.14f, 1f);
        private static readonly Color HazardCol = new Color(0.88f, 0.28f, 0.34f, 1f);
        private static readonly Color WindCol = new Color(0.55f, 0.85f, 1f, 0.10f);

        private static Material _litMat;

        public static LevelData BuildLevel(int index)
        {
            var root = new GameObject($"Level_{index + 1}").transform;
            return index == 0 ? BuildLevel1(root) : BuildLevel2(root);
        }

        private static LevelData BuildLevel1(Transform root)
        {
            var data = new LevelData
            {
                levelName = "1. THE HOLLOW",
                root = root,
                startPos = new Vector3(0f, 1.4f, 0f),
                finishPos = new Vector3(128f, 1.5f, 0f),
                minX = -6f,
                maxX = 136f
            };

            BuildRoomBackdrop(root);

            // Section 1: Start & Puzzle 1
            CreateFloorBlock(root, "Ground_1", 8f, 0f, 26f, GroundCol);
            CreateBlock(root, "LeftWall", new Vector2(-5.5f, 5f), new Vector2(1f, 14f), GroundCol);
            CreateCrate(root, "Crate_1", new Vector2(7f, 0.8f), new Vector2(1.3f, 1.3f), 3f, false, false);
            CreateFloorBlock(root, "HighLedge_1", 23f, 4f, 14f, GroundCol);
            CreateBlock(root, "RelicLedge_1", new Vector2(8.5f, 5.0f), new Vector2(3.5f, 0.5f), PlatformCol);
            CreateRelic(root, new Vector2(8.5f, 5.9f), "Hollow Echo I");

            // Section 2: Pendulum hazard
            CreatePendulum(root, new Vector2(24f, 10.0f), 4.6f, 50f, 2.1f, 0f);

            // Section 3: Water Zone + Buoyant Crate
            CreateFloorBlock(root, "WaterFloor", 37.5f, -3f, 15f, GroundCol);
            CreateWaterZone(root, new Vector2(37.5f, -1.0f), new Vector2(15f, 4.0f), 1.0f);
            CreateCrate(root, "BuoyantCrate", new Vector2(28.5f, 4.7f), new Vector2(1.5f, 1.1f), 2.0f, true, false);
            CreateFloorBlock(root, "Ground_2", 48f, 1f, 6f, GroundCol);

            // Section 4: Moving Platform over Spike Pit
            CreateSpikes(root, new Vector2(56.5f, -2.5f), 11);
            CreateFloorBlock(root, "SpikePitFloor", 56.5f, -3f, 11f, GroundCol);
            CreateMovingPlatform(root, new Vector2(53f, 1.0f), new Vector2(60f, 2.2f), new Vector2(3.2f, 0.5f), 1.8f);

            // Section 5: Puzzle 2 - Boulder + Pressure Plate + Gate
            CreateFloorBlock(root, "Ground_3", 70f, 1f, 16f, GroundCol);
            CreateBoulder(root, new Vector2(64.5f, 2.0f), 0.7f);
            var gate1 = CreateGate(root, new Vector2(74f, 3.0f), new Vector2(0.8f, 4.0f), new Vector2(74f, 6.8f));
            CreatePressurePlate(root, new Vector2(70f, 1.08f), gate1);
            CreateBlock(root, "RelicLedge_2", new Vector2(72.5f, 5.5f), new Vector2(3.0f, 0.5f), PlatformCol);
            CreateRelic(root, new Vector2(72.5f, 6.3f), "Hollow Echo II");
            CreateBlock(root, "StepLedge_2", new Vector2(69.5f, 3.3f), new Vector2(2.6f, 0.45f), PlatformCol);

            // Section 6: Wind Zone + WindBlocker Crate
            CreateFloorBlock(root, "Ground_4", 92f, 1f, 28f, GroundCol);
            CreateBlock(root, "WindCrateStopLip", new Vector2(105.6f, 1.175f), new Vector2(0.35f, 0.35f), GroundCol);
            CreateBlock(root, "WindCeiling", new Vector2(92f, 6.5f), new Vector2(24f, 1.2f), GroundCol);
            CreateWindZone(root, new Vector2(92f, 3.5f), new Vector2(16f, 5.0f), Vector2.left, 46f, new Vector2(100f, 3.0f));
            CreateCrate(root, "WindBlockerCrate", new Vector2(81.5f, 1.8f), new Vector2(1.4f, 1.6f), 4.0f, false, true);

            // Section 7: Rope-Suspended Bridge + Guillotine + Finish
            CreateRopePlatform(root, new Vector2(109.3f, 1.2f), new Vector2(4.8f, 0.45f), 4.5f);
            CreateSpikes(root, new Vector2(109.3f, -2.5f), 6);
            CreateFloorBlock(root, "PitFloor_2", 109.3f, -3f, 7f, GroundCol);

            CreateFloorBlock(root, "Ground_5", 121.5f, 1f, 19f, GroundCol);
            CreateGuillotine(root, new Vector2(118f, 4.8f), 2.1f, 5.2f, 2.8f, 0f);
            CreateBlock(root, "RelicLedge_3", new Vector2(122.5f, 4.0f), new Vector2(2.6f, 0.45f), PlatformCol);
            CreateRelic(root, new Vector2(122.5f, 4.8f), "Hollow Echo III");

            CreateFinishPortal(root, data.finishPos);
            data.player = CreatePlayer(root, data.startPos);

            return data;
        }

        private static LevelData BuildLevel2(Transform root)
        {
            var data = new LevelData
            {
                levelName = "2. THE FOUNDRY",
                root = root,
                startPos = new Vector3(0f, 1.4f, 0f),
                finishPos = new Vector3(132f, 2.5f, 0f),
                minX = -6f,
                maxX = 140f
            };

            BuildRoomBackdrop(root);

            // Section 1: Start + Guillotine + Crate step
            CreateFloorBlock(root, "Ground_1", 10f, 0f, 28f, GroundCol);
            CreateBlock(root, "LeftWall", new Vector2(-5.5f, 5f), new Vector2(1f, 14f), GroundCol);
            CreateGuillotine(root, new Vector2(8f, 3.8f), 1.1f, 4.2f, 2.4f, 0f);
            CreateCrate(root, "Crate_1", new Vector2(14f, 0.8f), new Vector2(1.3f, 1.3f), 3f, false, false);
            CreateFloorBlock(root, "HighLedge_1", 25f, 4f, 10f, GroundCol);

            // Section 2: Pendulum + Moving Platform
            CreatePendulum(root, new Vector2(25f, 10.0f), 4.6f, 52f, 2.3f, 0f);
            CreateSpikes(root, new Vector2(36f, -2.5f), 12);
            CreateFloorBlock(root, "PitFloor_1", 36f, -3f, 12f, GroundCol);
            CreateMovingPlatform(root, new Vector2(32f, 2.5f), new Vector2(40f, 2.5f), new Vector2(3.0f, 0.5f), 2.1f);

            // Section 3: Wheeled Cart + Pressure Plate + Gate + Relic 1
            CreateFloorBlock(root, "Ground_2", 52f, 1f, 20f, GroundCol);
            CreateWheeledCart(root, new Vector2(45f, 2.0f));
            var gate = CreateGate(root, new Vector2(59f, 3.0f), new Vector2(0.8f, 4.0f), new Vector2(59f, 6.8f));
            CreatePressurePlate(root, new Vector2(54f, 1.08f), gate);
            CreateBlock(root, "RelicLedge_1", new Vector2(50f, 4.2f), new Vector2(2.6f, 0.45f), PlatformCol);
            CreateRelic(root, new Vector2(50f, 5.0f), "Foundry Core I");

            // Section 4: Water Zone + Buoyant Crate
            CreateFloorBlock(root, "WaterFloor", 70f, -3f, 16f, GroundCol);
            CreateWaterZone(root, new Vector2(70f, -1.0f), new Vector2(16f, 4.0f), 1.0f);
            CreateCrate(root, "BuoyantCrate", new Vector2(61f, 1.8f), new Vector2(1.6f, 1.1f), 2.0f, true, false);
            CreateBlock(root, "WaterCeiling", new Vector2(70f, 5.6f), new Vector2(10f, 0.8f), GroundCol);

            // Section 5: Wind Tunnel + Boulder Blocker + Relic 2
            CreateFloorBlock(root, "Ground_3", 91f, 1f, 26f, GroundCol);
            CreateWindZone(root, new Vector2(91f, 3.5f), new Vector2(16f, 5.0f), Vector2.left, 50f, new Vector2(99f, 3.0f));
            CreateBoulder(root, new Vector2(81f, 2.0f), 0.8f, true);
            CreateBlock(root, "RelicLedge_2", new Vector2(91f, 4.8f), new Vector2(2.6f, 0.45f), PlatformCol);
            CreateRelic(root, new Vector2(91f, 5.6f), "Foundry Core II");

            // Section 6: Rope Bridge + Final Guillotine + Finish
            CreateRopePlatform(root, new Vector2(108f, 1.4f), new Vector2(4.8f, 0.45f), 4.5f);
            CreateSpikes(root, new Vector2(108f, -2.5f), 6);
            CreateFloorBlock(root, "PitFloor_2", 108f, -3f, 7f, GroundCol);

            CreateFloorBlock(root, "Ground_4", 124f, 2f, 22f, GroundCol);
            CreateGuillotine(root, new Vector2(119f, 5.6f), 3.1f, 6.2f, 2.2f, 0.5f);
            CreatePendulum(root, new Vector2(125f, 10.5f), 4.4f, 45f, 2.5f, 1.0f);
            CreateBlock(root, "RelicLedge_3", new Vector2(122f, 5.5f), new Vector2(2.6f, 0.45f), PlatformCol);
            CreateRelic(root, new Vector2(122f, 6.3f), "Foundry Core III");

            CreateFinishPortal(root, data.finishPos);
            data.player = CreatePlayer(root, data.startPos);

            return data;
        }

        private static void CreateFloorBlock(Transform root, string name, float centerX, float topY, float width, Color col)
        {
            const float floorBottomY = -12f;
            float h = topY - floorBottomY;
            float centerY = floorBottomY + h * 0.5f;
            CreateBlock(root, name, new Vector2(centerX, centerY), new Vector2(width, h), col);
        }

        private static Material GetLitMaterial()
        {
            if (_litMat == null)
            {
                _litMat = Resources.Load<Material>("AtmosphericLit2D");
                if (_litMat == null)
                {
                    var sh = Shader.Find("MonoPath/AtmosphericLit2D");
                    if (sh != null) _litMat = new Material(sh);
                }
            }
            return _litMat;
        }
    }
}
