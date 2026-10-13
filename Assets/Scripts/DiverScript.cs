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
    [SerializeField] private EventsCode events;
    [SerializeField] private float Dealay;
    private float timerTime;
    private bool buyDiver = false;
    public int DiverCount { get; private set; }

    private void Awake()
    {
        DiverCount = StartDiverCount;
        BuyDiver.onClick.AddListener(AddDiverButton);
        timerTime = Dealay;
        UpdateUI();
    }
    private void Update()
    {
        ButtonUpdate();
    }
    private void UpdateUI()
    {
        DiverText.text = $"You have {DiverCount} Divers!";
    }
    private void ButtonUpdate()
    {
        if (fish.FishCount < DiverCost)
        {
            BuyDiver.gameObject.SetActive(false);
        }
        else
        {
            BuyDiver.gameObject.SetActive(true);
        }
        if (buyDiver)
        {
            timerTime -= Time.deltaTime;
            BuyDiver.image.fillAmount = timerTime / Dealay;
            if (timerTime / Dealay>0)
            {
                BuyDiver.interactable = false;
            }
            else
            {
                BuyDiver.image.fillAmount = 1;
                AddDiver(1);
                fish.SpendFish(DiverCost);
                BuyDiver.interactable = true;
                buyDiver = false;
                UpdateUI();
            }
        }
    }
    private void AddDiverButton()
    {
        buyDiver = true;
        timerTime = Dealay;
    }
    public void KillDiver(int count)
    {
        DiverCount -= count;
        UpdateUI();
    }
    public void AddDiver(int count)
    {
        DiverCount+= count;
        if (DiverCount % 25 == 0 && DiverCount > 24)
        {
            events.ForcedWave(DiverCount/5);
        }
        UpdateUI();
    }
}
