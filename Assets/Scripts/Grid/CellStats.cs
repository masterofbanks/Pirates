using System;
using Unity.VisualScripting;
using UnityEngine;
public class CellStats : MonoBehaviour
{
    public CellStats parent;
    public float F;
    public float G;
    public float H;
    public bool EntityCanSailHere;
    public bool DontSpawnDotHere;
    public bool ShipCanSailHere;
    public CellStats exitCell;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Terrain"))
        {
            //GetComponent<SpriteRenderer>().enabled = true;
            EntityCanSailHere = false;
            ShipCanSailHere = false;
        }
    }


    public Tuple<int, int> GetCellCoords()
    {
        string cellName = gameObject.name;
        int indexOfComma = cellName.IndexOf(',');
        int indexOfLeftParenthesis = cellName.IndexOf('(');
        int indexOfRightParenthesis = cellName.IndexOf(')');

        int xCoordinate = -1;
        if (!Int32.TryParse(cellName.Substring(indexOfLeftParenthesis + 1, indexOfComma - indexOfLeftParenthesis - 1), out xCoordinate))
        {
            xCoordinate = -1;
        }

        int yCoordinate = -1;
        if (!Int32.TryParse(cellName.Substring(indexOfComma + 1, indexOfRightParenthesis - indexOfComma - 1), out yCoordinate))
        {
            yCoordinate = -1;
        }
        ;

        if (!EntityGrid.Instance.IsValidCoordinate(xCoordinate, yCoordinate))
        {
            Debug.Log($"Cell found, but not at a valid coordinate: {xCoordinate}, {yCoordinate}");
        }

        return new Tuple<int, int>(xCoordinate, yCoordinate);
    }
}