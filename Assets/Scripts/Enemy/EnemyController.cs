using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement Values")]
    [SerializeField] private float NormalSpeed = 5f;

    private float _speed;
    private Rigidbody _rigidbody;

    [Header("Pathfinding Behavior")]
    public CellStats CurrentCell;
    public CellStats TargetCell;
    public CellStats NextCell;
    public List<Transform> Path;
    private PathfindingBehavior _pathfindingBehavior;

    private void Awake()
    {
        _pathfindingBehavior = GetComponent<PathfindingBehavior>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _speed = NormalSpeed;
    }

    private void FixedUpdate()
    {
        if(Path != null && Path.Count > 0)
        {
            NextCell = Path[0].GetComponent<CellStats>();
            MoveToNextCell(NextCell.transform);

        }
    }

    private void MoveToNextCell(Transform target)
    {
        Vector3 directionOfMovement = (target.position - _rigidbody.position).normalized;
        _rigidbody.MovePosition(_rigidbody.position + directionOfMovement * _speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("GridPoint"))
        {
            CurrentCell = other.gameObject.GetComponent<CellStats>();
            Path = _pathfindingBehavior.FindAStarPath(CurrentCell, TargetCell);
            _pathfindingBehavior.UpdateLine(Path);
        }
    }
}
