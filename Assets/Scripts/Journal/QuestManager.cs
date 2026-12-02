using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [Header("Quest Progression")]
    [SerializeField] private QuestData activeQuest;
    [SerializeField] private List<QuestData> questSequence = new();
    public QuestData ActiveQuest => activeQuest;

    // Event used by the journal
    public event Action OnQuestUpdated;

    // Systems can subscribe to these
    public event Action<QuestData> OnQuestStarted;
    public event Action<QuestData> OnQuestCompleted;
    public event Action OnAllQuestsCompleted;

    private InventoryManager inventory;
    private int currentQuestIndex = -1;
    private bool advancing;
    private bool finished;

    // Runtime progress stored here, means I don't have to modify the original ScriptableObject
    private readonly Dictionary<string, int> actionProgress = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        inventory = InventoryManager.Instance;

        if (inventory == null)
        {
            Debug.LogError("QuestManager: InventoryManager missing!");
            return;
        }

        inventory.OnInventoryChanged += HandleInventoryChanged;

        // Start with first quest in sequence
        if (questSequence.Count > 0 )
        {
            ActivateQuest(0);
        }
        else
        {
            // Allows standalone quest assets to work
            OnQuestUpdated?.Invoke();
            CheckQuestProgress();
        }
    }

    private void OnDestroy()
    {
        if (inventory != null) { inventory.OnInventoryChanged -= HandleInventoryChanged; }
        if (Instance == this) { Instance = null; }
    }

    private void HandleInventoryChanged()
    {
        OnQuestUpdated?.Invoke();
        CheckQuestProgress();
    }

    private void ActivateQuest(int index)
    {
        if (index < 0 || index >= questSequence.Count) { return; }
        currentQuestIndex = index;
        activeQuest = questSequence[index];

        // Actions from previous quests shouldn't complete objectives in this quest.
        actionProgress.Clear();

        Debug.Log("Quest started: " + activeQuest.questTitle);
        OnQuestStarted?.Invoke(activeQuest);
        OnQuestUpdated?.Invoke();

        CheckQuestProgress();
    }

    // Used by interactions, triggers and minigames. Reports successful completion of objective
    // Check whether an interaction belongs to the current quest.
    public bool CanReport(string id)
    {
        if (finished || activeQuest == null || string.IsNullOrEmpty(id)) return false;
        foreach (var objective in activeQuest.objectives)
            if (objective.objectiveID == id && objective.objectiveType != ObjectiveType.Collect && !IsObjectiveComplete(objective)) return true;
        return false;
    }

    public void ReportProgress(string objectiveID, int amount = 1)
    {
        if (activeQuest == null || finished || advancing) {  return; }
        if (string.IsNullOrEmpty(objectiveID) || amount <= 0) { return; }

        foreach (QuestObjective objective in activeQuest.objectives)
        {
            if (objective.objectiveID != objectiveID) { continue; }

            // Collection objectives are handled by inventory
            if (objective.objectiveType == ObjectiveType.Collect) { continue; }

            int required = Mathf.Max(1, objective.requiredAmont);

            actionProgress.TryGetValue(objectiveID, out int progress);
            if (progress >= required) { return; }

            actionProgress[objectiveID] = Mathf.Min(progress + amount, required);
            Debug.Log("Objective updated: " + objective.description);

            OnQuestUpdated?.Invoke();
            CheckQuestProgress();

            return;
        }
    }

    public int GetProgress(QuestObjective objective)
    {
        if (objective == null) { return 0; }
        int required = Mathf.Max(1, objective.requiredAmont);

        if (objective.objectiveType == ObjectiveType.Collect)
        {
            if (inventory == null || objective.requiredItem == null) { return 0; }

            return Mathf.Min(inventory.GetItemQuantity(objective.requiredItem), required);
        }

        if (string.IsNullOrEmpty(objective.objectiveID)) { return 0; }

        actionProgress.TryGetValue(objective.objectiveID, out int progress);

        return Mathf.Min(progress, required);
    }

    public bool IsObjectiveComplete(QuestObjective objective)
    {
        if (objective == null) { return false; }
        return GetProgress(objective) >= Mathf.Max(1, objective.requiredAmont);
    }

    public bool IsQuestComplete()
    {
        if (activeQuest == null || ActiveQuest.objectives.Count == 0) { return false; }

        foreach (QuestObjective objective in ActiveQuest.objectives)
        {
            if (!IsObjectiveComplete(objective)) { return false; }
        }

        return true;
    }

    private void CheckQuestProgress()
    {
        if (advancing || finished) { return; }

        advancing = true;

        // Loop also handles quest whose collection has been satisifed
        while (IsQuestComplete())
        { 
            QuestData completedQuest = activeQuest;
            Debug.Log("Quest Completed: " + completedQuest.questTitle);
            OnQuestCompleted?.Invoke(completedQuest);

            int nextIndex = currentQuestIndex + 1;

            if (nextIndex >= questSequence.Count)
            {
                finished = true;
                OnAllQuestsCompleted?.Invoke();
                OnQuestUpdated?.Invoke();

                break;
            }

            ActivateQuest(nextIndex);
        }
        advancing = false;
    }
}
