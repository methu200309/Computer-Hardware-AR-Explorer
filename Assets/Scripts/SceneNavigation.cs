
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    // Open Home Scene
    public void OpenHomeScene()
    {
        SceneManager.LoadScene("HomeScene");
    }

    // Open Learning Scene
    public void OpenLearningScene()
    {
        SceneManager.LoadScene("LearningScene");
    }

    // Open Pre-Quiz Scene
    public void OpenPreQuizScene()
    {
        SceneManager.LoadScene("PreQuizScene");
    }
}
