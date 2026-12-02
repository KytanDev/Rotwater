using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class StoryEnding : MonoBehaviour
{
    [System.Serializable] public class Beat { public float delay; public UnityEvent action; }
    [SerializeField] private Beat[] beats;
    [SerializeField] private GameObject credits;
    [SerializeField] private PlayerInput input;
    private bool running;
    public void Begin() { if (!running) { running = true; StartCoroutine(Play()); } }
    private IEnumerator Play()
    {
        foreach (var beat in beats) { yield return new WaitForSeconds(beat.delay); beat.action?.Invoke(); }
        if (input != null) input.DeactivateInput();
        if (credits != null) credits.SetActive(true);
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
    }
}
