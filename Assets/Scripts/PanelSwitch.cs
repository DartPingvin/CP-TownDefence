using UnityEngine;
using UnityEngine.UI;

public class PanelSwitch : MonoBehaviour
{
    [SerializeField] private GameObject currentPanel;
    [SerializeField] private GameObject nextPanel;
    [SerializeField] private Button changeButton;

    private void Awake()
    {
        changeButton.onClick.AddListener(ChangeScene);
    }
    private void ChangeScene()
    {
        currentPanel.SetActive(false);
        nextPanel.SetActive(true);
    }
}
