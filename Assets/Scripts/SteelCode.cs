using TMPro;
using UnityEngine;

public class SteelCode : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI SteelCountText;
    [SerializeField] private int StartSteelCount;
    [SerializeField] private UpgradesCode upgrade;

    public int SteelCount { get; private set; }

    private void Awake()
    {
        SteelCount = StartSteelCount;
        UpdateUI();
    }
    public void AddSteel(int count)
    {
        SteelCount += count;
        upgrade.ButtonSetter(SteelCount);
    }
    private void UpdateUI()
    {
        SteelCountText.text = $"You Have {SteelCount} Steel!";
    }
}
