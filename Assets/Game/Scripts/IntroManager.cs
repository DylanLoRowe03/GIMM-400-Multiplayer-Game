using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class IntroManager : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;

    private bool videoFinished;
    private bool sceneLoading;

    private void OnEnable()
    {
        Time.timeScale = 1f;

        videoFinished = false;
        sceneLoading = false;

        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer player)
    {
        videoFinished = true;

        Debug.Log("Intro finished. Waiting for input.");
    }

    private void Update()
    {
        if (!videoFinished || sceneLoading)
            return;

        // Keyboard
        if (Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame)
        {
            LoadGame();
            return;
        }

        // Mouse
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame ||
                Mouse.current.rightButton.wasPressedThisFrame ||
                Mouse.current.middleButton.wasPressedThisFrame)
            {
                LoadGame();
                return;
            }
        }

        // Controllers
        foreach (Gamepad gamepad in Gamepad.all)
        {
            foreach (InputControl control in gamepad.allControls)
            {
                if (control is ButtonControl button &&
                    button.wasPressedThisFrame)
                {
                    LoadGame();
                    return;
                }
            }
        }
    }

    private void LoadGame()
    {
        Debug.Log("Input detected. Loading MainGame.");

        sceneLoading = true;
        SceneManager.LoadScene("Game");
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}