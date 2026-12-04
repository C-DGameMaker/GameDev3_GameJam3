using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager questInstance { get; private set; }
    public QuestObject[] allQuests;

    public Dictionary<string, ActiveQuest> activeQuests = new();
    public List<string> completedQuestName = new();


    public void Awake()
    {
        if (questInstance != null) Destroy(this.gameObject);

        questInstance = this;

        if(allQuests == null)
        {
            Debug.Log("No Quests");
        }
    }

    public bool CanAcceptQuest(QuestObject quest)
    {
        if (activeQuests.ContainsKey(quest.questName)) return false;
        if (completedQuestName.Contains(quest.questName)) return false;

        foreach (string completedQuestName in quest.requiredCompletedQuests)
        {
            if (!this.completedQuestName.Contains(completedQuestName)) return false;
        }
        return true;
    }

    public void AcceptQuest(QuestObject quest)
    {
        if (!CanAcceptQuest(quest)) return;

        ActiveQuest accepetedQuest = new ActiveQuest(quest);
        activeQuests[quest.questName] = accepetedQuest;
        GameManager.Instance.questUIDisplay.DisplayQuest(accepetedQuest);
        Debug.Log("AcceptedQuest");
    }

    public void ReportProgress(QuestObjectiveType type, string targetName, int amount = 1)
    {
        List<ActiveQuest> questsToComplete = new List<ActiveQuest>();
        foreach (var curentQuests in activeQuests)
        {
            ActiveQuest quest = curentQuests.Value;
            foreach (var objective in quest.objectives)
            {
                if (objective.isComplete) continue;
                if (objective.questObjective.type != type) continue;
                if (objective.questObjective.targetName != targetName) continue;

                objective.currentAmount = Mathf.Min(objective.currentAmount + amount, objective.questObjective.requiredAmount);
                
            }

            if (quest.AllObjectivesComplete && !quest.completed) questsToComplete.Add(quest);
            

        }

        foreach (ActiveQuest quest in questsToComplete)
        {
            CompleteQuest(quest);
        }
    }

    private void CompleteQuest(ActiveQuest quest)
    {
        quest.completed = true;
        activeQuests.Remove(quest.activeQuest.questName);
        completedQuestName.Add(quest.activeQuest.questName);
        GameManager.Instance.questUIDisplay.UnDisplayQuest();

        if(quest.activeQuest.reward.type == QuestRewardType.gold)
        {
            PlayerController.movementController.gold += quest.activeQuest.reward.amount;
            GameManager.Instance.UIManager.UpdateGoldText();
        }
        else
        {
            Debug.Log("Quest Completed");
        }
        Debug.Log("CompletedQuest");
    }
}

public class ActiveQuest
{
    public QuestObject activeQuest;
    public List<ActiveObjective> objectives = new();
    public bool completed;

    public bool AllObjectivesComplete => objectives.All(o => o.isComplete);

    public ActiveQuest(QuestObject quest)
    {
        activeQuest = quest;
        foreach(var objDef in quest.objectives)
        {
            objectives.Add(new ActiveObjective(objDef));
        }
    }

}

public class ActiveObjective
{
    public QuestObjective questObjective;
    public int currentAmount;
    public bool isComplete => currentAmount >= questObjective.requiredAmount;

    public ActiveObjective(QuestObjective def)
    {
        questObjective = def;
    }
}

