using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))] 
public class TaskObject : MonoBehaviour
{
    [Header("[SETTINGS]")]
    [SerializeField] private PlayerReferences _player;

    [Header("Paramètres de la tâche")]
    public GoalType goalType = GoalType.None; 

    [Header("Skins")]
    public Sprite dirtySprite; 
    public Sprite cleanSprite; 

    private SpriteRenderer _spriteRenderer;
    private bool _isComplete = false;

    private InteractUI _UIWheelEvent;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.sprite = dirtySprite; 

        if (_player == null) { Debug.LogWarning("ADD PLAYER REF TO TASK "); }
        if (_UIWheelEvent == null) { _UIWheelEvent = _player.GetComponentInChildren<InteractUI>(); }

    }

    //private void OnEnable()
    //{
    //    _UIWheelEvent.OnWheelComplete += CompleteTask;
    //}
    //private void OnDisable()
    //{
    //    _UIWheelEvent.OnWheelComplete -= CompleteTask;
    //}

    public void CompleteTask()
    {
        Debug.Log("Try Complete Task");
        if (_isComplete) return;
        //Debug.Log("Task not Complete");

        if (_player.CurrentInteractable.Task != this) return;


        _isComplete = true;
        _spriteRenderer.sprite = cleanSprite; 

        // Prévient le GoalsManager que la tâche est accomplie
        if (GoalsManager.Instance != null)
        {
            Debug.Log("Complete Task");

            GoalsManager.Instance.AddProgress(_player.CurrentInteractable.Task.goalType);

        }
    }

    // Détection du joueur spécifique à l'action de nettoyage
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerReferences player = collision.GetComponent<PlayerReferences>();
            if (player != null) player.Controller.SetCurrentTask(this);

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerReferences player = collision.GetComponent<PlayerReferences>();
            if (player != null) player.Controller.ClearCurrentTask();
        }
    }
}