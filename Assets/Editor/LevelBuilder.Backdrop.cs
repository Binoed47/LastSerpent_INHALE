using System.Collections.Generic;
using UnityEngine;

namespace MonoPath.Editor
{
    public static partial class LevelBuilder
    {
        public static void BuildRoomBackdrop(Transform root)
        {
            var bgGo = new GameObject("Backdrop");
            var bg = bgGo.transform;
            if (root != null) bg.SetParent(root, false);

            var ctrl = bgGo.AddComponent<RoomAndNukeBackground>();
            ctrl.rainBoundsMin = new Vector2(-13.0f, -6.5f);
            ctrl.rainBoundsMax = new Vector2(13.0f, 7.5f);

            BuildOutsideSkyLayer(bg, ctrl);
            BuildRoomWallLayer(bg, ctrl);
        }

        private static void BuildOutsideSkyLayer(Transform bg, RoomAndNukeBackground ctrl)
        {
            var skyLayerGo = new GameObject("OutsideSkyLayer");
            var skyLayer = skyLayerGo.transform;
            skyLayer.SetParent(bg, false);
            var skyPl = skyLayerGo.AddComponent<ParallaxLayer>();
            skyPl.pinToCamera = true;

            CreateBackdropSprite(skyLayer, "SunshowerSky", ProceduralSprites.GradientSky,
                new Vector3(0f, 1.5f, 0f), new Vector3(36f, 26f, 1f),
                new Color(0.75f, 0.88f, 1.0f, 1f), -35);

            CreateBackdropSprite(skyLayer, "SunDisc", ProceduralSprites.Circle,
                new Vector3(5.2f, 4.2f, 0f), new Vector3(1.85f, 1.85f, 1f),
                new Color(1.65f, 1.32f, 0.72f, 1f), -34);

            var sunHalo = CreateBackdropSprite(skyLayer, "SunHalo", ProceduralSprites.Glow,
                new Vector3(5.2f, 4.2f, 0f), new Vector3(7.6f, 7.6f, 1f),
                new Color(1.30f, 0.94f, 0.45f, 0.58f), -33);
            ctrl.sunGlow = sunHalo.transform;

            var hillsSprite = Resources.Load<Sprite>("Sprites/DistantHills");
            if (hillsSprite != null)
            {
                CreateBackdropSprite(skyLayer, "DistantHills", hillsSprite,
                    new Vector3(0f, -2.0f, 0f), new Vector3(1.1f, 1.0f, 1f),
                    new Color(0.85f, 0.92f, 1f, 0.92f), -31);
            }
            else
            {
                for (float hx = -13f; hx <= 13f; hx += 2.1f)
                {
                    float hh = Random.Range(1.2f, 2.8f);
                    float hw = Random.Range(2.2f, 3.8f);
                    CreateBackdropSprite(skyLayer, "DistantHill", ProceduralSprites.Triangle,
                        new Vector3(hx, -3.2f + hh * 0.35f, 0f), new Vector3(hw, hh, 1f),
                        new Color(0.14f, 0.20f, 0.28f, 0.92f), -31);
                }
            }

            var nukeRoot = new GameObject("NukeRoot").transform;
            nukeRoot.SetParent(skyLayer, false);
            nukeRoot.localPosition = new Vector3(-1.5f, -2.2f, 0f);
            ctrl.nukeRoot = nukeRoot;

            ctrl.nukeStem = CreateBackdropSprite(nukeRoot, "NukeStem", ProceduralSprites.Glow,
                Vector3.zero, new Vector3(0.8f, 2.2f, 1f), new Color(0.95f, 0.45f, 0.20f, 0f), -30).GetComponent<SpriteRenderer>();
            ctrl.nukeGroundDust = CreateBackdropSprite(nukeRoot, "NukeGroundDust", ProceduralSprites.Glow,
                Vector3.zero, new Vector3(5.5f, 0.9f, 1f), new Color(0.75f, 0.48f, 0.35f, 0f), -29).GetComponent<SpriteRenderer>();
            ctrl.nukeFireball = CreateBackdropSprite(nukeRoot, "NukeFireball", ProceduralSprites.Glow,
                Vector3.zero, Vector3.one, new Color(2.2f, 1.8f, 1.2f, 0f), -29).GetComponent<SpriteRenderer>();
            ctrl.nukeCapSmoke = CreateBackdropSprite(nukeRoot, "NukeCapSmoke", ProceduralSprites.Glow,
                Vector3.zero, new Vector3(4.5f, 2.2f, 1f), new Color(0.32f, 0.26f, 0.26f, 0f), -28).GetComponent<SpriteRenderer>();
            ctrl.nukeCap = CreateBackdropSprite(nukeRoot, "NukeCap", ProceduralSprites.Glow,
                Vector3.zero, new Vector3(3.6f, 1.8f, 1f), new Color(1.5f, 0.72f, 0.26f, 0f), -28).GetComponent<SpriteRenderer>();
            ctrl.nukeWilsonRing = CreateBackdropSprite(nukeRoot, "NukeWilsonRing", ProceduralSprites.Glow,
                Vector3.zero, new Vector3(3.8f, 0.45f, 1f), new Color(1.25f, 1.30f, 1.40f, 0f), -27).GetComponent<SpriteRenderer>();
            ctrl.nukeShockwave = CreateBackdropSprite(nukeRoot, "NukeShockwave", ProceduralSprites.Glow,
                Vector3.zero, new Vector3(6.5f, 0.65f, 1f), new Color(1.45f, 0.95f, 0.65f, 0f), -27).GetComponent<SpriteRenderer>();

            ctrl.nukeFlash = CreateBackdropSprite(skyLayer, "NukeFlash", ProceduralSprites.Square,
                new Vector3(0f, 1.5f, 0f), new Vector3(36f, 26f, 1f),
                new Color(1.6f, 1.35f, 0.95f, 0f), -25).GetComponent<SpriteRenderer>();

            var rainMat = Resources.Load<Material>("RainSky2D");
            if (rainMat == null)
            {
                var rsh = Shader.Find("MonoPath/RainSky2D");
                if (rsh != null) rainMat = new Material(rsh);
            }
            var rainGo = CreateBackdropSprite(skyLayer, "RainAnim", ProceduralSprites.Square,
                new Vector3(0f, 0.5f, 0f), new Vector3(30f, 16f, 1f),
                Color.white, -26);
            if (rainMat != null) rainGo.GetComponent<SpriteRenderer>().sharedMaterial = rainMat;
        }

