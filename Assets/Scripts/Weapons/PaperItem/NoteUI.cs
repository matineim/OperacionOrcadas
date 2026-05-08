using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NoteUI : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject notePanel;
    public TextMeshProUGUI noteText;
    public TextMeshProUGUI pageCounter; // Opcional: "1 / 3"

    [Header("Input")]
    [SerializeField] private InputActionReference openAction;   // Tecla 4
    [SerializeField] private InputActionReference nextAction;   // Click izquierdo
    [SerializeField] private InputActionReference prevAction;   // Click derecho
    [SerializeField] private InputActionReference closeAction;  // Esc

    [Header("Referencias Player")]
    [SerializeField] private InputActionReference attackAction;     // Player/Attack
    [SerializeField] private InputActionReference secondaryAction;  // Player/SecondAc


    private int _currentIndex = 0;
    private bool _isOpen = false;

    void Update()
    {
        if (openAction.action.WasPressedThisFrame())
            Toggle();

        if (!_isOpen) return;

        if (closeAction.action.WasPressedThisFrame())
            Close();

        // Detectamos clicks del mouse directamente, sin InputActionReference
        if (Mouse.current.leftButton.wasPressedThisFrame) Navigate(1);
        if (Mouse.current.rightButton.wasPressedThisFrame) Navigate(-1);
    }

    void Toggle()
    {
        if (_isOpen) Close();
        else Open();
    }

    void Open()
    {
        List<string> notes = NoteInventory.Instance.notes;
        if (notes.Count == 0) return;

        _isOpen = true;
        _currentIndex = Mathf.Clamp(_currentIndex, 0, notes.Count - 1);
        notePanel.SetActive(true);
        ShowCurrent();

        PlayerController.InputLocked = true;
        attackAction.action.Disable();    // Deshabilita el ataque
        secondaryAction.action.Disable(); // Deshabilita la acción secundaria
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Close()
    {
        _isOpen = false;
        notePanel.SetActive(false);

        PlayerController.InputLocked = false;
        attackAction.action.Enable();    // Rehabilita el ataque
        secondaryAction.action.Enable(); // Rehabilita la acción secundaria
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Navigate(int direction)
    {
        List<string> notes = NoteInventory.Instance.notes;
        _currentIndex = (_currentIndex + direction + notes.Count) % notes.Count;
        ShowCurrent();
    }

    void ShowCurrent()
    {
        List<string> notes = NoteInventory.Instance.notes;
        noteText.text = notes[_currentIndex];

        if (pageCounter != null)
            pageCounter.text = $"{_currentIndex + 1} / {notes.Count}";
    }
}
