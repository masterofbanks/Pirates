using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement Values")]
    [SerializeField] private float NormalSpeed = 5f;

    private float _speed;
    private Rigidbody _rigidbody;
    private bool teleporting = false;

    [Header("Pathfinding Behavior")]
    public CellStats CurrentCell;
    public CellStats TargetCell;
    public CellStats NextCell;
    public List<Transform> Path;
    private PathfindingBehavior _pathfindingBehavior;
    private Tuple<int, int> currentMovementDirection;
    private void Awake()
    {
        _pathfindingBehavior = GetComponent<PathfindingBehavior>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _speed = NormalSpeed;
        currentMovementDirection = new Tuple<int, int>(0, 0);
    }

    private void FixedUpdate()
    {
        TargetCell = PlayerShipManager.Instance.GetCurrentCell();
        if (Path != null && Path.Count > 0 && !teleporting)
        {
            NextCell = Path[0].GetComponent<CellStats>();
            MoveToNextCell(NextCell.transform);
            currentMovementDirection = EntityGrid.Instance.SubtractCoords(NextCell.GetCellCoords(), CurrentCell.GetCellCoords());
        }
    }

    private void MoveToNextCell(Transform target)
    {
        Vector3 directionOfMovement = (target.position - _rigidbody.position).normalized;
        _rigidbody.MovePosition(_rigidbody.position + directionOfMovement * _speed * Time.fixedDeltaTime);
        Quaternion targetRotation = Quaternion.LookRotation(directionOfMovement);
        _rigidbody.MoveRotation(targetRotation);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("GridPoint"))
        {
            CellStats cell = other.gameObject.GetComponent<CellStats>();
            CurrentCell = cell;
            if (cell.exitCell != null)
            {
                Debug.Log("Trying to move enemy to exit cell");
                teleporting = true;
                _rigidbody.MovePosition(cell.exitCell.gameObject.transform.position);
            }
            Path = _pathfindingBehavior.FindAStarPath(CurrentCell, TargetCell);
            _pathfindingBehavior.UpdateLine(Path);
            



        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.CompareTag("GridPoint"))
        {
            teleporting = false;
        }
    }
}
