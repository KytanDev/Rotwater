using UnityEngine;
using System;
using System.Collections.Generic;

// Determines how an objective receives progress
public enum ObjectiveType
{ 
    Collect,
    Interact,
    Reach, 
    CompleteActivity
}

[CreateAssetMenu(fileName = "NewQuest", menuName = "Rotwater/Quest")]
public class QuestData : ScriptableObject
{
    public string questID;
    public string questTitle;

    [TextArea(3, 6)]
    public string description;

    public List<QuestObjective> objectives = new();
}

[Serializable]
public class QuestObjective
{
    public string objectiveID;
    public string description;

    public ObjectiveType objectiveType = ObjectiveType.Collect;

    // Required for collection objectives
    public ItemData requiredItem;

    [Min(1)]
    public int requiredAmont = 1;
}

