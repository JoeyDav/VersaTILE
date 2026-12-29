using System;
using System.Collections.Generic;

/// <summary>
/// Represents one complete snapshot of the physical game board
/// received from Joseph's computer-vision application.
///
/// Each message contains a sequence number and every tile currently
/// detected on the physical board.
/// </summary>
[Serializable]
public class BoardStateMessage
{
    public int messageId;

    // Complete collection of tiles detected in this board state.
    //
    // Each TileMessage contains the tile's ArUco ID,
    // board coordinates, and detected rotation.
    public List<TileMessage> tiles;
}