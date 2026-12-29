
using System.Collections.Generic;
using UnityEngine;

public class StartPuzzle1 : MonoBehaviour
{
    [Header("Puzzle Components")]
    [SerializeField] private TcpJsonReceiver receiver;
    [SerializeField] private PythonRunner pythonRunner;
    [SerializeField] private BoardManager boardManager;

    // Puzzle-specific tile definitions.
    private string[,] puzzleLayout = new string[6, 6]
{
    { "Empty", "Wall", "Wall", "Wall", "Wall", "Wall" },
    { "Empty", "Wall", "Empty", "Empty", "Mirror", "Wall" },
    { "Empty", "Wall",  "Empty", "Wall", "Empty", "Wall" },
    { "Empty", "Wall", "Mirror", "Wall", "Mirror", "Wall" },
    { "Mirror", "Empty", "Mirror", "Wall", "Empty", "Wall" },
    { "Wall", "Wall", "Wall", "Wall",  "Mirror", "Empty" }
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

        Debug.Log("Puzzle 1 started.");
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
