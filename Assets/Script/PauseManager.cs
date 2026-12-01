using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public PauseAudio pauseAudio;

    void Start() { Time.timeScale = 1f; }

    public void SetPaused(bool paused)
    {
        HitStop.Cancel();   // a hit stop must not unpause the game when it ends
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        if (pauseAudio != null) pauseAudio.SetPaused(paused);
    }

    public void Pause() { SfxHub.Click(); SetPaused(true); }
    public void Resume() { SfxHub.Click(); SetPaused(false); }

    public void Restart()
    {
        SfxHub.Click();
        Time.timeScale = 1f;
        if (pauseAudio != null) pauseAudio.SetPaused(false);   
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToMenu()
    {
        SfxHub.Click();
        Time.timeScale = 1f;
        if (pauseAudio != null) pauseAudio.SetPaused(false);
        SceneManager.LoadScene("MainMenu");
    }
}