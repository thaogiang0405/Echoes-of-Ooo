using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Applies only to the new art pack; existing project art keeps its import settings.
public sealed class Level03AssetImporter : AssetPostprocessor
{
    private const string Root = "Assets/Import/Level03/Art/";
    private static readonly bool AutoOverrideImportSettings = false;

    private static readonly HashSet<string> CenteredMechanisms = new(StringComparer.Ordinal)
    {
        "Saw", "Gear", "Final_Shard", "Restored_Star", "Curse_Orb", "Broken_Chains", "Seal"
    };

    public override uint GetVersion() => 9;

private void OnPreprocessTexture()
{
    if (!AutoOverrideImportSettings) return;
    if (!assetPath.StartsWith(Root, StringComparison.Ordinal)) return;
        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        bool tileSheet = assetPath == Root + "Tiles/Castle_TileSheet_64px.png";
        bool bossSheet = assetPath.StartsWith(Root + "Boss/", StringComparison.Ordinal);
        bool decoration = assetPath.StartsWith(Root + "DecorationObjects/", StringComparison.Ordinal);
        importer.spriteImportMode = (tileSheet || bossSheet) ? SpriteImportMode.Multiple : SpriteImportMode.Single;
        // Level 1 uses 100 PPU for its 768 x 416 scenery sprites.
        importer.spritePixelsPerUnit = assetPath.StartsWith(Root + "Backgrounds/Scene01Size/", StringComparison.Ordinal)
            ? 100f
            : 64f;
        if (bossSheet)
            importer.spritePixelsPerUnit = 72f;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        bool uiOrVfx = assetPath.Contains("/UI/") || assetPath.Contains("/VFX/");
        importer.filterMode = uiOrVfx ? FilterMode.Bilinear : FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.maxTextureSize = tileSheet ? 512 : decoration ? 256 : 4096;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        if (tileSheet)
            settings.spriteGenerateFallbackPhysicsShape = true;
        if (decoration)
            settings.spriteGenerateFallbackPhysicsShape = false;
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        string spriteName = Path.GetFileNameWithoutExtension(assetPath);
        bool centered = uiOrVfx || assetPath.Contains("/Backgrounds/") || assetPath.Contains("/Items/") ||
                        assetPath.Contains("/Tiles/") ||
                        assetPath.Contains("/Mechanisms/Cannon/Projectile_") ||
                        (decoration && spriteName.StartsWith("Wall_", StringComparison.Ordinal)) ||
                        (assetPath.Contains("/Mechanisms/") &&
                         CenteredMechanisms.Contains(spriteName));
        settings.spritePivot = assetPath.Contains("/Boss/") ? new Vector2(.5f, .125f) :
            decoration && spriteName.StartsWith("Hang_", StringComparison.Ordinal) ? new Vector2(.5f, 1f) :
            centered ? new Vector2(.5f, .5f) : new Vector2(.5f, 0f);
        importer.SetTextureSettings(settings);
    }

    [MenuItem("Tools/Level 03/Reimport Art Pack")]
    public static void ReimportPack()
    {
        foreach (string path in Directory.GetFiles(Root, "*.png", SearchOption.AllDirectories))
            AssetDatabase.ImportAsset(path.Replace('\\', '/'), ImportAssetOptions.ForceUpdate);
        Debug.Log("Level 03: art pack imported at 64 PPU and Scene 1 sized backgrounds at 100 PPU.");
    }
}
