using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public bool paused = false;

    public GameObject pauseMenuObj;

    public void StopTime()
    {
        paused = true;
        Time.timeScale = 0f;
        pauseMenuObj.SetActive(true);
    }

    public void StartTime()
    {
        paused = false;
        Time.timeScale = 1f;
        pauseMenuObj.SetActive(false);
    }
}