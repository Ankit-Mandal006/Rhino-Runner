using UnityEngine;
using UnityEditor;

public class StoneUIImporter
{
    [MenuItem("Tools/Rhino Runner/Setup Stone UI Sprites")]
    public static void FixStoneUISprites()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/StoneUI" });
        int changed = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
                changed++;
            }
        }
        Debug.Log($"Fixed {changed} Stone UI textures to be Sprites.");
    }
}
