using TMPro;
using UnityEngine;

public class DiverScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI DiverText;
    [SerializeField] private int StartDiverCount;
    public int DiverCount = 0;

    private void Awake()
    {
        DiverCount = StartDiverCount;
        UpdateUI();
    }
    private void UpdateUI()
    {
        DiverText.text = $"You have {DiverCount} Divers!";
    }
}
