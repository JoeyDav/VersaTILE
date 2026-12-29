
using UnityEngine;

public class PuzzleSelectionManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [SerializeField] private int totalPuzzles = 3;

    private int selectedPuzzle = -1;

    public void SelectPuzzle(int puzzleNumber)
    {
        if (puzzleNumber < 1 || puzzleNumber > totalPuzzles)
        {
            Debug.LogWarning(
                "Invalid puzzle selected: " + puzzleNumber
            );
            return;
        }

        selectedPuzzle = puzzleNumber;

        Debug.Log(
            "Puzzle " + selectedPuzzle + " selected successfully."
        );

        PreparePuzzle();
    }

    private void PreparePuzzle()
    {
        Debug.Log(
            "Preparing puzzle " + selectedPuzzle +
            " for future scene integration."
        );

        // Sprint 4:
        // Connect selected puzzles to their gameplay scenes.
    }

    public int GetSelectedPuzzle()
    {
        return selectedPuzzle;
    }
}
