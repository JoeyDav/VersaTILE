
using System.Collections.Generic;
using UnityEngine;

public class StartPuzzle4 : MonoBehaviour
{
    [Header("Puzzle Components")]
    [SerializeField] private TcpJsonReceiver receiver;
    [SerializeField] private PythonRunner pythonRunner;
    [SerializeField] private BoardManager boardManager;

    // Puzzle-specific tile definitions.
    private string[,] puzzleLayout = new string[6, 6]
{
    // Puzzle 4 "Portals" (Bailey). Rows are y (row 0 = top as the camera sees it), columns are x.
    // Laser enters row 0 from the left. Portal IN sits on (3,2) (locked, tile #17),
    // portal OUT on (1,2). PortalIn is a fixed scene object (skipped on the board); PortalOut follows its tile.
    // Solution: \ at (4,0) (1,4) (5,4), / at (4,2); move the (3,4) mirror to (0,5). Goal below (5,5).
    { "Empty", "Empty",  "Empty", "Empty",  "Mirror", "Wall"   },
    { "Wall",  "Wall",   "Wall",  "Wall",   "Empty",  "Wall"   },
    { "Wall",  "PortalOut","Wall", "PortalIn","Mirror", "Wall"   },
    { "Wall",  "Empty",  "Wall",  "Wall",   "Wall",   "Wall"   },
    { "Wall",  "Mirror", "Empty", "Mirror", "Empty",  "Mirror" },
    { "Empty", "Wall",   "Wall",  "Wall",   "Wall",   "Empty"  }
};

    private bool puzzleStarted = false;

    public class TileDefinition
    {
        public string tileType;
        public bool movable;

        public TileDefinition(string tileType, bool movable)
        {
            this.tileType = tileType;
            this.movable = movable;
        }
    }

    private void Awake()
    {
        if (receiver == null)
            receiver = GetComponent<TcpJsonReceiver>();

        if (pythonRunner == null)
            pythonRunner = GetComponent<PythonRunner>();

        if (boardManager == null)
            boardManager = GetComponent<BoardManager>();
    }


    private void Start()
    {
        StartPuzzle();
    }
    public void StartPuzzle()
    {
        if (puzzleStarted)
            return;

        if (receiver == null || pythonRunner == null ||
            boardManager == null)
        {
            Debug.LogError("Puzzle components missing.");
            return;
        }

        boardManager.Receiver = receiver;
        boardManager.SetPuzzleLayout(puzzleLayout);

        receiver.StartListening();
        pythonRunner.StartPython();

        puzzleStarted = true;

        Debug.Log("Puzzle 4 started.");
    }

    public void StopPuzzle()
    {
        if (!puzzleStarted)
            return;

        pythonRunner.StopPython();
        receiver.StopListening();

        puzzleStarted = false;
    }

    private void OnDestroy()
    {
        StopPuzzle();
    }
}
