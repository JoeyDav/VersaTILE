using System;
using System.Collections.Generic;
using UnityEngine;

// Connects Joseph's BoardManager to Bailey's BoardState (Sprint 3, issue #30).
//
// Joseph's BoardManager keeps the newest camera snapshot as a 6x6 tile[,] (BoardMap),
// with a tile type for every cell from the puzzle layout. Every Update Interval this
// script reads that map and hands the whole board to BoardState.SubmitAcceptedBoard(),
// which spawns, moves, rotates, and animates the matching game pieces.
//
// - Interval updates with a lock (the team's option #2): the board is only updated
//   while BoardManager.IsBoardValid() is true, so a hand covering a tile freezes the
//   board instead of removing pieces.
// - Walls all share one ArUco ID (25), but BoardState tracks tiles by unique ID.
//   Walls never move, so each wall gets its own ID based on its cell.
// - "Empty" and "Missing" cells are skipped; BoardState already draws empty cells.
// - Rotation arrives in degrees (0/90/180/270) and is sent as quarter turns, so
//   BoardState's Degrees Per Step stays at 90.
// - Lock Type On First Sight: the design doc assigns each tile ID its type when the
//   puzzle starts, then the type follows the tile. With this on, a tile keeps the
//   first type it was seen with, so a moved mirror stays a mirror.
public class BoardMapAdapter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private BoardState boardState;

    [Header("Updates")]
    [Tooltip("Seconds between board updates (option #2: interval updates).")]
    [Min(0.05f)] [SerializeField] private float updateInterval = 0.5f;
    [Tooltip("Only update while every tile is visible (BoardManager.IsBoardValid). " +
             "Turn off to test with a partly filled board.")]
    [SerializeField] private bool requireValidBoard = true;

    [Header("Tile types")]
    [Tooltip("Tile types that are not placed as pieces.")]
    [SerializeField] private string[] skippedTypes = { "Empty", "Missing" };
    [Tooltip("ArUco ID shared by every wall tile.")]
    [SerializeField] private int sharedWallId = 25;
    [Tooltip("Keep the type a tile ID was first seen with, so moved pieces keep their type.")]
    [SerializeField] private bool lockTypeOnFirstSight = true;

    [Header("Coordinates")]
    [Tooltip("Flip rows if the digital board shows upside down compared to the physical board.")]
    [SerializeField] private bool flipY = false;

    // Wall IDs are rebuilt from their cell: WallIdBase + x * 100 + y. ArUco IDs are 0-49.
    private const int WallIdBase = 10000;

    private readonly Dictionary<int, string> lockedTypes = new Dictionary<int, string>();
    private HashSet<string> skipped;
    private float timer;
    private bool warnedLocked;

    private void Awake()
    {
        skipped = new HashSet<string>(skippedTypes ?? Array.Empty<string>(),
                                      StringComparer.OrdinalIgnoreCase);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < updateInterval) return;
        timer = 0f;

        if (boardManager == null || boardState == null)
        {
            Debug.LogError("BoardMapAdapter needs Board Manager and Board State references.");
            enabled = false;
            return;
        }

        tile[,] map = boardManager.BoardMap;
        if (map == null) return;

        // Lock: hold the current board while any tile is covered or unreadable.
        if (requireValidBoard && !boardManager.IsBoardValid())
        {
            if (!warnedLocked)
            {
                Debug.Log("Board locked: not every tile is visible. Holding the current board.");
                warnedLocked = true;
            }
            return;
        }
        warnedLocked = false;

        int height = map.GetLength(1);
        var tiles = new List<BoardState.TileData>();

        foreach (tile t in map)
        {
            if (t == null || t.get_id() < 0) continue;

            int id = t.get_id();
            int x = t.get_x();
            int y = flipY ? height - 1 - t.get_y() : t.get_y();
            string type = t.get_tile_type();

            bool isWall = id == sharedWallId ||
                          string.Equals(type, "Wall", StringComparison.OrdinalIgnoreCase);
            if (isWall)
            {
                type = "Wall";
                id = WallIdBase + x * 100 + y;   // one unique ID per wall cell
            }
            else if (lockTypeOnFirstSight)
            {
                if (lockedTypes.TryGetValue(id, out string firstType))
                    type = firstType;
                else if (!string.IsNullOrEmpty(type) && !string.Equals(type, "Missing", StringComparison.OrdinalIgnoreCase))
                    lockedTypes[id] = type;
            }

            if (string.IsNullOrEmpty(type) || skipped.Contains(type)) continue;

            int quarterTurns = Mathf.RoundToInt(t.get_rotation() / 90f);
            tiles.Add(new BoardState.TileData(id, x, y, ((quarterTurns % 4) + 4) % 4, type));
        }

        boardState.SubmitAcceptedBoard(tiles.ToArray());
    }

    // Call when a new puzzle starts so tile types are assigned again.
    public void ResetTypes()
    {
        lockedTypes.Clear();
    }
}
