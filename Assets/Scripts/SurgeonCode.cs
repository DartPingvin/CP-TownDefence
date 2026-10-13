using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SurgeonCode : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI SurgeonText;
    [SerializeField] private Button BuySurgeon;
    [SerializeField] private int SurgeonCost;
    [SerializeField] private int StartSurgeon;
    [SerializeField] private float Delay;
    [SerializeField] private FishScript fish;
    [SerializeField] private EnemyWaves enemy;
    [SerializeField] private int WaveQuota;
    
    public int SurgeonCount { get; private set; }
    private float timeDelay;
    private bool buy = false;

    private void Awake()
    {
        SurgeonCount = StartSurgeon;
        timeDelay = Delay;
        BuySurgeon.onClick.AddListener(BuyButton);
        UpdateUI();
    }
    private void Update()
    {
        ButtonUpdate();
    }
    private void ButtonUpdate()
    {
        if (fish.FishCount>=SurgeonCost && enemy.waveCount>=WaveQuota)
        {
            BuySurgeon.gameObject.SetActive(true);
        }
        else
        {
            BuySurgeon.gameObject.SetActive(false);
        }
        if (buy)
        {
            timeDelay -= Time.deltaTime;
            BuySurgeon.image.fillAmount = timeDelay/Delay;
            if(timeDelay/Delay > 0)
            {
                BuySurgeon.interactable = false;
            }
            else
            {
                BuySurgeon.image.fillAmount = 1;
                AddSurgeon(1);
                fish.SpendFish(SurgeonCost);
                buy = false;
                BuySurgeon.interactable = true;
                UpdateUI();
            }
        }
    }
    private void BuyButton()
    {
        buy = true;
        timeDelay = Delay;
    }
    public void AddSurgeon(int count)
    {
        SurgeonCount += count;
        if (SurgeonCount < 0)
        {
            SurgeonCount = 0;
        }
    }
    private void UpdateUI()
    {
        SurgeonText.text = $"You Have {SurgeonCount} Surgeon!";
    }
}
