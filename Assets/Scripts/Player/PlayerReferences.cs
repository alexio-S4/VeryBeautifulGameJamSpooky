using UnityEngine;

public class PlayerReferences : MonoBehaviour
{
    [Header("[INFOS - Read Only]")]
    [SerializeField] private Interactable _currentInteractable; 
    public Interactable CurrentInteractable { get => _currentInteractable; set => _currentInteractable = value; }

    [Header("[REFERENCES]")]
    [SerializeField] private PlayerController _controller; 
    public PlayerController Controller => _controller;

    [SerializeField] private PlayerControls _controls; 
    public PlayerControls Controls => _controls;

    private void Awake()
    {
        // WATCH DOGS : if values not assigned in Inspector
        if (_controls == null) { _controls = GetComponentInChildren<PlayerControls>(); }
        if (_controller == null) { _controller = GetComponent<PlayerController>(); }
    }
}
