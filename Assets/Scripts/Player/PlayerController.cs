using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerReferences))]
public class PlayerController : MonoBehaviour
{
    [Header("[MOVEMENTS]")]
    [SerializeField] private float _movementSpeed = 5f;

    [Header("[INTERACTIONS]")]
    [SerializeField] private float _interactMaxTime = 3f;

    [Header("[SPRITES TYPES]")]
    [SerializeField] private Sprite _spriteFront;
    [SerializeField] private Sprite _spriteBack;
    [SerializeField] private Sprite _spriteSide;

    [Header("TEXT SYSTEM")]
    [SerializeField] private TextReader _textSystem;

    [Header("[REFERENCES]")]
    [SerializeField] private PlayerReferences _player; 

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
     
    private TaskObject _currentTask;
    public TaskObject CurrentTask => _currentTask;

    private bool _wantToInteract = false;
     private InteractUI _interactUI;
    private float _interactingTime;

    public Action<Goal> OnTaskComplete;

    private void Awake()
    {
        if (_player == null)
        {
            _player = GetComponent<PlayerReferences>();
        }

        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        if (_interactUI == null) { _interactUI = GetComponentInChildren<InteractUI>(); }

    }

    private void Update()
    {
        SwitchSprite();
        UpdateInteract();
    }

    private void FixedUpdate()
    {
        // On s'assure que le système de texte est assigné, qu'il est actif dans la scène ET qu'on parle
        if (_textSystem != null && _textSystem.isActiveAndEnabled && _textSystem.isTalking)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            return;
        }

        _rigidbody.linearVelocity = _player.Controls.MoveInputs.normalized * _movementSpeed;
    }

    /// INTERACTABLE METHODS 
    public void SetCurrentInteractable(Interactable interactable)
    {
        _player.CurrentInteractable = interactable;
    }

    public void ClearCurrentInteractable()
    {
        _player.CurrentInteractable = null;
    }

    private void SwitchSprite()
    {
        // On bloque l'animation de marche pendant le dialogue
        if (_textSystem != null && _textSystem.isActiveAndEnabled && _textSystem.isTalking)
        {
            return;
        }

        if (_player.Controls.MoveInputs == Vector2.zero)
        {
            return;
        }

        if (Mathf.Abs(_player.Controls.MoveInputs.x) > Mathf.Abs(_player.Controls.MoveInputs.y))
        {
            _spriteRenderer.sprite = _spriteSide;
            _spriteRenderer.flipX = _player.Controls.MoveInputs.x < 0;
        }
        else
        {
            _spriteRenderer.flipX = false;
            _spriteRenderer.sprite = _player.Controls.MoveInputs.y > 0 ? _spriteBack : _spriteFront;
        }
    }

    private void DisplayInteractWheel()
    {
        Debug.Log("Try interact");
        // If I can interact with...
        _interactingTime = 0f;
        _interactUI.Progress(0f);
        _interactUI.Show();
    }

    private void UpdateInteract()
    {
        if (!_wantToInteract) return;

        _interactingTime += Time.deltaTime;
        _interactUI.Progress(_interactingTime / _interactMaxTime);

        if (_interactingTime >= _interactMaxTime)
        {
            _wantToInteract = false;
            _interactingTime = 0f;
            _interactUI.Progress(0f);
            _interactUI.Hide();

            if (_currentTask != null)
            {
                _currentTask.CompleteTask();
                _currentTask = null;
            }
        }
    }

    public void SetCurrentTask(TaskObject task) 
    {
        _currentTask = task;
    }
    public void ClearCurrentTask() 
    { 
        _currentTask = null; 
    }

}
