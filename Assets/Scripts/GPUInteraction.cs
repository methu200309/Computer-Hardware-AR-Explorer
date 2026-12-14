#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public static class RoundedSpriteGenerator
{
    [MenuItem("Tools/Generate Rounded UI Sprite")]
    public static void Generate()
    {
        int size = 256;
        float radius = 40f;

        Texture2D texture = new Texture2D(
            size, size, TextureFormat.RGBA32, false
        );

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float cx = Mathf.Clamp(x, radius, size - radius);
                float cy = Mathf.Clamp(y, radius, size - radius);

                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    new Vector2(cx, cy)
                );

                float alpha = Mathf.Clamp01(radius - distance + 0.5f);
                texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
        }

        texture.Apply();

        string path = "Assets/UISprites/RoundedCard.png";
        File.WriteAllBytes(path, texture.EncodeToPNG());

        Object.DestroyImmediate(texture);
        AssetDatabase.Refresh();

        TextureImporter importer =
            AssetImporter.GetAtPath(path) as TextureImporter;

        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.spriteBorder = new Vector4(
                radius, radius, radius, radius
            );
            importer.SaveAndReimport();
        }

        Debug.Log("RoundedCard.png generated successfully!");
    }
}
#endif
