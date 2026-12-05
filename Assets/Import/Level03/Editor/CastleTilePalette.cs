using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class CastleTilePalette
{
    private const string Root = "Assets/Import/Level03";
    private const string SpriteSheet = Root + "/Art/Tiles/Castle_TileSheet_64px.png";
    private const string Output = Root + "/TerrainPalette";
    private const string PaletteName = "Guardian Castle Terrain";

    private static readonly Vector3Int[] Neighbors =
    {
        new(0, 1, 0), new(1, 0, 0), new(0, -1, 0), new(-1, 0, 0),
        new(1, 1, 0), new(1, -1, 0), new(-1, -1, 0), new(-1, 1, 0)
    };
    private static readonly int[] CornerSides = { 3, 6, 12, 9 };
    private static readonly Dictionary<int, string> GroundNames = new()
    {
        [0x26] = "Ground_Top_Left", [0x6E] = "Ground_Top", [0x4C] = "Ground_Top_Right",
        [0x37] = "Ground_Side_Left", [0xFF] = "Ground_Fill", [0xCD] = "Ground_Side_Right",
        [0x13] = "Ground_Bottom_Left", [0x9B] = "Ground_Bottom", [0x89] = "Ground_Bottom_Right",
        [0x02] = "Ground_Strip_Left", [0x0A] = "Ground_Strip_Middle",
        [0x08] = "Ground_Strip_Right", [0x00] = "Ground_Single"
    };

    [MenuItem("Tools/Level 03/Create Castle Tile Palette")]
    public static void Create()
    {
        var sprites = new Dictionary<string, Sprite>(StringComparer.Ordinal);
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(SpriteSheet))
            if (asset is Sprite sprite)
                sprites.Add(sprite.name, sprite);

        var groundSprites = new SortedDictionary<int, Sprite>();
        var platformSprites = new SortedDictionary<int, Sprite>();
        for (int mask = 0; mask < 256; mask++)
        {
            if (!IsCanonical(mask))
                continue;
            string tileName = GroundNames.TryGetValue(mask, out string label) ? label : $"Ground_{mask:X2}";
            groundSprites.Add(mask, FindSprite(sprites, tileName));
        }
        platformSprites.Add(0, FindSprite(sprites, "Platform_Solo"));
        platformSprites.Add(2, FindSprite(sprites, "Platform_Left"));
        platformSprites.Add(8, FindSprite(sprites, "Platform_Right"));
        platformSprites.Add(10, FindSprite(sprites, "Platform_Middle"));

        if (!AssetDatabase.IsValidFolder(Output))
            AssetDatabase.CreateFolder(Root, "TerrainPalette");
        var ground = CreateRuleTile("Castle Ground", groundSprites, Tile.ColliderType.Grid, false);
        var platform = CreateRuleTile("Castle One-Way Platform", platformSprites, Tile.ColliderType.Sprite, true);

        string palettePath = $"{Output}/{PaletteName}.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(palettePath) == null)
        {
            GridPaletteUtility.CreateNewPalette(Output, PaletteName, GridLayout.CellLayout.Rectangle,
                GridPalette.CellSizing.Manual, new Vector3(1, 1, 0), GridLayout.CellSwizzle.XYZ);
            var contents = PrefabUtility.LoadPrefabContents(palettePath);
            try
            {
                var tilemap = contents.GetComponentInChildren<Tilemap>();
                tilemap.SetTile(Vector3Int.zero, ground);
                tilemap.SetTile(Vector3Int.right, platform);
                PrefabUtility.SaveAsPrefabAsset(contents, palettePath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
            }
        }

        AssetDatabase.SaveAssets();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(palettePath);
        Debug.Log("Castle terrain palette ready. Paint Ground and One-Way Platform on separate Tilemaps.");
    }

    private static bool IsCanonical(int mask)
    {
        for (int i = 0; i < CornerSides.Length; i++)
            if ((mask & (1 << (i + 4))) != 0 && (mask & CornerSides[i]) != CornerSides[i])
                return false;
        return true;
    }

    private static Sprite FindSprite(Dictionary<string, Sprite> sprites, string name)
    {
        if (sprites.TryGetValue(name, out Sprite sprite))
            return sprite;
        throw new InvalidOperationException($"Could not find sprite {name} in {SpriteSheet}.");
    }

    private static RuleTile CreateRuleTile(string name, SortedDictionary<int, Sprite> sprites,
        Tile.ColliderType collider, bool horizontalOnly)
    {
        string path = $"{Output}/{name}.asset";
        var tile = AssetDatabase.LoadAssetAtPath<RuleTile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<RuleTile>();
            AssetDatabase.CreateAsset(tile, path);
        }
        tile.m_DefaultSprite = sprites[0];
        tile.m_DefaultColliderType = collider;
        tile.m_TilingRules.Clear();
        foreach (var entry in sprites)
        {
            int mask = entry.Key;
            var rule = new RuleTile.TilingRule
            {
                m_Id = mask,
                m_Sprites = new[] { entry.Value },
                m_ColliderType = collider
            };
            rule.m_NeighborPositions.Clear();
            for (int bit = 0; bit < Neighbors.Length; bit++)
            {
                if (horizontalOnly && bit != 1 && bit != 3)
                    continue;
                if (bit >= 4 && (mask & CornerSides[bit - 4]) != CornerSides[bit - 4])
                    continue;
                rule.m_NeighborPositions.Add(Neighbors[bit]);
                rule.m_Neighbors.Add((mask & (1 << bit)) != 0 ?
                    RuleTile.TilingRuleOutput.Neighbor.This : RuleTile.TilingRuleOutput.Neighbor.NotThis);
            }
            tile.m_TilingRules.Add(rule);
        }
        tile.UpdateNeighborPositions();
        EditorUtility.SetDirty(tile);
        return tile;
    }
}
