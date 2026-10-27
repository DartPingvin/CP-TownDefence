using TMPro;
using UnityEngine;

public class PrefabScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI output;
    public void DrawItems(string name, float cost)
    {
        output.text = name+" Cost: "+cost.ToString();
    }
}
