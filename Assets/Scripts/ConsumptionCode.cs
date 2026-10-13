using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConsumptionCode : MonoBehaviour
{
    [SerializeField] private FishScript fish;
    [SerializeField] private DiverScript diver;
    [SerializeField] private FighterCode fighter;
    [SerializeField] private SurgeonCode surgeon;
    [SerializeField] private TextMeshProUGUI consumption;
    [SerializeField] private Image consumptionTimer;
    [SerializeField] private int consumptionTime;
    private int starving = 0;
    private float timerTime;

    private void Awake()
    {
        UpdateUI();
        timerTime = consumptionTime;
    }
    private void Update()
    {
        UpdateUI();
    }
    private void UpdateUI()
    {
        if (fish.FishCount < diver.DiverCount + fighter.FighterCount + surgeon.SurgeonCount)
        {
            consumptionTimer.color = Color.red;
        }
        else if (fish.FishCount == diver.DiverCount + fighter.FighterCount + surgeon.SurgeonCount)
        {
            consumptionTimer.color = Color.yellow;
        }
        else
        {
            consumptionTimer.color = Color.green;
        }
        timerTime -= Time.deltaTime;
        consumptionTimer.fillAmount = timerTime / consumptionTime;
        if (timerTime < 0)
        {
            timerTime = consumptionTime;
            fish.SpendFish(diver.DiverCount + fighter.FighterCount + surgeon.SurgeonCount*2);
            if (fish.FishCount<0)
            {
                starving = Mathf.Abs(fish.FishCount);
                Starve(starving);
            }
        }
        consumption.text = $"{diver.DiverCount + fighter.FighterCount + surgeon.SurgeonCount*2} Fish will be consumed!";
    }
    private void Starve(int starving)
    {
        if (fighter.FighterCount>0)
        {
            fighter.KillFighter(starving);
            if (fighter.FighterCount < 0)
            {
                starving = Mathf.Abs(fighter.FighterCount);
                fighter.AddFighter(starving);
                if (surgeon.SurgeonCount>0)
                {
                    surgeon.AddSurgeon(0-starving*2);
                    if (surgeon.SurgeonCount<0)
                    {
                        starving = Mathf.Abs(surgeon.SurgeonCount);
                        surgeon.AddSurgeon(starving*2);
                        diver.AddDiver(0-starving);
                    }
                    else
                    {
                        return;
                    }
                }
            }
            else
            {
                return;
            }
        }
        else if (surgeon.SurgeonCount > 0)
        {
            surgeon.AddSurgeon(0 - starving*2);
            if (surgeon.SurgeonCount < 0)
            {
                starving = Mathf.Abs(surgeon.SurgeonCount);
                surgeon.AddSurgeon(starving*2);
                diver.AddDiver(0 - starving);
            }
            else
            {
                return;
            }
        }
        else
        {
            diver.KillDiver(starving);
        }
        starving = 0;
    }
}
