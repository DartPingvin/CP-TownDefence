using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopGame : MonoBehaviour
{
    [SerializeField] private Goods[] goods;
    [SerializeField] private Transform rootPanel;
    [SerializeField] private GameObject prefab;
    [SerializeField] private Button nextDay;
    [SerializeField] private TextMeshProUGUI sum;

    private List<PrefabScript> _prefabList;
    private void Awake()
    {
        nextDay.onClick.AddListener(RaiseCost);
        ClearItems();
        InitItems();
    }
    private void ClearItems()
    {
        for (int i = 0; i < rootPanel.childCount; i++)
        {
            Destroy(rootPanel.GetChild(i).gameObject);
        }
    }
    private void InitItems()
    {
        _prefabList = new List<PrefabScript>();
        for (int i = 0; i < goods.Length; i++)
        {
            var instance = Instantiate(prefab, rootPanel);
            if (instance.TryGetComponent(out PrefabScript prefabscript))
            {
                prefabscript.DrawItems(goods[i].Name, goods[i].Price);
                _prefabList.Add(prefabscript);
            }
        }
    }
    private void RaiseCost()
    {
        for(int i = 0; i < _prefabList.Count; i++)
        {
            goods[i].Price += goods[i].Price;
            _prefabList[i].DrawItems(goods[i].Name, goods[i].Price);
        }
    }
}

[Serializable]
public class Goods
{
    [field: SerializeField] public string Name;
    [field: SerializeField] public float Price;
}
