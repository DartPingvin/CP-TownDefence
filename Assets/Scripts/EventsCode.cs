using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventsCode : MonoBehaviour
{
    [SerializeField] private FishScript fishS;
    [SerializeField] private DiverScript diverS;
    [SerializeField] private FighterCode fighterC;
    [SerializeField] private SurgeonCode surgeonC;
    [SerializeField] private EnemyWaves enemyW;
    [SerializeField] private SteelCode steelC;
    [SerializeField] private Image timerR;
    [SerializeField] private TextMeshProUGUI announcment;
    [SerializeField] private TextMeshProUGUI eventText;
    [SerializeField] private Button readevent;
    [SerializeField] private float timeSet;
    [SerializeField] private int DiverNeeded;

    private float timeGet;
    private string textOfEvent;
    int rand;
    private void Awake()
    {
        readevent.onClick.AddListener(ResetNews);
        TimerSet();
    }
    private void ResetNews()
    {
        announcment.text = "No new events!";
    }
    private void Update()
    {
        Timer();
    }
    private void Timer()
    {
        if (diverS.DiverCount > DiverNeeded)
        {
            timeGet -= Time.deltaTime;
            timerR.fillAmount = timeGet / timeSet;
            if (timeGet < 0)
            {
                RandomEvent();
                TimerSet();
            }
        }
    }
    private void TimerSet()
    {
        timeGet = timeSet;
    }
    public void ForcedWave(int bonus)
    {
        if (!enemyW.WaveStart)
        {
            enemyW.StartWave(Random.Range(-1, 11) + bonus);
            textOfEvent = "Our Rapid Devolopment Had Draw To Many Atention! Neigborous Outpust Is Going To Attack Us!";
            UpdateUI();
            announcment.text = "New event! Click to read!";
        }
    }
    private void RandomEvent()
    {
        int eventnum = Random.Range(0,6);
        switch (eventnum)
        {
            case 0:
            case 1:
            case 2:
                if (!enemyW.WaveStart)
                {
                    enemyW.StartWave(Random.Range(0,6));
                    textOfEvent = "Oh No! Our Glorius Outpost Soon Will Be Under Attack! Nauty Manumbrius Will Try To Kill Us All! Quick! Buy Fighters So That Manumbriums Will Kill Them Instead Of Us!";
                    UpdateUI();
                }
                else
                {
                    RandomEvent();
                }
                break;
            case 3:
                rand = Random.Range(-10, 11);
                fishS.GetFish(rand);
                if(rand == 0)
                {
                    textOfEvent = "Our Divers Had Spoted a Bunch Of Fishes! They Tried To Catch Them All, But Failed To Catch Even One!";
                }
                else if (rand > 0)
                {
                    textOfEvent = $"Our Divers Had Spoted a Bunch Of Fishes! They Had Managed To Catch {rand} Fishes!";
                }
                else
                {
                    textOfEvent = $"Our Divers Had Spoted a Bunch Of Fishes! Our Divers Had Been Scammed! They Let Free {Mathf.Abs(rand)} Fishes!";
                }
                UpdateUI();
                break;
            case 4:
                rand = Random.Range(-1, 6);
                diverS.AddDiver(rand);
                if(rand == -1)
                {
                    textOfEvent = "One Of Our Divers Tried To Escape Our Glorius Outpost! He Was Eaten By Manumbrium!";
                }
                else
                {
                    textOfEvent = $"There Was a Drowning Submarine Nearby! Our Divers Had Managed To Save {rand} Divers!";
                }
                UpdateUI();
                break;
            case 5:
                rand = Random.Range(-1, 2);
                fighterC.AddFighter(rand);
                if(rand < 0)
                {
                    if (fighterC.FighterCount>0)
                    {
                        textOfEvent = "One Of Our Fighters Tried To Start a Revolt! He Was Executed on Spot!";
                    }
                    else
                    {
                        textOfEvent = "Neighborus Outpost Was Destroyed Due Fighters Revolt! Luckely We Have No Fighters!";
                    }
                }
                else if (rand > 0)
                {
                    textOfEvent = "A Nearby Outpost Had Sent Us One Of Theirs Fighters!";
                }
                else
                {
                    if (fighterC.FighterCount > 0)
                    {
                        textOfEvent = "One Of Our Fighters Whanted To Start a Revolt! But He Rethinked His Position And No Longer Wants To Start a Revolt!";
                    }
                    else
                    {
                        textOfEvent = "Your Citizens Wants To Be Fighters, Train Them As Fighters For Some Fish So They Can Defend Our Outpost!";
                    }
                }
                UpdateUI();
                break;
            default: break;
        }
        announcment.text = "New event! Click to read!";
    }
    public void WaveFinish(int enemys)
    {
        if (fighterC.FighterCount >= enemys)
        {
            fighterC.KillFighter(enemys);
            enemyW.AddWaveCount(1);
            steelC.AddSteel(surgeonC.SurgeonCount);
        }
        else if (fighterC.FighterCount!=0)
        {
            fighterC.KillFighter(enemys - fighterC.FighterCount);
            diverS.KillDiver((enemys - (enemys - fighterC.FighterCount))*3);
        }
        else
        {
            diverS.KillDiver(enemys*3);
            enemyW.AddWaveCount(-1);
        }
    }
    private void UpdateUI()
    {
        eventText.text = textOfEvent;
    }
}
