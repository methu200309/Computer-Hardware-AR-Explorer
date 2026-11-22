
using UnityEngine;

public class LessonAudioController : MonoBehaviour
{
    public void StopAllNarrations()
    {
        LessonNarrationManager[] managers =
            Object.FindObjectsByType<LessonNarrationManager>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (LessonNarrationManager manager in managers)
        {
            AudioSource audio = manager.GetComponent<AudioSource>();

            if (audio != null)
            {
                audio.Stop();
            }
        }
    }
}
