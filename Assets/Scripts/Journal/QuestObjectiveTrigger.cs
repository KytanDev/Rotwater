using UnityEngine;

[RequireComponent(typeof(Collider))]
public class QuestObjectiveTrigger : MonoBehaviour
{
    [SerializeField] private string objectiveID;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) { return; }

        CompleteObjective();
    }

    // Can also be called with UnityEvents
    public void CompleteObjective()
    {
        if (QuestManager.Instance == null) { return; }
        QuestManager.Instance.ReportProgress(objectiveID);
    }

}