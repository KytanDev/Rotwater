using UnityEngine;
using System;
using UnityEngine.InputSystem;

public enum EquipmentType
{
    None,
    FishingRod,
    Radio,
    Crowbar,
    HuntingKnife
}

[Serializable]
public class EquipmentSlot
{
    public EquipmentType equipmentType;
    public ItemData itemData;
    public GameObject heldObject;
}

public class EquipmentManager : MonoBehaviour
{
    [Header("Equipment")]
    [SerializeField] private EquipmentSlot[] equipmentSlots;

    [Header("References")]
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private FishingController fishingController;
    [SerializeField] private CrowbarMinigame crowbarMinigame;
    [SerializeField] private PlayerInput playerInput;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] audioClips;

    private EquipmentSlot equippedSlot;

    public EquipmentType CurrentEquipment => equippedSlot != null ? equippedSlot.equipmentType : EquipmentType.None;

    public event Action<EquipmentType> OnEquipmentChanged;

    private void Start()
    {
        // Equipment is hidden until equipped
        foreach (EquipmentSlot slot in equipmentSlots)
        {
            if (slot.heldObject != null) { slot.heldObject.SetActive(false);}
        }
    }

    public bool IsEquipped(EquipmentType type)
    {
        return CurrentEquipment == type;
    }

    public bool CanSwitchEquipment()
    {
        // Prevent if switching if in another action map, eg fishing
        if (playerInput.currentActionMap.name != "Player") { return false; }
        if (playerInteraction.IsInspecting) { return false; }
        if (fishingController.IsFishing) { return false; }
        if (crowbarMinigame != null && crowbarMinigame.IsActive) { return false; }

        return true;
    }

    public void Equip(EquipmentType type)
    {
        if (!CanSwitchEquipment()) { return; }

        // Pressing the same key puts it away
        if (CurrentEquipment == type)
        {
            Unequip();
            return;
        }

        foreach (EquipmentSlot slot in equipmentSlots)
        {
            if (slot.equipmentType != type) 
            { 

                continue; 
            }

            if (audioSource != null && audioClips.Length > 0)
            {
                int index = 0;
                audioSource.PlayOneShot(audioClips[index]);
            }

            // Equipment has to be owned before we can use it
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasItem(slot.itemData))
            {
                Debug.Log("Equipment not collected: " + type);
                return;
            }

            Unequip();

            equippedSlot = slot;
            if (slot.heldObject != null) { slot.heldObject.SetActive(true); }

            OnEquipmentChanged?.Invoke(type);
            Debug.Log("Equipped: " + type);
            return;
        }
    }

    public void Unequip()
    {
        if (equippedSlot == null) { return; }

        // Stop radio tuning before hiding the model
        playerInteraction.StopPortableRadio();
        if (equippedSlot.heldObject != null) { equippedSlot.heldObject.SetActive(false); }

        equippedSlot = null;
        OnEquipmentChanged?.Invoke(EquipmentType.None);
    }

    public GameObject GetHeldObject()
    {
        return equippedSlot?.heldObject;
    }

    // Input system callbacks
    public void OnEquipRod(InputValue value)
    {
        if (value.isPressed) { Equip(EquipmentType.FishingRod); }
    }

    public void OnEquipRadio(InputValue value)
    {
        if (value.isPressed) { Equip(EquipmentType.Radio); }
    }

    public void OnEquipCrowbar(InputValue value)
    {
        if (value.isPressed) { Equip(EquipmentType.Crowbar); }
    }

    public void OnEquipKnife(InputValue value)
    {
        if (value.isPressed) { Equip(EquipmentType.HuntingKnife); }
    }
}
