using UnityEngine;
using UnityEngine.UI;

public class UpgradesCode : MonoBehaviour
{
    [SerializeField] private Button DiverUpgrade;
    [SerializeField] private FishUser fishU;
    [SerializeField] private int DiverUCost;
    [SerializeField] private float UpgradeDelay;

    private float timerTime;
    private bool Upgrade = false;

    private void Awake()
    {
        DiverUpgrade.onClick.AddListener(UpgradeDiver);
        DiverUpgrade.gameObject.SetActive(false);
        timerTime = UpgradeDelay;
    }
    private void Update()
    {
        UpgradeTimer();
    }
    private void UpgradeTimer()
    {
        if (Upgrade)
        {
            timerTime -= Time.deltaTime;
            DiverUpgrade.image.fillAmount = timerTime / UpgradeDelay;
            if(timerTime/UpgradeDelay > 0)
            {
                DiverUpgrade.interactable = false;
            }
            else
            {
                DiverUpgrade.interactable = true;
                DiverUpgrade.image.fillAmount = 1;
                fishU.DiverUpgraded();
                Upgrade = false;
            }
        }
    }
    private void UpgradeDiver()
    {
        Upgrade = true;
    }
    public void ButtonSetter(int steel)
    {
        if(steel >= DiverUCost)
        {
            DiverUpgrade.gameObject.SetActive(true);
        }
        else
        {
            DiverUpgrade.gameObject.SetActive(false);
        }
    }
}
