using UnityEngine;
using UnityEngine.SceneManagement; // For scene switching

public class GameStart : MonoBehaviour
{
    // Fix unused variable warning by actually using these references
    public GameObject startButton;
    public GameObject quitButton;

    private void Start()
    {
        // Ensure buttons are active
        startButton.SetActive(true);
        quitButton.SetActive(true);
    }

    // Called when Start button is clicked
    public void OnStartButtonClicked()
    {
        // Load the main game scene (replace "GameScene" with your scene name)
        SceneManager.LoadScene("GameScene");
    }

    // Called when Quit button is clicked
    public void OnQuitButtonClicked()
    {
        Debug.Log("Quit Game"); // Optional for testing in editor
        Application.Quit();
    }
}
