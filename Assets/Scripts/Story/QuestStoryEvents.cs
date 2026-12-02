using System;
using UnityEngine;
using UnityEngine.Events;

public class QuestStoryEvents : MonoBehaviour
{
    [Serializable] public class Entry { public string questID; public UnityEvent onStarted; public UnityEvent onCompleted; }
    [SerializeField] private Entry[] entries;
    private QuestManager quests;
    private string lastStarted;
    private void Start()
    {
        quests = QuestManager.Instance;
        if (quests == null) return;
        quests.OnQuestStarted += Started;
        quests.OnQuestCompleted += Completed;
        if (quests.ActiveQuest != null) Started(quests.ActiveQuest);
    }
    private void Started(QuestData quest)
    {
        if (lastStarted == quest.questID) return;
        lastStarted = quest.questID;
        foreach (var entry in entries) if (entry.questID == quest.questID) entry.onStarted?.Invoke();
    }
    private void Completed(QuestData quest)
    {
        foreach (var entry in entries) if (entry.questID == quest.questID) entry.onCompleted?.Invoke();
    }
    private void OnDestroy()
    {
        if (quests == null) return;
        quests.OnQuestStarted -= Started;
        quests.OnQuestCompleted -= Completed;
    }
}
