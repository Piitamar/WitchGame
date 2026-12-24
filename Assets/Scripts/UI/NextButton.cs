using UnityEngine;

public class NextButton : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private GameObject nextButton;

    public void LoadNextScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
