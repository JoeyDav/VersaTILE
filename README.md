To get Instructions on how to set up the project, read START_HERE.txt

The rest of this document will explain what the project is, and what I contributed to it specifically.

This project is a game created in my capstone class during my last semester at Georgia Southern in Fall 2026.
The prompt for this project was "Computer Vision Enhanced Game Board". The game is built primarily in Unity, with some
Python processes for handling the computer vision. The project directory can be downloaded and opened in Unity as is.

First I will layout the game features, and some details on how it works. Then I will explain what I contributed.

The game features a video game component built in Unity that displays the current state of the tile grid.
The board of tiles is made up of a specified number of tiles (each of the puzzles we built were 6x6), and each physical tile
only has an ArUco code on top.
When a puzzle starts, it starts the tile_detection.py process asynchronously to scan the physical board.
The board starts in a way that requires the physical tiles to be manipulated guide the laser to the end goal.
The player that can move the tiles cannot see where the laser is going, or what type of tile they are looking at.
The player that is looking at the screen sees what needs to move, and has to communicate to the other player which tiles to move around
in order to guide the laser to the goal.
There are movable and immovable tiles, which are visually distinct on the physical board so the player moving physical tiles cannot
change the layout of critical puzzle components. The most common immovable tile would be the wall. The movable tiles are most commonly
empty spaces where light passes through or mirrors that reflect light.
Rotating certain tiles, like the mirror, change the way the light behaves. The mirror will reflect the tile a different direction based on
its rotation.
Using these properties, the most fun aspect of the game is trying to complete the puzzle as quick as possible, testing how effectively two people
can communicate.

What I contributed:

Developed the prototype tile detection script using OpenCV in Python. 
The core functionality from my prototype is still being used, but additional functionality was added by another group member.

Implemented Python to Unity data transmission using a TCP socket for local, inter-process communication.

Created class to initiate TCP connection, send data, and close connection for tile_detection.py, and added the methods
to the script.

Fixed TCP receiving logic in Unity to properly parse newline delimited JSON.

Created script to start the tile detection and TCP receiving scripts asynchronously in Unity when the game starts.

Guided the group on how to use Git & GitHub to for version control, and avoiding merge conflicts.
When merge conflicts inevitably arose, I handled them if the group member was not comfortable doing so.

I handled the majority of integration if more than a simple merge was necessary, which was the case early in the project
when we needed to piece together a bunch of proof of concepts.

Overhauled data pipeline to make modular puzzle creation easier and more efficient.

Created classes for mapping incoming tile data to custom tile data structures. On game start, the initial layout of tiles is checked. If the data passes validation checks it
then maps each tile id to a tile type based on its location. The starting layout of tile types is set up in a StartPuzzle__.cs that I designed.

The Start Puzzle script was designed to contain the map key, and it runs each necessary component for each puzzle.

I implemented a board manager class that provides the methods for mapping the tiles.

Added an automatic locking mechanism to the board to reduce unintentional tile updates when tiles are obstructed.

One group member created the main menu, and I integrated it to the project and added functionality to each of the buttons. Which made
use of the orthogonal architecture of starting each puzzle.

I added a level complete menu for navigating to other puzzles once one is completed.

Alongside the development of technical components, I also lead many of the group meetings to ensure we left each meeting with clear goals
and everyone knew what they were supposed to be doing.

Because I was the most familiar with how the project worked (outside of rendering visual components on the screen in Unity), I was often helping other group
members navigate how to implement their work. I also handled most of the hurdles when it came to integrating other components.
