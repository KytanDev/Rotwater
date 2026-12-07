using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private string dialogueID;
    [SerializeField] private bool triggerOnce = true;

    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (triggerOnce && triggered)
            return;

        if (DialogueManager.Instance == null)
            return;

        DialogueManager.Instance.PlayDialogue(dialogueID);

        triggered = true;
    }
}