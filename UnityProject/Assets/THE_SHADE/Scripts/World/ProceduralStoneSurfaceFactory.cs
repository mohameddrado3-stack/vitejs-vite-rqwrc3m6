using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheShade.Runtime
{
    public static class ProceduralStoneSurfaceFactory
    {
        private const int TextureSize = 256;
        private static Texture2D albedoTexture;
        private static Texture2D normalTexture;

        public static Material CreateStone(string materialName, Color tint, float tiling, float smoothness = 0.28f)
        {
            EnsureTextures();

            Shader shader = GraphicsSettings.currentRenderPipeline != null
                ? Shader.Find("Universal Render Pipeline/Lit")
                : Shader.Find("Standard");
            if (shader == null)
                shader = Shader.Find("Standard");

            Material material = new Material(shader)
            {
                name = materialName
            };

            if (material.HasProperty("_BaseMap"))
            {
                material.SetTexture("_BaseMap", albedoTexture);
                material.SetTextureScale("_BaseMap", Vector2.one * tiling);
            }
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", tint);

            if (material.HasProperty("_MainTex"))
            {
                material.SetTexture("_MainTex", albedoTexture);
                material.SetTextureScale("_MainTex", Vector2.one * tiling);
            }
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", tint);

            if (material.HasProperty("_BumpMap"))
            {
                material.SetTexture("_BumpMap", normalTexture);
                material.SetTextureScale("_BumpMap", Vector2.one * tiling);
                material.SetFloat("_BumpScale", 0.62f);
                material.EnableKeyword("_NORMALMAP");
            }

            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", 0.03f);
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", smoothness);

            return material;
        }

        private static void EnsureTextures()
        {
            if (albedoTexture != null && normalTexture != null)
                return;

            Color[] albedo = new Color[TextureSize * TextureSize];
            float[] height = new float[TextureSize * TextureSize];
            const int stonesPerAxis = 4;
            const int groutWidth = 3;
            int tileSize = TextureSize / stonesPerAxis;
            System.Random random = new System.Random(41027);
            float[] tileTints = new float[stonesPerAxis * stonesPerAxis];

            for (int i = 0; i < tileTints.Length; i++)
                tileTints[i] = (float)random.NextDouble() * 0.16f - 0.08f;

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    int tileX = x / tileSize;
                    int tileY = y / tileSize;
                    int tileIndex = tileY * stonesPerAxis + tileX;
                    int localX = x % tileSize;
                    int localY = y % tileSize;
                    bool grout = localX < groutWidth || localY < groutWidth;

                    float broadNoise = Mathf.PerlinNoise(x * 0.026f, y * 0.026f);
                    float fineNoise = Mathf.PerlinNoise(x * 0.115f + 13.7f, y * 0.115f + 7.9f);
                    float veinNoise = Mathf.PerlinNoise(x * 0.012f + 37.2f, y * 0.062f + 9.1f);
                    float stoneHeight = 0.44f + broadNoise * 0.23f + fineNoise * 0.08f + veinNoise * 0.08f;
                    if (grout)
                        stoneHeight *= 0.38f;

                    int index = y * TextureSize + x;
                    height[index] = stoneHeight;

                    if (grout)
                    {
                        albedo[index] = new Color(0.105f, 0.105f, 0.098f, 1f);
                    }
                    else
                    {
                        float variation = 0.76f + tileTints[tileIndex] + (broadNoise - 0.5f) * 0.20f + (fineNoise - 0.5f) * 0.08f;
                        float vein = Mathf.SmoothStep(0.78f, 0.94f, veinNoise) * 0.055f;
                        float value = Mathf.Clamp(variation + vein, 0.52f, 1.08f);
                        albedo[index] = new Color(value, value * 0.985f, value * 0.94f, 1f);
                    }
                }
            }

            albedoTexture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, true, false)
            {
                name = "THE_SHADE_Procedural_Stone_Albedo",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 8
            };
            albedoTexture.SetPixels(albedo);
            albedoTexture.Apply(true, true);

            Color[] normals = new Color[TextureSize * TextureSize];
            for (int y = 0; y < TextureSize; y++)
            {
                int up = (y + 1) % TextureSize;
                int down = (y - 1 + TextureSize) % TextureSize;

                for (int x = 0; x < TextureSize; x++)
                {
                    int right = (x + 1) % TextureSize;
                    int left = (x - 1 + TextureSize) % TextureSize;
                    float dx = height[y * TextureSize + right] - height[y * TextureSize + left];
                    float dy = height[up * TextureSize + x] - height[down * TextureSize + x];
                    Vector3 normal = new Vector3(-dx * 3.8f, -dy * 3.8f, 1f).normalized;
                    normals[y * TextureSize + x] = new Color(
                        normal.x * 0.5f + 0.5f,
                        normal.y * 0.5f + 0.5f,
                        normal.z * 0.5f + 0.5f,
                        1f);
                }
            }

            normalTexture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, true, true)
            {
                name = "THE_SHADE_Procedural_Stone_Normal",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 8
            };
            normalTexture.SetPixels(normals);
            normalTexture.Apply(true, true);
        }
    }
}