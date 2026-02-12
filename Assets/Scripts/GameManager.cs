using UnityEngine;
using System.Collections;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    Fellow player;
    Ghost[] ghosts;
    UIManager uiManager;
    int currentLevel = 1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = FindObjectOfType<Fellow>();
        ghosts = FindObjectsOfType<Ghost>();
        uiManager = FindObjectOfType<UIManager>();

        uiManager.UpdateLevel(currentLevel);
    }

    public void ResetGame()
    {
        Debug.Log("Resetting game...");

        currentLevel = 1;

        StartCoroutine(RespawnAfterDelay());

        foreach (Ghost ghost in ghosts)
        {
            ghost.ResetGhost();
        }

        uiManager.UpdateLevel(currentLevel);
        uiManager.UpdateScore(0);     
        uiManager.UpdateLifeCount(3); 
    }


    public void IncreaseLevel()
    {
        currentLevel++;
        uiManager.UpdateLevel(currentLevel);
    }

    IEnumerator RespawnAfterDelay()
{
    yield return new WaitForSeconds(2f); 
    player.ResetPlayerState();
}

}
