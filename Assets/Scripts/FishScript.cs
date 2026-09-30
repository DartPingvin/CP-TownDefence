using TMPro;
using UnityEngine;

public class FishScript : MonoBehaviour
{
    [SerializeField] private int StartFish;
    [SerializeField] private TextMeshProUGUI FishText;

    public int FishCount = 0;

    private void Awake()
    {
        FishCount = StartFish;
        UpdateUI();
    }
    private void Update()
    {
        
    }
    private void UpdateUI()
    {
        FishText.text = $"You have {FishCount} Fish!";
    }
}
