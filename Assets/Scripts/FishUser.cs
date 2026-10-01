using UnityEngine;
using UnityEngine.UI;

public class FishUser : MonoBehaviour
{
    [SerializeField] private FishScript fish;
    [SerializeField] private DiverScript diver;
    [SerializeField] private float startTime;
    [SerializeField] private Image timerImage;
    [SerializeField] private int fishGet;
    private float fishTime;
    private void Awake()
    {
        fishTime = startTime;
    }
    private void Update()
    {
        AddFish();
    }
    private void AddFish()
    {
        fishTime -= Time.deltaTime;
        timerImage.fillAmount = fishTime / startTime;
        if (fishTime < 0)
        {
            fishTime = startTime;
            fish.GetFish(fishGet+diver.DiverCount);
        }
    }
}
