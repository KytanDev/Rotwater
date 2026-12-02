using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private PlayerInput input;

    public float Health { get; private set; }
    
    private void Awake()
    {
        Health = maxHealth;
    }

    public void Damage(float amount)
    {
        if (Health <= 0) { return; }
        Health = Mathf.Max(0, Health - amount);
        if (Health > 0) { return; }
        if (input != null) { input.DeactivateInput(); }
        if (deathPanel != null) { deathPanel.SetActive(true); }
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
    }

    public void Restart()
    {
        var inventory = InventoryManager.Instance;
        if (inventory != null) { Destroy(inventory.gameObject); }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}