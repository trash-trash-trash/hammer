using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    public Health playerHealth;

    public GameObject gameOverCanvasObj;

    public Quit quit;

    public float fadeTime = 3f;
    public Image blackBackground;

    public PlayerSpawn playerSpawn;

    //TODO: redo
    //tie this to player spawning
    void Awake()
    {
        playerSpawn.AnnouncePlayerSpawned += SetPlayerHealth;
    }

    private void SetPlayerHealth(PlayerBrain playerBrain)
    {
        if (playerHealth == null)
        {
            playerHealth = playerBrain.playerHealth;
            playerHealth.AnnounceIsAlive += OpenGameOverScreen;
        }
    }

    private void OpenGameOverScreen(bool isAlive)
    {
        if (!isAlive)
        {
            gameOverCanvasObj.SetActive(true);
            StartCoroutine(FadeToBlack());
        }
    }

    IEnumerator FadeToBlack()
    {
        float elapsed = 0f;

        Color color = blackBackground.color;
        color.a = 0f;
        blackBackground.color = color;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;

            color.a = Mathf.Lerp(0f, 1f, elapsed / fadeTime);
            blackBackground.color = color;

            yield return null;
        }
    }

    public void QuitGame()
    {
        quit.QuitGame();
    }

    public void Retry()
    {
        playerHealth.Res();
        playerSpawn.Reset();
        gameOverCanvasObj.SetActive(false);
        blackBackground.color = new Color(0f, 0f, 0f, 0f);
        Debug.Log("RESPAWN FROM CHECKPOINT");
    }

    void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.AnnounceIsAlive -= OpenGameOverScreen;
    }
}