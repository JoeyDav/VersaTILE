
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private int boardWidth = 6;
    [SerializeField] private int boardHeight = 6;

    public tile[,] BoardMap { get; private set; }
    public string[,] TileTypeMap { get; private set; }
    private string[,] puzzleLayout;

    public TcpJsonReceiver Receiver { get; set; }

    private void Awake()
    {
        BoardMap = new tile[boardWidth, boardHeight];
        TileTypeMap = new string[boardWidth, boardHeight];
    }

    private void Update()
    {
        if (Receiver == null)
            return;

        tile[] latestSnapshot = null;

        // Only process the newest complete board snapshot.
        while (Receiver.snapshotQueue.TryDequeue(
            out tile[] snapshot))
        {
            latestSnapshot = snapshot;
        }

        if (latestSnapshot != null)
        {
            UpdateBoard(latestSnapshot);
        }
    }

    private void UpdateBoard(tile[] snapshot)
    {
        tile[,] newBoard = new tile[boardWidth, boardHeight];
        string[,] newTypeMap = new string[boardWidth, boardHeight];

        for (int x = 0; x < boardWidth; x++)
        {
            for (int y = 0; y < boardHeight; y++)
            {
                newBoard[x, y] = new tile(
                    -1, x, y, 0, "Missing", false
                );

                newTypeMap[x, y] = "Missing";
            }
        }

        foreach (tile newTile in snapshot)
        {
            if (newTile == null)
                continue;

            int x = newTile.get_x();
            int y = newTile.get_y();
            int id = newTile.get_id();

            if (x < 0 || x >= boardWidth ||
                y < 0 || y >= boardHeight)
                continue;

            // Determine tile type from its board position.
            if (puzzleLayout != null)
            {
                string tileType = puzzleLayout[y, x];

                newTile.set_tile_type(tileType);
                newTile.set_movable(tileType != "Wall");
            }
            else
            {
                Debug.LogError("Puzzle layout has not been initialized.");
                continue;
            }

            newBoard[x, y] = newTile;
            newTypeMap[x, y] = newTile.get_tile_type();
        }

        // Lock: only accept a frame where every cell has a detected tile.
        int missing = 0;
        for (int cx = 0; cx < boardWidth; cx++)
        {
            for (int cy = 0; cy < boardHeight; cy++)
            {
                if (newBoard[cx, cy].get_id() == -1)
                    missing++;
            }
        }

        if (missing > 0)
        {
            Debug.Log($"Locked, missing {missing} tile(s).");
            return;   // keep the last complete board state
        }

        BoardMap = newBoard;
        TileTypeMap = newTypeMap;
        //DumpBoard(snapshot.Length);
    }

    public tile GetTile(int x, int y)
    {
        if (x < 0 || x >= boardWidth ||
            y < 0 || y >= boardHeight)
            return null;

        return BoardMap[x, y];
    }

    public string GetTileType(int x, int y)
    {
        if (x < 0 || x >= boardWidth ||
            y < 0 || y >= boardHeight)
            return null;

        return TileTypeMap[x, y];
    }

    public void SetPuzzleLayout(string[,] layout)
    {
        puzzleLayout = layout;
    }

    public bool IsBoardValid()
    {
        if (BoardMap == null)
            return false;

        HashSet<int> detectedIDs = new HashSet<int>();

        for (int x = 0; x < boardWidth; x++)
        {
            for (int y = 0; y < boardHeight; y++)
            {
                tile currentTile = BoardMap[x, y];

                // Check for missing tiles.
                if (currentTile == null || currentTile.get_id() == -1)
                    return false;

                // Check for duplicate physical tile IDs.
                // ID 25 is allowed to repeat because walls share an ID.
                if (currentTile.get_id() != 25)
                {
                    if (!detectedIDs.Add(currentTile.get_id()))
                        return false;
                }

                // Check for unknown tile IDs.
                if (currentTile.get_id() < 0)
                    return false;
            }
        }

        // Make sure all wall positions contain ID 25.
        if (!CheckWalls())
            return false;

        return true;
    }

    public bool CheckWalls()
    {
        if (BoardMap == null || puzzleLayout == null)
            return false;

        for (int x = 0; x < boardWidth; x++)
        {
            for (int y = 0; y < boardHeight; y++)
            {
                if (puzzleLayout[y, x] == "Wall")
                {
                    tile currentTile = BoardMap[x, y];

                    if (currentTile == null || currentTile.get_id() != 25)
                        return false;
                }
            }
        }

        return true;
    }

    private void DumpBoard(int received)
    {
        var sb = new System.Text.StringBuilder($"\nReceived {received} tiles\n");
        for (int y = 0; y < boardHeight; y++)
        {
            for (int x = 0; x < boardWidth; x++)
            {
                tile t = BoardMap[x, y];
                string type = t.get_tile_type() ?? "?";
                sb.Append($"{t.get_id(),3}:{type.Substring(0, 1)} ");
            }
            sb.AppendLine();
        }
        Debug.Log(sb.ToString());
    }
}
