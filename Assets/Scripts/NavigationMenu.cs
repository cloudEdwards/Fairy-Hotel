using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NavigationMenu : MonoBehaviour
{
    public string[] sceneNames; // List of scene names (set in Inspector)
    public GameObject buttonPrefab; // Button prefab
    public Transform buttonContainer; // Parent for buttons

    void Start()
    {
        foreach (string scene in sceneNames)
        {
            // Create a button for each scene
            GameObject button = Instantiate(buttonPrefab, buttonContainer);
            
            // Set button text
            button.GetComponentInChildren<TMP_Text>().text = scene;

            // Add click listener for loading the scene
            button.GetComponent<Button>().onClick.AddListener(() => LoadScene(scene));
        }
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
