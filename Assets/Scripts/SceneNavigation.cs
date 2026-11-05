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

    // Open Post-Quiz Scene
    public void OpenPostQuizScene()
    {
        SceneManager.LoadScene("PostQuizScene");
    }

    // Open GPU Lesson Scene
    public void OpenGPULessonScene()
    {
        SceneManager.LoadScene("GPULessonScene 1");
    }

    // Open Settings Scene
    public void OpenSettingsScene()
    {
        SceneManager.LoadScene("SettingsScene");
    }
}