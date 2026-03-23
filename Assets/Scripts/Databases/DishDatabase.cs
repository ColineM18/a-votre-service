using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Dish;

[CreateAssetMenu(fileName = "Databases", menuName = "ScriptableObjects/DishDatabase")]
public class DishDatabase : ScriptableObject
{
    public Sprite emptyPlate;
    public Sprite emptyBowl;

    public List<DishData> dishData;
    [Serializable]
    public class DishData
    {
        public string ID;
        public Sprite food;
        public Sprite dish;
        public PlateType plateType;
        public bool dessert;
    }

    public DishData GetData(string dishID)
    {
        return dishData.FirstOrDefault(d => dishID == d.ID);
    }

    public DishData GetRandom(bool dessert = false)
    {
        var dishes = dishData.Where(d => d.dessert == dessert).ToList();
        int random = UnityEngine.Random.Range(0, dishes.Count);
        return dishes[random];
    }
}
