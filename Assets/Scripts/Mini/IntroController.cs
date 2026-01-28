using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string gameplayScene = "GameplayScene";

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        LoadGameplay();
    }

    public void SkipIntro()
    {
        LoadGameplay();
    }

    void LoadGameplay()
    {
        SceneManager.LoadScene(gameplayScene);
    }
}
