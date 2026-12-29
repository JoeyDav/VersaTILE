using UnityEngine;
using UnityEditor.SceneManagement;
using System;

public class LevelManager : MonoBehaviour
{
    public Goal[] goals;
    public Canvas MainMenuCanvas;
    private bool levelComplete = false;


    void Start()
    {
    }
    
    void Update()
    {
        if (levelComplete) return;
        if (goals.Length == 0) return;

        int onCount = 0;
        int goalCount = goals.Length;
        
        foreach (Goal goal in goals)
        {
            if (goal.IsOn) onCount++;
        }

        if (onCount == goalCount)
        {
            CompleteLevel();
        }
    }

    void CompleteLevel()
    {
        levelComplete = true;

        MainMenuCanvas.gameObject.SetActive(true);

        Debug.Log("Level complete!");
    }
}