using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIController : MonoBehaviour
{
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private TMP_Text validationText;
    [SerializeField] private Button startButton;
    [SerializeField] private Button exitButton;

    private void Awake()
    {
        startButton.onClick.AddListener(StartGame);
        exitButton.onClick.AddListener(ExitGame);
    }

    private void Start()
    {
        validationText.text = string.Empty;
        playerNameInput.text = DataManager.Instance != null ? DataManager.Instance.PlayerName : string.Empty;
        playerNameInput.Select();
    }

    private void OnDestroy()
    {
        startButton.onClick.RemoveListener(StartGame);
        exitButton.onClick.RemoveListener(ExitGame);
    }

    public void StartGame()
    {
        var playerName = playerNameInput.text.Trim();
        if (string.IsNullOrEmpty(playerName))
        {
            validationText.text = "Enter your name to start";
            playerNameInput.Select();
            return;
        }

        DataManager.Instance.PlayerName = playerName;
        SceneManager.LoadScene("main");
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
