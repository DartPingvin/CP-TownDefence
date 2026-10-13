using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishUser : MonoBehaviour
{
    [SerializeField] private FishScript fish;
    [SerializeField] private DiverScript diver;
    [SerializeField] private FighterCode fighter;
    [SerializeField] private float startTime;
    [SerializeField] private Image timerImage;
    [SerializeField] private int fishGet;
    [SerializeField] private TextMeshProUGUI production;
    [SerializeField] private DefeatCode defeatC;
    private float fishTime;
    private void Awake()
    {
        fishTime = startTime;
    }
    private void Update()
    {
        AddFish();
        UpdateUI();
    }
    private void AddFish()
    {
        fishTime -= Time.deltaTime;
        timerImage.fillAmount = fishTime / startTime;
        if (fishTime < 0)
        {
            fishTime = startTime;
            fish.GetFish(fishGet+(diver.DiverCount)*2);
            if(diver.DiverCount < 0)
            {
                Defeat();
            }
        }
    }
    public void DiverUpgraded()
    {
        fishGet++;
        UpdateUI();
    }
    private void UpdateUI()
    {
        production.text = $"{fishGet+(diver.DiverCount)*2} Fish will be produced!";
    }
    private void Defeat()
    {
        defeatC.ToDefeat();
    }
}
