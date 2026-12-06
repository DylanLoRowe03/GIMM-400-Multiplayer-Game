
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class OutroManager : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;

    private void Awake()
    {
        Time.timeScale = 1f;

        MultiplayerSession.Clear();
        RoomCheckpoint.Clear();

        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer player)
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}
