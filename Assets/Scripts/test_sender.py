import time
from tcp_sender import JsonTcpSender

# Create a sender that connects to Unity on this computer
# through TCP port 5005.
sender = JsonTcpSender("127.0.0.1", 5005)

# Start the sender's background connection thread.
sender.start()

# Give the background thread time to connect.
time.sleep(.5)


# Send one complete snapshot of the physical board.
#
# messageId identifies the order in which board states were created.
# It should increase each time a new board state is sent.
#
# tiles contains every tile currently detected on the physical board.
# Each tile includes its ArUco ID, grid coordinates, and rotation.
#
# JsonTcpSender converts this Python dictionary into JSON,
# adds a newline, and places it in the outgoing message queue.

# Stores the current physical board state.
tiles = {}


def place_tile(tile_id, x, y, rotation):
    """Add a tile or update an existing tile."""
    tiles[tile_id] = {
        "id": tile_id,
        "x": x,
        "y": y,
        "rotation": rotation
    }


def board_snapshot():
    """Create a complete snapshot ordered by tile ID."""
    return [
        tiles[tile_id].copy()
        for tile_id in sorted(tiles)
    ]


# ---------------------------------------------------------
# Message 1: Establish the initial board with 10 tiles.
# ---------------------------------------------------------

place_tile(1, 0, 0, 0)
place_tile(2, 1, 0, 90)
place_tile(3, 2, 0, 0)
place_tile(4, 3, 0, 180)
place_tile(5, 4, 0, 90)
place_tile(6, 5, 0, 270)
place_tile(7, 5, 1, 0)
place_tile(8, 4, 1, 180)
place_tile(9, 3, 1, 90)
place_tile(10, 2, 1, 270)

sender.send({
    "messageId": 1,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 2: Tile 1 moves and rotates.

place_tile(1, 0, 2, 90)

sender.send({
    "messageId": 2,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 3: Tile 11 is added.

place_tile(11, 0, 0, 0)

sender.send({
    "messageId": 3,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 4: Tile 2 moves and rotates.

place_tile(2, 1, 2, 180)

sender.send({
    "messageId": 4,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 5: Tile 12 is added.

place_tile(12, 1, 0, 90)

sender.send({
    "messageId": 5,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 6: Tile 3 moves and rotates.

place_tile(3, 2, 2, 90)

sender.send({
    "messageId": 6,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 7: Tile 13 is added.

place_tile(13, 2, 0, 180)

sender.send({
    "messageId": 7,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 8: Tile 4 moves and rotates.

place_tile(4, 3, 2, 270)

sender.send({
    "messageId": 8,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 9: Tile 14 is added.

place_tile(14, 3, 0, 0)

sender.send({
    "messageId": 9,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 10: Tile 5 rotates and tile 15 is added.

place_tile(5, 4, 0, 180)
place_tile(15, 3, 4, 90)

sender.send({
    "messageId": 10,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 11: Tile 6 moves and tile 16 is added.

place_tile(6, 5, 2, 0)
place_tile(16, 5, 0, 270)

sender.send({
    "messageId": 11,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 12: Tile 7 moves and rotates; tile 17 is added.

place_tile(7, 3, 3, 90)
place_tile(17, 5, 5, 180)

sender.send({
    "messageId": 12,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 13: Tile 8 moves and tile 18 is added.

place_tile(8, 2, 5, 270)
place_tile(18, 3, 5, 0)

sender.send({
    "messageId": 13,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 14: Tile 9 moves and rotates.

place_tile(9, 2, 3, 180)

sender.send({
    "messageId": 14,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 15: Tile 19 is added.

place_tile(19, 0, 1, 90)

sender.send({
    "messageId": 15,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 16: Tile 10 moves and tile 20 is added.
# The board now contains 20 tiles.

place_tile(10, 5, 3, 0)
place_tile(20, 1, 5, 90)

sender.send({
    "messageId": 16,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 17: Tile 11 moves and rotates.

place_tile(11, 1, 3, 180)

sender.send({
    "messageId": 17,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 18: Tile 15 is temporarily removed.

del tiles[15]

sender.send({
    "messageId": 18,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 19: Tile 15 is placed back in a new location.

place_tile(15, 4, 3, 270)

sender.send({
    "messageId": 19,
    "tiles": board_snapshot()
})
time.sleep(0.5)


# Message 20: Final game-board update.
# Tile 5 moves and rotates, while tile 20 rotates.

place_tile(5, 3, 4, 0)
place_tile(20, 4, 4, 180)

sender.send({
    "messageId": 20,
    "tiles": board_snapshot()
})
time.sleep(0.5)

time.sleep(1)
sender.stop()