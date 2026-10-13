using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FighterCode : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI FighterText;
    [SerializeField] private int StartFighterCount;
    [SerializeField] private Button BuyFighter;
    [SerializeField] private int FighterCost;
    [SerializeField] private FishScript fish;
    [SerializeField] private float Dealay;
    private float timerTime;
    private bool buyFighter = false;
    public int FighterCount { get; private set; }

    private void Awake()
    {
        FighterCount = StartFighterCount;
        BuyFighter.onClick.AddListener(AddFighterButton);
        timerTime = Dealay;
        UpdateUI();
    }
    private void Update()
    {
        ButtonUpdate();
    }
    private void ButtonUpdate()
    {
        if (fish.FishCount < FighterCost)
        {
            BuyFighter.gameObject.SetActive(false);
        }
        else
        {
            BuyFighter.gameObject.SetActive(true);
        }
        if (buyFighter)
        {
            timerTime -= Time.deltaTime;
            BuyFighter.image.fillAmount = timerTime / Dealay;
            if (timerTime / Dealay > 0)
            {
                BuyFighter.interactable = false;
            }
            else
            {
                BuyFighter.image.fillAmount = 1;
                AddFighter(1);
                fish.SpendFish(FighterCost);
                BuyFighter.interactable = true;
                buyFighter = false;
                UpdateUI();
            }
        }
    }
    private void UpdateUI()
    {
        FighterText.text = $"You have {FighterCount} Fighters!";
    }
    private void AddFighterButton()
    {
        buyFighter = true;
        timerTime = Dealay;
    }
    public void KillFighter(int count)
    {
        FighterCount -= count;
        if (FighterCount < 0)
        {
            FighterCount = 0;
        }
        UpdateUI();
    }
    public void AddFighter(int count)
    {
        FighterCount += count;
        if (FighterCount < 0)
        {
            FighterCount = 0;
        }
        UpdateUI();
    }
}
