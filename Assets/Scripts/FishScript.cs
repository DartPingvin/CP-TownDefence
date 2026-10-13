using TMPro;
using UnityEngine;

public class FishScript : MonoBehaviour
{
    [SerializeField] private int StartFish;
    [SerializeField] private TextMeshProUGUI FishText;

    public int FishCount { get; private set; }

    private void Awake()
    {
        FishCount = StartFish;
        UpdateUI();
    }
    private void UpdateUI()
    {
        FishText.text = $"You have {FishCount} Fish!";
    }
    public void SpendFish(int Spend)
    {
        FishCount -= Spend;
        if (FishCount < 0)
        {
            FishCount = 0;
        }
        UpdateUI();
    }
    public void GetFish(int Get)
    {
        FishCount += Get;
        UpdateUI();
    }
}
