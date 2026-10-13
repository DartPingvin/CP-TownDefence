using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DefeatCode : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private Button restart;

    private void Awake()
    {
        restart.onClick.AddListener(Restart);
    }
    public void ToDefeat()
    {
        mainPanel.SetActive(false);
        defeatPanel.SetActive(true);
    }
    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
