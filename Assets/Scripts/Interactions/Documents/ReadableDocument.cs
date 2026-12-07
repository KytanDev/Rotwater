using Unity.VisualScripting;
using UnityEngine;

public class ReadableDocument : MonoBehaviour
{
    [Header("Audio Play")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] audioClips;

    [Header("Document Content")]
    [SerializeField] private string documentTitle;

    [TextArea(10, 10)]
    [SerializeField] private string documentBody;

    [Header("Quest Integration")]
    [SerializeField] private string objectiveID;
    [SerializeField] private string dialogueID;

    private bool hasRead;

    public void Read()
    {
        if (DocumentUI.Instance == null) { return; }

        DocumentUI.Instance.Open(documentTitle, documentBody);

        if (audioSource != null && audioClips.Length > 0)
        {
            int index = Random.Range(0, audioClips.Length);
            audioSource.PlayOneShot(audioClips[index]);
        }

        if (!hasRead)
        {
            hasRead = true;
            if (!string.IsNullOrEmpty(dialogueID)) { DialogueManager.Instance?.PlayDialogue(dialogueID); }
            if (!string.IsNullOrEmpty(objectiveID))
            {
                QuestManager.Instance?.ReportProgress(objectiveID, 1);
            }

        }
    }
}
