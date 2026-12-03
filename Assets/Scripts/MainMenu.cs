using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public static int SelectedPlayers = 2;
    [SerializeField] private Button twoPlayerButton;
    [SerializeField] private Button threePlayerButton;
    [SerializeField] private Button fourPlayerButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Text playerCountText;

    private void Start()
    {
        twoPlayerButton.onClick.AddListener(() => SelectPlayers(2));
        threePlayerButton.onClick.AddListener(() => SelectPlayers(3));
        fourPlayerButton.onClick.AddListener(() => SelectPlayers(4));
        playButton.onClick.AddListener(PlayGame);
        exitButton.onClick.AddListener(ExitGame);
        SelectPlayers(SelectedPlayers);
        AudioManager.PlayMusic("menu");
    }

    private void SelectPlayers(int count)
    {
        SelectedPlayers = count;
        playerCountText.text = $"{count} PLAYERS";
        twoPlayerButton.image.color = count == 2 ? new Color(0.75f, 0.22f, 0.08f) : new Color(0.16f, 0.10f, 0.12f);
        threePlayerButton.image.color = count == 3 ? new Color(0.75f, 0.22f, 0.08f) : new Color(0.16f, 0.10f, 0.12f);
        fourPlayerButton.image.color = count == 4 ? new Color(0.75f, 0.22f, 0.08f) : new Color(0.16f, 0.10f, 0.12f);
        AudioManager.PlaySfx("click");
    }

    private void PlayGame()
    {
        AudioManager.PlaySfx("click");
        SceneManager.LoadScene("TheHell");
    }

    private void ExitGame()
    {
        AudioManager.PlaySfx("click");
        Application.Quit();
    }
}
