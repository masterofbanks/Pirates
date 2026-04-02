using UnityEngine;

public class PlayerShipManager : MonoBehaviour
{
    [Header("Grid Stuff")]
    [SerializeField] private LayerMask GridLayer;



    //components
    #region
    private ShipController shipController;
    public static PlayerShipManager Instance;
    #endregion

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }

        else
        {
            Destroy(gameObject);
        }
        shipController = GetComponent<ShipController>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Terrain"))
        {
            Debug.Log("Collided with terrain");
            shipController.StopPlayer();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("GridPoint"))
        {
            CellStats cell = other.gameObject.GetComponent<CellStats>();
            shipController.CurrentCell = cell;
            shipController.TestForNewDirection(other.transform.position); 
            if(cell.exitCell != null)
            {
                Debug.Log("Trying to move player to exit cell");
                shipController.MovePlayer(cell.exitCell.gameObject.transform.position);
            }
        }

        else if (other.CompareTag("Item"))
        {
            Debug.Log("hit item");
            ItemBehavior newItemBehavior = other.gameObject.GetComponent<BoxOfItemsBehavior>().FindNewItem();
            shipController.CurrentItem = newItemBehavior;
            Destroy(other.gameObject);
            Debug.Log(shipController.CurrentItem.ToString());

        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("GridPoint"))
        {
            shipController.TestForNewDirection(other.transform.position);
        }
    }

    public CellStats GetCurrentCell()
    {
        return shipController.CurrentCell;
    }
}
