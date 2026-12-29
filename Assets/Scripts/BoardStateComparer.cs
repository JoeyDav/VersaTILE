using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Compares the previously accepted board state with a newly
/// accepted board state and identifies tile changes.
/// </summary>
public static class BoardStateComparer
{
    /// <summary>
    /// Reports tiles that were added, removed, moved, rotated,
    /// or left unchanged.
    /// </summary>
    public static void Compare(
        BoardStateMessage previousState,
        BoardStateMessage currentState)
    {
        // Organize each state by tile ID so tiles can be
        // found without depending on their list positions.
        Dictionary<int, TileMessage> previousTiles =
            CreateTileDictionary(previousState);

        Dictionary<int, TileMessage> currentTiles =
            CreateTileDictionary(currentState);

        // Check every tile in the new board state.
        foreach (TileMessage currentTile in currentState.tiles)
        {
            // The tile did not exist in the previous board.
            if (!previousTiles.TryGetValue(
                currentTile.id,
                out TileMessage previousTile))
            {
                Debug.Log(
                    $"Tile {currentTile.id} was added at " +
                    $"({currentTile.x}, {currentTile.y})."
                );

                continue;
            }

            bool moved =
                !Mathf.Approximately(
                    previousTile.x,
                    currentTile.x) ||
                !Mathf.Approximately(
                    previousTile.y,
                    currentTile.y);

            bool rotated =
                !Mathf.Approximately(
                    previousTile.rotation,
                    currentTile.rotation);

            if (moved)
            {
                Debug.Log(
                    $"Tile {currentTile.id} moved from " +
                    $"({previousTile.x}, {previousTile.y}) to " +
                    $"({currentTile.x}, {currentTile.y})."
                );
            }

            if (rotated)
            {
                Debug.Log(
                    $"Tile {currentTile.id} rotated from " +
                    $"{previousTile.rotation}° to " +
                    $"{currentTile.rotation}°."
                );
            }

            if (!moved && !rotated)
            {
                Debug.Log(
                    $"Tile {currentTile.id} was unchanged."
                );
            }
        }

        // Check whether a previously detected tile is missing
        // from the new board state.
        foreach (TileMessage previousTile in previousState.tiles)
        {
            if (!currentTiles.ContainsKey(previousTile.id))
            {
                Debug.Log(
                    $"Tile {previousTile.id} was removed from " +
                    $"({previousTile.x}, {previousTile.y})."
                );
            }
        }
    }

    /// <summary>
    /// Creates a dictionary that maps each tile ID to its tile data.
    /// </summary>
    private static Dictionary<int, TileMessage> CreateTileDictionary(
        BoardStateMessage boardState)
    {
        Dictionary<int, TileMessage> tilesById =
            new Dictionary<int, TileMessage>();

        foreach (TileMessage tile in boardState.tiles)
        {
            tilesById[tile.id] = tile;
        }

        return tilesById;
    }
}