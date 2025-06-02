using UnityEngine;
using UnityEngine.SceneManagement; // Required for scene management

public class WinCondition : MonoBehaviour
{
    [SerializeField] private string enemyTag = "Enemy"; // Tag to check
    [SerializeField] private string winSceneName = "WinScene"; // Scene to load when winning

    void Update()
    {
        // Check if there are no enemies left
        if (GameObject.FindGameObjectsWithTag(enemyTag).Length == 0)
        {
            Debug.Log("No Enemies Left!");
            WinGame();
        }
    }

    void WinGame()
    {
        // Load the win scene
        SceneManager.LoadScene(winSceneName);

        // Optional: Disable this script to prevent multiple calls
        enabled = false;
    }
}