using UnityEditor;
using System;

public class tile_map
{
    tile[,] current_map;
    int[,] int_Key = new int[6, 6];

    public tile_map()
    {
        this.current_map = new tile[6, 6];
    }

    public void update_tile(tile new_tile)
    {
        current_map[new_tile.get_x(), new_tile.get_y()] = new_tile;
    }
}