
using System.Collections.Generic;
using UnityEngine;

public class StartPuzzle2 : MonoBehaviour
{
    [Header("Puzzle Components")]
    [SerializeField] private TcpJsonReceiver receiver;
    [SerializeField] private PythonRunner pythonRunner;
    [SerializeField] private BoardManager boardManager;

    // Puzzle-specific tile definitions.
    private string[,] puzzleLayout = new string[6, 6]
{
    // Puzzle 2 "Snake" (Bailey). Rows are y (row 0 = top as the camera sees it), columns are x.
    // Matches BoardManager reading puzzleLayout[y, x].
    // Laser enters row 0 from the left and must leave the right edge on row 5.
    // Solution: mirrors turned \ (0 deg) at (1,0) (1,1) (3,1) (1,5), turned / (90 deg) at (3,3) (1,3).
    // The mirror that starts on (3,3) is the "wrong way" one: set it down turned \.
    { "Empty", "Empty", "Wall",   "Wall",   "Wall",   "Wall"  },
    { "Wall",  "Empty", "Empty",  "Empty",  "Mirror", "Wall"  },
    { "Wall",  "Wall",  "Wall",   "Empty",  "Mirror", "Wall"  },
    { "Wall",  "Empty", "Empty",  "Mirror", "Wall",   "Wall"  },
    { "Wall",  "Empty", "Wall",   "Wall",   "Wall",   "Wall"  },
    { "Wall",  "Empty", "Mirror", "Mirror", "Mirror", "Empty" }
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

        Debug.Log("Puzzle 2 started.");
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