        private static void BuildRoomWallLayer(Transform bg, RoomAndNukeBackground ctrl)
        {
            var wallLayerGo = new GameObject("RoomWallLayer");
            var wallLayer = wallLayerGo.transform;
            wallLayer.SetParent(bg, false);
            var wallPl = wallLayerGo.AddComponent<ParallaxLayer>();
            wallPl.pinToCamera = false;
            wallPl.parallaxFactor = 0.38f;

            Color wallCol = new Color(0.14f, 0.12f, 0.15f, 1f);
            Color baseboardCol = new Color(0.24f, 0.16f, 0.12f, 1f);
            Color frameCol = new Color(0.28f, 0.19f, 0.14f, 1f);

            const float minSpanX = -26f;
            const float maxSpanX = 86f;
            const float spanWidth = maxSpanX - minSpanX;
            const float spanCenterX = (minSpanX + maxSpanX) * 0.5f;

            CreateBackdropSprite(wallLayer, "RoomBaseboard", ProceduralSprites.Square,
                new Vector3(spanCenterX, -5.8f, 0f), new Vector3(spanWidth + 16f, 1.6f, 1f), baseboardCol, -21);

            var winWidths = new[] { 14.5f, 8.5f, 11.5f, 13.0f, 9.5f };
            var winBottoms = new[] { -2.8f, -2.5f, -2.2f, -2.6f, -2.4f };
            var winTops = new[] { 7.8f, 8.4f, 7.2f, 8.0f, 7.6f };
            var beamsList = new List<SpriteRenderer>();
            var curtainsList = new List<Transform>();
            var curtainSprite = Resources.Load<Sprite>("Sprites/WindowCurtain");
            Color curtainCol = new Color(0.65f, 0.68f, 0.72f, 0.45f);

            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var cols = new List<Color32>();
            var wallTris = new List<int>();
            var frameTris = new List<int>();

            const float uvScaleX = 0.045f;
            const float uvScaleY = 0.09f;

            void AddQuad(List<int> tris, Vector2 center, Vector2 size, Color32 color)
            {
                int v0 = verts.Count;
                float hx = size.x * 0.5f;
                float hy = size.y * 0.5f;
                float x0 = center.x - hx;
                float x1 = center.x + hx;
                float y0 = center.y - hy;
                float y1 = center.y + hy;
                verts.Add(new Vector3(x0, y0, 0f));
                verts.Add(new Vector3(x0, y1, 0f));
                verts.Add(new Vector3(x1, y1, 0f));
                verts.Add(new Vector3(x1, y0, 0f));
                uvs.Add(new Vector2(x0 * uvScaleX, y0 * uvScaleY));
                uvs.Add(new Vector2(x0 * uvScaleX, y1 * uvScaleY));
                uvs.Add(new Vector2(x1 * uvScaleX, y1 * uvScaleY));
                uvs.Add(new Vector2(x1 * uvScaleX, y0 * uvScaleY));
                cols.Add(color);
                cols.Add(color);
                cols.Add(color);
                cols.Add(color);
                tris.Add(v0);
                tris.Add(v0 + 1);
                tris.Add(v0 + 2);
                tris.Add(v0);
                tris.Add(v0 + 2);
                tris.Add(v0 + 3);
            }

            Color32 wallTexTint = new Color32(255, 255, 255, 255);
            Color32 frameCol32 = frameCol;

            float cursorX = minSpanX;
            int idx = 0;
            AddQuad(wallTris, new Vector2(cursorX - 6f, 4f), new Vector2(12f, 44f), wallTexTint);

            while (cursorX < maxSpanX)
            {
                int preset = idx % winWidths.Length;
                float winW = winWidths[preset];
                float botY = winBottoms[preset];
                float topY = winTops[preset];
                float winH = topY - botY;
                float winMidY = (botY + topY) * 0.5f;
                float winCenterX = cursorX + winW * 0.5f;

                float topWallH = 26f - topY;
                AddQuad(wallTris, new Vector2(winCenterX, topY + topWallH * 0.5f), new Vector2(winW + 0.1f, topWallH), wallTexTint);

                float botWallH = botY - (-18f);
                AddQuad(wallTris, new Vector2(winCenterX, -18f + botWallH * 0.5f), new Vector2(winW + 0.1f, botWallH), wallTexTint);

                AddQuad(frameTris, new Vector2(winCenterX, topY + 0.15f), new Vector2(winW + 0.5f, 0.34f), frameCol32);
                AddQuad(frameTris, new Vector2(cursorX - 0.14f, winMidY), new Vector2(0.32f, winH + 0.3f), frameCol32);
                AddQuad(frameTris, new Vector2(cursorX + winW + 0.14f, winMidY), new Vector2(0.32f, winH + 0.3f), frameCol32);
                AddQuad(frameTris, new Vector2(winCenterX, botY - 0.18f), new Vector2(winW + 1.1f, 0.42f), frameCol32);

                if (winW > 6.5f)
                {
                    AddQuad(frameTris, new Vector2(winCenterX, winMidY), new Vector2(0.20f, winH), frameCol32);
                }
                if (winH > 5.0f)
                {
                    AddQuad(frameTris, new Vector2(winCenterX, winMidY + 0.2f), new Vector2(winW, 0.20f), frameCol32);
                }

                float cW = Mathf.Min(2.4f, winW * 0.24f);
                float cH = winH + 0.15f;
                curtainsList.Add(CreateWindowCurtain(wallLayer, $"CurtainL_{idx}", cursorX + cW * 0.5f, topY, cW, cH, curtainSprite, curtainCol));
                curtainsList.Add(CreateWindowCurtain(wallLayer, $"CurtainR_{idx}", cursorX + winW - cW * 0.5f, topY, cW, cH, curtainSprite, curtainCol));

                var wideBeam = CreateBackdropSprite(wallLayer, $"RtxRayWide_{idx}", ProceduralSprites.Glow,
                    new Vector3(winCenterX - 0.7f, winMidY - 1.2f, 0f),
                    new Vector3(Mathf.Max(6.5f, winW * 0.75f), 20f, 1f),
                    new Color(1.15f, 0.90f, 0.45f, 0.10f), -12);
                wideBeam.transform.localRotation = Quaternion.Euler(0f, 0f, -26f);
                beamsList.Add(wideBeam.GetComponent<SpriteRenderer>());

                cursorX += winW;
                float pillarW = 2.0f + (idx % 3) * 0.9f;
                AddQuad(wallTris, new Vector2(cursorX + pillarW * 0.5f, 4f), new Vector2(pillarW + 0.1f, 44f), wallTexTint);

                cursorX += pillarW;
                idx++;
            }

            AddQuad(wallTris, new Vector2(cursorX + 6f, 4f), new Vector2(12f, 44f), wallTexTint);

            var wallMesh = new Mesh { name = "RoomWallMesh" };
            wallMesh.SetVertices(verts);
            wallMesh.SetUVs(0, uvs);
            wallMesh.SetColors(cols);
            wallMesh.subMeshCount = 2;
            wallMesh.SetTriangles(wallTris, 0);
            wallMesh.SetTriangles(frameTris, 1);
            wallMesh.RecalculateBounds();

            const string texAssetPath = "Assets/Resources/Sprites/RoomWallTex.png";
            UnityEditor.AssetDatabase.ImportAsset(texAssetPath);
            if (UnityEditor.AssetImporter.GetAtPath(texAssetPath) is UnityEditor.TextureImporter ti)
            {
                ti.textureType = UnityEditor.TextureImporterType.Default;
                ti.filterMode = FilterMode.Point;
                ti.wrapMode = TextureWrapMode.Repeat;
                ti.mipmapEnabled = false;
                ti.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
            var wallTex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(texAssetPath);

            const string matAssetPath = "Assets/Resources/RoomWallMat.mat";
            var wallMat = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(matAssetPath);
            if (wallMat == null)
            {
                wallMat = new Material(Shader.Find("Sprites/Default"));
                UnityEditor.AssetDatabase.CreateAsset(wallMat, matAssetPath);
            }
            wallMat.mainTexture = wallTex;
            UnityEditor.EditorUtility.SetDirty(wallMat);

            const string meshAssetPath = "Assets/Resources/RoomWallMesh.asset";
            if (UnityEditor.AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath) != null)
            {
                UnityEditor.AssetDatabase.DeleteAsset(meshAssetPath);
            }
            UnityEditor.AssetDatabase.CreateAsset(wallMesh, meshAssetPath);
            UnityEditor.AssetDatabase.SaveAssets();

            var wallGo = new GameObject("RoomWall");
            wallGo.transform.SetParent(wallLayer, false);
            wallGo.transform.SetAsFirstSibling();
            var mf = wallGo.AddComponent<MeshFilter>();
            mf.sharedMesh = wallMesh;
            var mr = wallGo.AddComponent<MeshRenderer>();
            mr.sharedMaterials = new[]
            {
                wallMat,
                UnityEditor.AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat")
            };
            mr.sortingOrder = -20;

            ctrl.sunBeams = beamsList.ToArray();
            ctrl.curtains = curtainsList.ToArray();
        }

        private static Transform CreateWindowCurtain(Transform parent, string name, float pivotX, float topY, float width, float height, Sprite curtainSprite, Color mainCol)
        {
            if (curtainSprite != null)
            {
                var go = CreateBackdropSprite(parent, name, curtainSprite,
                    new Vector3(pivotX, topY, 0f), new Vector3(width, height * 0.5f, 1f), mainCol, -18);
                return go.transform;
            }

            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = new Vector3(pivotX, topY, 0f);
            CreateBackdropSprite(pivot, "Fabric", ProceduralSprites.Square,
                new Vector3(0f, -height * 0.5f, 0f), new Vector3(width, height, 1f), mainCol, -18);
            return pivot;
        }

        private static GameObject CreateBackdropSprite(Transform parent, string name, Sprite sprite, Vector3 localPos, Vector3 localScale, Color color, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            return go;
        }
    }
}
