using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class Level1TilemapGenerator : EditorWindow
{
    private int mapWidth = 50;
    private int mapHeight = 30;
    private TileBase grassTile;
    private TileBase dirtTile;
    private TileBase wallTile;
    private TileBase pathTile;
    private TileBase waterTile;
    private GameObject treePrefab;
    private GameObject grassPrefab;

    [MenuItem("Tools/Generate Level1 Tilemap")]
    public static void ShowWindow()
    {
        GetWindow<Level1TilemapGenerator>("Level1 Tilemap Generator");
    }

    private void OnGUI()
    {
        GUILayout.Label("Level 1 Map Settings", EditorStyles.boldLabel);
        
        mapWidth = EditorGUILayout.IntField("Map Width", mapWidth);
        mapHeight = EditorGUILayout.IntField("Map Height", mapHeight);
        
        GUILayout.Space(10);
        GUILayout.Label("Tile References (drag from Project window):", EditorStyles.boldLabel);
        
        grassTile = (TileBase)EditorGUILayout.ObjectField("Grass Tile", grassTile, typeof(TileBase), false);
        dirtTile = (TileBase)EditorGUILayout.ObjectField("Dirt/Path Tile", dirtTile, typeof(TileBase), false);
        wallTile = (TileBase)EditorGUILayout.ObjectField("Wall/Boundary Tile", wallTile, typeof(TileBase), false);
        pathTile = (TileBase)EditorGUILayout.ObjectField("Path Tile", pathTile, typeof(TileBase), false);
        waterTile = (TileBase)EditorGUILayout.ObjectField("Water Tile", waterTile, typeof(TileBase), false);
        
        GUILayout.Space(5);
        treePrefab = (GameObject)EditorGUILayout.ObjectField("Tree Prefab", treePrefab, typeof(GameObject), false);
        grassPrefab = (GameObject)EditorGUILayout.ObjectField("Grass Decor Prefab", grassPrefab, typeof(GameObject), false);
        
        GUILayout.Space(10);
        
        if (GUILayout.Button("Generate Level 1 Map", GUILayout.Height(40)))
        {
            GenerateMap();
        }
        
        GUILayout.Space(5);
        
        if (GUILayout.Button("Generate with Auto-Tiles (use Tilemap_Flat_*)", GUILayout.Height(30)))
        {
            GenerateWithAutoTiles();
        }
    }

    private void GenerateMap()
    {
        // Cek apakah sudah ada Grid, jika belum buat baru
        Grid grid = FindObjectOfType<Grid>();
        if (grid == null)
        {
            GameObject gridGO = new GameObject("Grid");
            grid = gridGO.AddComponent<Grid>();
            grid.cellSize = new Vector3(1, 1, 0);
        }

        // Buat atau dapatkan Tilemap untuk ground
        GameObject groundGO = GameObject.Find("GroundTilemap");
        Tilemap groundTilemap;
        TilemapRenderer groundRenderer;
        
        if (groundGO == null)
        {
            groundGO = new GameObject("GroundTilemap");
            groundGO.transform.SetParent(grid.transform);
            groundTilemap = groundGO.AddComponent<Tilemap>();
            groundRenderer = groundGO.AddComponent<TilemapRenderer>();
            groundRenderer.sortingOrder = 0;
        }
        else
        {
            groundTilemap = groundGO.GetComponent<Tilemap>();
            groundTilemap.ClearAllTiles();
        }

        // Buat atau dapatkan Tilemap untuk path/detail
        GameObject pathGO = GameObject.Find("PathTilemap");
        Tilemap pathTilemap;
        
        if (pathGO == null)
        {
            pathGO = new GameObject("PathTilemap");
            pathGO.transform.SetParent(grid.transform);
            pathTilemap = pathGO.AddComponent<Tilemap>();
            TilemapRenderer pathRenderer = pathGO.AddComponent<TilemapRenderer>();
            pathRenderer.sortingOrder = 1;
        }
        else
        {
            pathTilemap = pathGO.GetComponent<Tilemap>();
            pathTilemap.ClearAllTiles();
        }

        // Buat atau dapatkan Tilemap untuk collider/wall
        GameObject wallGO = GameObject.Find("WallTilemap");
        Tilemap wallTilemap;
        
        if (wallGO == null)
        {
            wallGO = new GameObject("WallTilemap");
            wallGO.transform.SetParent(grid.transform);
            wallTilemap = wallGO.AddComponent<Tilemap>();
            TilemapRenderer wallRenderer = wallGO.AddComponent<TilemapRenderer>();
            wallRenderer.sortingOrder = 2;
            TilemapCollider2D wallCollider = wallGO.AddComponent<TilemapCollider2D>();
            wallGO.AddComponent<CompositeCollider2D>();
            wallCollider.usedByComposite = true;
            wallGO.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        }
        else
        {
            wallTilemap = wallGO.GetComponent<Tilemap>();
            wallTilemap.ClearAllTiles();
        }

        // Hapus dekorasi lama (tree, grass)
        GameObject decorParent = GameObject.Find("Decorations");
        if (decorParent != null)
        {
            DestroyImmediate(decorParent);
        }
        decorParent = new GameObject("Decorations");
        decorParent.transform.SetParent(grid.transform);

        // Generate map layout
        GenerateMapLayout(groundTilemap, pathTilemap, wallTilemap, decorParent);

        Debug.Log("Level 1 map generated successfully!");
        EditorUtility.DisplayDialog("Success", "Level 1 map has been generated!\nCheck the Hierarchy for Grid -> GroundTilemap, PathTilemap, WallTilemap, Decorations", "OK");
    }

    private void GenerateMapLayout(Tilemap ground, Tilemap path, Tilemap wall, GameObject decorParent)
    {
        // --- POLA MAP LEVEL 1 ---
        // Map akan memiliki:
        // - Boundary walls (tepi map)
        // - Area rumput luas di tengah
        // - Jalan setapak dari kiri ke kanan
        // - Area air/kubangan
        // - Area khusus untuk musuh
        // - Pohon dan dekorasi

        int w = mapWidth;
        int h = mapHeight;

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                // 1. BOUNDARY WALLS (tepi map)
                if (x == 0 || x == w - 1 || y == 0 || y == h - 1)
                {
                    if (wallTile != null)
                        wall.SetTile(pos, wallTile);
                    continue;
                }

                // 2. GRASS (default ground)
                if (grassTile != null)
                    ground.SetTile(pos, grassTile);

                // 3. PATH (jalan setapak horizontal di tengah)
                int midY = h / 2;
                if (y >= midY - 1 && y <= midY + 1 && x > 5 && x < w - 5)
                {
                    if (pathTile != null)
                        path.SetTile(pos, pathTile);
                    else if (dirtTile != null)
                        path.SetTile(pos, dirtTile);
                }

                // 4. VERTICAL PATH (jalan vertikal)
                int midX = w / 2;
                if (x >= midX - 1 && x <= midX + 1 && y > 5 && y < h - 5)
                {
                    if (pathTile != null)
                        path.SetTile(pos, pathTile);
                    else if (dirtTile != null)
                        path.SetTile(pos, dirtTile);
                }

                // 5. WATER POND (kubangan air di pojok kiri bawah)
                if (x >= 3 && x <= 7 && y >= 3 && y <= 6)
                {
                    if (waterTile != null)
                        ground.SetTile(pos, waterTile);
                }

                // 6. SMALL POND (kubangan kecil di kanan atas)
                if (x >= w - 8 && x <= w - 5 && y >= h - 7 && y <= h - 4)
                {
                    if (waterTile != null)
                        ground.SetTile(pos, waterTile);
                }

                // 7. ARENA AREA (area tengah yang lebih luas, tanpa path)
                if (x >= 15 && x <= 35 && y >= 8 && y <= 22)
                {
                    // Ini area tengah - biarkan grass, hapus path
                    if (x >= 18 && x <= 32 && y >= 11 && y <= 19)
                    {
                        // Area tengah paling dalam - clear path tiles
                        if (pathTile != null)
                            path.SetTile(pos, null);
                    }
                }
            }
        }

        // --- PLACE DECORATIONS (Pohon, semak, dll) ---
        if (treePrefab != null)
        {
            // Pohon di pinggir map
            PlaceDecorations(treePrefab, decorParent.transform, new Vector2Int[]
            {
                new Vector2Int(2, 2),
                new Vector2Int(2, h - 3),
                new Vector2Int(w - 3, 2),
                new Vector2Int(w - 3, h - 3),
                new Vector2Int(10, 4),
                new Vector2Int(4, 10),
                new Vector2Int(w - 5, 10),
                new Vector2Int(10, h - 5),
                new Vector2Int(w - 10, 4),
                new Vector2Int(w - 10, h - 5),
                new Vector2Int(20, 3),
                new Vector2Int(30, 3),
                new Vector2Int(20, h - 4),
                new Vector2Int(30, h - 4),
            });
        }

        if (grassPrefab != null)
        {
            // Rumput-rumput kecil tersebar
            PlaceDecorations(grassPrefab, decorParent.transform, new Vector2Int[]
            {
                new Vector2Int(5, 8),
                new Vector2Int(8, 5),
                new Vector2Int(12, 12),
                new Vector2Int(15, 6),
                new Vector2Int(18, 8),
                new Vector2Int(22, 5),
                new Vector2Int(25, 10),
                new Vector2Int(28, 6),
                new Vector2Int(32, 8),
                new Vector2Int(35, 5),
                new Vector2Int(38, 10),
                new Vector2Int(40, 6),
                new Vector2Int(42, 8),
                new Vector2Int(8, 15),
                new Vector2Int(12, 18),
                new Vector2Int(15, 20),
                new Vector2Int(18, 22),
                new Vector2Int(22, 18),
                new Vector2Int(25, 20),
                new Vector2Int(28, 22),
                new Vector2Int(32, 18),
                new Vector2Int(35, 20),
                new Vector2Int(38, 22),
                new Vector2Int(40, 18),
                new Vector2Int(42, 20),
                new Vector2Int(5, 25),
                new Vector2Int(10, 25),
                new Vector2Int(15, 25),
                new Vector2Int(20, 25),
                new Vector2Int(25, 25),
                new Vector2Int(30, 25),
                new Vector2Int(35, 25),
                new Vector2Int(40, 25),
                new Vector2Int(45, 25),
            });
        }
    }

    private void PlaceDecorations(GameObject prefab, Transform parent, Vector2Int[] positions)
    {
        foreach (Vector2Int pos in positions)
        {
            Vector3 worldPos = new Vector3(pos.x + 0.5f, pos.y + 0.5f, 0);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            if (instance != null)
            {
                instance.transform.position = worldPos;
            }
            else
            {
                // Fallback: instantiate biasa
                instance = Instantiate(prefab, worldPos, Quaternion.identity, parent);
            }
        }
    }

    private void GenerateWithAutoTiles()
    {
        // Cari semua Tilemap_Flat_* assets
        string[] guids = AssetDatabase.FindAssets("t:TileBase Tilemap_Flat_");
        List<TileBase> flatTiles = new List<TileBase>();
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TileBase tile = AssetDatabase.LoadAssetAtPath<TileBase>(path);
            if (tile != null)
            {
                flatTiles.Add(tile);
            }
        }

        if (flatTiles.Count == 0)
        {
            EditorUtility.DisplayDialog("Error", "Tidak menemukan Tilemap_Flat_* assets!\nPastikan tile assets sudah diimport dengan benar.", "OK");
            return;
        }

        // Assign tiles yang ditemukan
        if (grassTile == null && flatTiles.Count > 0)
            grassTile = flatTiles[0]; // Tile pertama sebagai grass default
        
        if (dirtTile == null && flatTiles.Count > 1)
            dirtTile = flatTiles[1];
        
        if (pathTile == null && flatTiles.Count > 2)
            pathTile = flatTiles[2];
        
        if (wallTile == null && flatTiles.Count > 3)
            wallTile = flatTiles[3];
        
        if (waterTile == null && flatTiles.Count > 4)
            waterTile = flatTiles[4];

        GenerateMap();
    }
}