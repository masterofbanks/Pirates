using UnityEngine;

public abstract class ItemBehavior
{
    public string Name;
    protected PlayerShipManager shipManager;
    
    public abstract void Act();
    public override string ToString()
    {
        return $"Current Item in Hand is {Name}";
    }
}

public class BoostItem : ItemBehavior
{
    private BoostStats boostStats;
    public BoostItem(PlayerShipManager shipManager, BoostStats stats, string name)
    {
        this.shipManager = shipManager;
        boostStats = stats;
        Name = name;
    }

    public override void Act()
    {
        Rigidbody rb = shipManager.gameObject.GetComponent<Rigidbody>();
        ShipController controller = shipManager.gameObject.GetComponent<ShipController>();
        controller.StartBoost(boostStats.BoostDuration, boostStats.BoostSpeed);


    }
}

public class TeleporterItem : ItemBehavior 
{
    public TeleporterItem(string name)
    {
        Name = name;
    }

    public override void Act()
    {
        ItemMediator.Instance.PutDownPortal();
    }

}


