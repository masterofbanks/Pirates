using System.Collections.Generic;
using UnityEngine;

public class ItemMediator : MonoBehaviour
{
    
    public BoostStats BoostStats;
    public Transform TeleportTransform;
    public GameObject Portal;

    private static ItemMediator _instance;
    public static ItemMediator Instance
    {
        get
        {
            if( _instance == null || !_instance)
            {
                GameObject itemMediatorPrefab = Resources.Load<GameObject>("ItemMediator");
                GameObject instancedPrefab = Instantiate(itemMediatorPrefab);
                _instance = instancedPrefab.GetComponent<ItemMediator>();
            }

            return _instance;
        }
    }

    private List<ItemBehavior> items = new();
    private void Awake()
    {
        items.Add(new BoostItem(PlayerShipManager.Instance, BoostStats, "Boost"));
        items.Add(new TeleporterItem("Teleporter"));
    }

    public ItemBehavior GetRandomBehavior(System.Random rndGen)
    {
        int randIndex = rndGen.Next(0, items.Count);
        return items[randIndex];
    }

    public ItemBehavior BoostItem()
    {
        return items[0];
    }

    public ItemBehavior TeleporterItem()
    {
        return items[1];
    }

    public void PutDownPortal()
    {
        Destroy(Portal);
        Transform currentCellTransform = PlayerShipManager.Instance.GetCurrentCell().gameObject.transform;
        TeleportTransform = PlayerShipManager.Instance.GetCurrentCell().gameObject.transform;
        Portal = Object.Instantiate(Resources.Load<GameObject>("TP_Plane"), currentCellTransform.position, Quaternion.identity);
    }

    public void CleanUpPortal()
    {
        Destroy(Portal);
        TeleportTransform = null;

    }

}
