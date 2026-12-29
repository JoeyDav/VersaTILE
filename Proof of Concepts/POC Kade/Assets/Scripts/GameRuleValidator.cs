using UnityEngine;

public class GameRuleValidator : MonoBehaviour
{
    private const int BoardSize = 3;

    private string currentPlayer = "Red";

    private string[,] board =
    {
        { "Red", "Blue", "" },
        { "", "", "" },
        { "", "", "Blue" }
    };

    void Start()
    {
        Debug.Log("Starting Game Rule Validation POC");
        Debug.Log("Current player: " + currentPlayer);

        // Valid test: Red moves one space right.
        TestMove("Red", 0, 0, 0, 1);

        // Invalid test: Blue tries to move during Red's turn.
        TestMove("Blue", 2, 2, 2, 1);

        // Invalid test: Red tries to move too far.
        TestMove("Red", 0, 0, 2, 0);

        // No piece at starting location
        TestMove("Red", 1, 1, 1, 2);

        // Destination outside the board
        TestMove("Red", 0, 0, -1, 0);

        // Destination occupied
        TestMove("Red", 0, 0, 0, 1);
    }

    void TestMove(
        string player,
        int startRow,
        int startColumn,
        int endRow,
        int endColumn)
    {
        string result = ValidateMove(
            player,
            startRow,
            startColumn,
            endRow,
            endColumn
        );

        Debug.Log(result);
    }

    string ValidateMove(
        string player,
        int startRow,
        int startColumn,
        int endRow,
        int endColumn)
    {
        if (player != currentPlayer)
        {
            return "INVALID: It is " + currentPlayer + "'s turn.";
        }

        if (!InsideBoard(startRow, startColumn) ||
            !InsideBoard(endRow, endColumn))
        {
            return "INVALID: Position is outside the board.";
        }

        if (board[startRow, startColumn] == "")
        {
            return "INVALID: No piece exists at the starting position.";
        }

        if (board[startRow, startColumn] != player)
        {
            return "INVALID: The player does not own this piece.";
        }

        int rowDistance = Mathf.Abs(endRow - startRow);
        int columnDistance = Mathf.Abs(endColumn - startColumn);

        if (rowDistance + columnDistance != 1)
        {
            return "INVALID: A piece may only move one space.";
        }

        if (board[endRow, endColumn] != "")
        {
            return "INVALID: The destination is occupied.";
        }

        return "VALID: " + player + " may move from (" +
               startRow + ", " + startColumn + ") to (" +
               endRow + ", " + endColumn + ").";
    }

    bool InsideBoard(int row, int column)
    {
        return row >= 0 &&
               row < BoardSize &&
               column >= 0 &&
               column < BoardSize;
    }
}