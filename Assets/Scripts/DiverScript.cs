using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DiverScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI DiverText;
    [SerializeField] private int StartDiverCount;
    [SerializeField] private Button BuyDiver;
    [SerializeField] private int DiverCost;
    [SerializeField] private FishScript fish;
    public int DiverCount { get; private set; }

    private void Awake()
    {
        DiverCount = StartDiverCount;
        BuyDiver.onClick.AddListener(AddDiver);
        UpdateUI();
    }
    private void Update()
    {
        if (fish.FishCount<DiverCost)
        {
            
        }
    }
    private void UpdateUI()
    {
        DiverText.text = $"You have {DiverCount} Divers!";
    }
    private void AddDiver()
    {
        DiverCount++;
    }
}
