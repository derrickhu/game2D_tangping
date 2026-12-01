using System.IO;
using UnityEditor;
using UnityEngine;

public class SpriteImportFixer : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (assetPath.StartsWith("Assets/Resources/Sprites/"))
        {
            TextureImporter importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.crunchedCompression = false;

            bool isTile = assetPath.Contains("/tile_") || assetPath.Contains("/decal_");
            float ppu = 256f;
            if (isTile && File.Exists(assetPath))
            {
                byte[] hdr = File.ReadAllBytes(assetPath);
                if (hdr.Length >= 24 && hdr[0] == 0x89 && hdr[1] == 0x50)
                {
                    int w = (hdr[16] << 24) | (hdr[17] << 16) | (hdr[18] << 8) | hdr[19];
                    if (w > 0) ppu = w;
                }
            }
            importer.spritePixelsToUnits = ppu;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
