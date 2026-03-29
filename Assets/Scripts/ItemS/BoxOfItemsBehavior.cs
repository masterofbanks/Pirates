using UnityEngine;
using System.Collections.Generic;

public class BoxOfItemsBehavior : MonoBehaviour
{

    private System.Random rand;
    private void Awake()
    {
        rand = new System.Random();
    }

    public ItemBehavior FindNewItem()
    {
        return ItemMediator.Instance.GetRandomBehavior(rand);
    }
}
