using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyWaves : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI EnemyAmount;
    [SerializeField] private TextMeshProUGUI WaveCount;
    [SerializeField] private Image WaveTimerImage;
    [SerializeField] private int TimerSet;
    [SerializeField] private int StartWaveCount;
    [SerializeField] private EventsCode events;

    public bool WaveStart = false;
    private float timer;
    private int enemysCount;
    public int waveCount { get; private set; }

    private void Awake()
    {
        timer = TimerSet;
        waveCount = StartWaveCount;
        UpdateUI();
    }
    private void Update()
    {
        if (WaveStart)
        {
            WaveTimer();
        }
    }
    private void WaveTimer()
    {
        timer -= Time.deltaTime;
        WaveTimerImage.fillAmount = timer / TimerSet;
        if (timer<0)
        {
            WaveTimerImage.fillAmount = 1;
            EndWave();
        }
    }
    public void StartWave(int bonus)
    {
        WaveStart = true;
        enemysCount = 2 * waveCount + 1 * waveCount + bonus;
        UpdateUI();
    }
    private void EndWave()
    {
        timer = TimerSet+waveCount*5;
        WaveStart = false;
        events.WaveFinish(enemysCount);
        enemysCount = 0;
        UpdateUI();
    }
    public void AddWaveCount(int count)
    {
        waveCount += count;
        if (waveCount < 0)
        {
            waveCount = 0;
        }
    }
    private void UpdateUI()
    {
        EnemyAmount.text = $"{enemysCount} Enemys will attack you!";
        WaveCount.text = $"{waveCount-1} Waves survived!";
    }
}
