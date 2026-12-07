using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Done by: Charlie Dobson
/// Have quest objects to quickly make quests. 
/// </summary>
/// 

// Creates an asset menu so you can find the quest scriptable object
[CreateAssetMenu(fileName = "Quest Data", menuName = "Quest")]
public class QuestObject : ScriptableObject
{
    // All Variables related to the quest, which can be accessed in the inspector window. 
    public string questName;
    [TextArea(3, 6)]
    public string questDescription;

    public List<QuestObjective> objectives = new List<QuestObjective>();
    public QuestReward reward;

    [Header("Prerequisites")]
    public List<string> requiredCompletedQuests;

}

// Quest objective to work towards to complete the quest
[System.Serializable]
public class QuestObjective
{
    public string objectiveName;
    public string objectiveDescription;
    public QuestObjectiveType type;
    public string targetName;
    public int requiredAmount;
}

// Quest rewards for completing the quest

[System.Serializable]
public class QuestReward
{
    public string rewardName;
    public string rewardDescription;
    public QuestRewardType type;
    public int amount;
}

// Objective types so you have something when doing the quest. 
public enum QuestObjectiveType
{
    Collect,
    Talk,
    Interact,
    Attack
}

// Reward types for completeing the quest
public enum QuestRewardType
{
    item,
    gold
}


