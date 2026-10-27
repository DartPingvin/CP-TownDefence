using NUnit.Framework;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BurgerGame : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI Output;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button createRecepy;
    [SerializeField] private Dish[] dishes;
    private string[] _ingridients;

    private void Awake()
    {
        createRecepy.onClick.AddListener(CreateRecepy);
        inputField.onValueChanged.AddListener(ValidateInputField);
    }
    private void ValidateInputField(string input)
    {
        _ingridients = inputField.text.Split(' ');
        foreach (string s in _ingridients)
        {
            Debug.Log(s);
        }
    }
    private void CreateRecepy()
    {
        Validate(_ingridients);
    }
    private void Validate(string[] input)
    {
        string dishName = "";
        for (int i = 0; i < dishes.Length; i++)
        {
            if (dishes[i].Ingridients.Length == input.Length)
            {
                int ingridientsCount = input.Length;
                for(int j = 0; j < input.Length;j++)
                {
                    Debug.Log($"{dishes[i].Name} {dishes[i].Ingridients[j]} {input[j]}");
                    if (dishes[i].Ingridients.Contains(input[j]))
                    {
                        ingridientsCount--;
                        Debug.Log("true");
                    }
                    else
                    {
                        Debug.Log("false");
                    }
                }
                if (ingridientsCount == 0)
                {
                    dishName = dishes[i].Name;
                    UpdateUI(dishName);
                    return;
                }
            }
        }
        UpdateUI("Error!");
    }
    private void UpdateUI(string input)
    {
        Output.text = input;
    }
}
[Serializable]
public class Dish
{
    [field:SerializeField] public string Name {  get; private set; }
    [field:SerializeField] public string[] Ingridients { get; private set; }
}
