using System;
using UnityEngine;

public class tile
{
    private int id;
    private int x;
    private int y;
    private int rotation;
    private string tile_type;
    private bool movable;

    public tile(int id, int x, int y, int rotation, string tile_type, Boolean movable)
    {
        this.id = id;
        this.x = x;
        this.y = y;
        this.rotation = rotation;
        this.tile_type = tile_type;
        this.movable = movable;
    }

    public void set_id(int id)
    {
        this.id = id;
    }

    public void set_x(int x)
    {
        this.x = x;
    }

    public void set_y(int y)
    {
        this.y = y;
    }

    public void set_rotation(int rotation)
    {
        this.rotation = rotation;
    }

    public void set_tile_type(string tile_type)
    {
        this.tile_type = tile_type;
    }

    public void set_movable(bool movable)
    {
        this.movable = movable;
    }

    public int get_id()
    {
        return id;
    }

    public int get_x()
    {
        return x;
    }

    public int get_y()
    {
        return y;
    }

    public int get_rotation()
    {
        return rotation;
    }

    public string get_tile_type()
    {
        return tile_type;
    }

    public bool get_movable()
    {
        return movable;
    }
}
