using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public GameObject settingsPanel;

    public void PlayGame() { SfxHub.Click(); SceneManager.LoadScene("LevelSelect"); }
    public void LoadMenu() { SfxHub.Click(); SceneManager.LoadScene("MainMenu"); }
    public void QuitGame() { SfxHub.Click(); Application.Quit(); }
    public void OpenSettings() { SfxHub.Click(); settingsPanel.SetActive(true); }
    public void CloseSettings() { SfxHub.Click(); settingsPanel.SetActive(false); }
}