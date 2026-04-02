using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{

    [Header("Movement Variables")]
    [SerializeField] private float NormalMovementSpeed;
    private Vector3 _currentMovementDirection;
    private Vector3 _newMovementDirection;
    private Quaternion _currentOrientation;
    private Quaternion _newOrientation;
    private Rigidbody _rigidbody;
    public float _movementSpeed;   

    public CellStats CurrentCell;

    public ItemBehavior CurrentItem;

    //input
    #region
    public InputSystem_Actions InputActions;
    private InputAction _moveRight;
    private InputAction _moveUp;
    private InputAction _moveLeft;
    private InputAction _moveDown;
    private InputAction _interact;
    private InputAction _peformTP;
    private InputAction _giveBoost;
    private InputAction _giveTP;
    #endregion

    //Directions
    #region
    private Vector3 _rightDirection = new Vector3(0, 0, 1);
    private Vector3 _leftDirection = new Vector3(0, 0, -1);
    private Vector3 _downDirection = new Vector3(1, 0, 0);
    private Vector3 _upDirection = new Vector3(-1, 0, 0);
    #endregion


    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        InputActions = new InputSystem_Actions();
    }
    void Start()
    {
        _newMovementDirection = _rightDirection;
        _rigidbody.MovePosition(CurrentCell.gameObject.transform.position);
        _currentMovementDirection = _newMovementDirection;
        _movementSpeed = NormalMovementSpeed;
        _rigidbody.linearVelocity = _currentMovementDirection * _movementSpeed;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = _currentMovementDirection * _movementSpeed;
        _rigidbody.MoveRotation(_currentOrientation.normalized);
    }

    public void TestForNewDirection(Vector3 gridPointPosition)
    {
        Tuple<int, int> newProposedCellCoords = new Tuple<int, int>(-1, -1);
        Tuple<int, int> currentCellCoords = CurrentCell.GetCellCoords();
        if(_newMovementDirection == _rightDirection)
        {
            newProposedCellCoords = EntityGrid.Instance.AddCoords(currentCellCoords, new Tuple<int, int>(0, 1));
        }

        else if(_newMovementDirection == _leftDirection)
        {
            newProposedCellCoords = EntityGrid.Instance.AddCoords(currentCellCoords, new Tuple<int, int>(0, -1));
        }
        else if(_newMovementDirection == _upDirection)
        {
            newProposedCellCoords = EntityGrid.Instance.AddCoords(currentCellCoords, new Tuple<int, int>(-1, 0));
        }

        else if(_newMovementDirection == _downDirection)
        {
            newProposedCellCoords = EntityGrid.Instance.AddCoords(currentCellCoords, new Tuple<int, int>(1, 0));
        }

        else
        {
            Debug.Log($"_newMovementDirection is {_newMovementDirection}, and has broken TestForNewDirection");
            return;
        }

        if (EntityGrid.Instance.IsSailableForShip(newProposedCellCoords))
        {
            if (_currentMovementDirection != _newMovementDirection)
            {
                _rigidbody.MovePosition(gridPointPosition);
            }
            _currentMovementDirection = _newMovementDirection;
            _currentOrientation = _newOrientation;
        }
        
    }

    private void MoveRight(InputAction.CallbackContext context)
    {
        _newMovementDirection = _rightDirection;
        _newOrientation = Quaternion.identity;  
    }

    private void MoveLeft(InputAction.CallbackContext context)
    {
        _newMovementDirection = _leftDirection;
        _newOrientation = Quaternion.Euler(0, 180, 0);
    }

    private void MoveDown(InputAction.CallbackContext context)
    {
        _newMovementDirection = _downDirection;
        _newOrientation = Quaternion.Euler(0, 90, 0);
    }

    private void MoveUp(InputAction.CallbackContext context)
    {
        _newMovementDirection = _upDirection;
        _newOrientation = Quaternion.Euler(0, -90, 0);
    }

    private void InteractMethod(InputAction.CallbackContext context)
    {
        if(CurrentItem != null)
        {
            CurrentItem.Act();
            CurrentItem = null;
        }

        else
        {
            Debug.Log("Current Item is NULL");
        }
        
    }

    private void TeleportPlayer(InputAction.CallbackContext context)
    {
        if(ItemMediator.Instance.TeleportTransform != null)
        {
            _rigidbody.MovePosition(ItemMediator.Instance.TeleportTransform.position);
            ItemMediator.Instance.CleanUpPortal();
            Debug.Log("Performed a Teleport");
        }

        else
        {
            Debug.Log("You do not have a teleport item in hand!");
        }
    }

    private void GiveBoostMethod(InputAction.CallbackContext context)
    {
        CurrentItem = ItemMediator.Instance.BoostItem();
        Debug.Log("Gave a Boost Item to the Player");
    }


    private void GiveTeleporter(InputAction.CallbackContext context)
    {
        CurrentItem = ItemMediator.Instance.TeleporterItem();
        Debug.Log("Gave a teleporter item to the player");
    }
    private void OnEnable()
    {
        _moveRight = InputActions.Player.MoveRight;
        _moveUp = InputActions.Player.MoveUp;
        _moveLeft = InputActions.Player.MoveLeft;
        _moveDown = InputActions.Player.MoveDown;
        _interact = InputActions.Player.Interact;
        _peformTP = InputActions.Player.PerformTP;
        _giveBoost = InputActions.Player.GiveBoost;
        _giveTP = InputActions.Player.GiveTeleporter;

        _moveRight.Enable();
        _moveUp.Enable();
        _moveLeft.Enable(); 
        _moveDown.Enable();
        _interact.Enable();
        _peformTP.Enable();
        _giveBoost.Enable();
        _giveTP.Enable();

        _moveRight.performed += MoveRight;
        _moveLeft.performed += MoveLeft;
        _moveDown.performed += MoveDown;
        _moveUp.performed += MoveUp;
        _interact.performed += InteractMethod;
        _peformTP.performed += TeleportPlayer;
        _giveBoost.performed += GiveBoostMethod;
        _giveTP.performed += GiveTeleporter;
    }

    private void OnDisable()
    {
        _moveRight.Disable();
        _moveUp.Disable();
        _moveLeft.Disable();
        _moveDown.Disable();
        _interact.Disable();
        _giveBoost.Disable();
        _giveTP.Disable();
        _peformTP.Disable();
    }

    public void StartBoost(float boostDuration, float boostSpeed)
    {
        StartCoroutine(BoostRoutine(boostDuration, boostSpeed));
    }

    private IEnumerator BoostRoutine(float boostDuration, float boostSpeed)
    {
        _movementSpeed = boostSpeed;
        yield return new WaitForSeconds(boostDuration);
        _movementSpeed = NormalMovementSpeed;
    }

    public void StopPlayer()
    {
        _rigidbody.linearVelocity = Vector3.zero;   
    }

    public void MovePlayer(Vector3 position)
    {
        _rigidbody.MovePosition(position);
    }
}
