using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] private PlayerReferences _player; 
    private Vector2 _moveInputs;
    public Vector2 MoveInputs => _moveInputs;

    private void Awake()
    {
        if (_player == null) { _player = GetComponentInParent<PlayerReferences>(); }
    }

    public void MoveInputCallback(InputAction.CallbackContext context)
    {
        _moveInputs = context.ReadValue<Vector2>();
    }

    public void InteractInputCallback(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (_player.CurrentInteractable != null)
            {
                _player.CurrentInteractable.TryInteract();
            }
            //if (_currentInteractable != null && _textSystem != null && !_textSystem.isTalking)
            //{
            //    Debug.Log("Show Dialogue");
            //    _textSystem.DisplayText(_currentInteractable.linesToDisplay);
            //    _currentInteractable.OnInteracted();
            //    _wantToInteract = true;
            //    DisplayInteractWheel();
            //    GoalsManager.Instance.ChangeGoalPhase(_currentInteractable.Task.taskType);
            //}
        }

        if (context.canceled)
        {
            ////Debug.Log("Interact canceled");
            //_wantToInteract = false;
            //_interactUI.Hide();
        }

    }

    public void EscInputCallback(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (PauseManager.Instance != null)
            {
                PauseManager.Instance.TogglePause();
            }
        }
    }


}
