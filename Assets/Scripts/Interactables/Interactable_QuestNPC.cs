using TMPro;
using UnityEngine;
/// <summary>
/// Done by Charlie Dobson
/// Dialogue based interactable for quest
/// </summary>
public class Interactable_QuestNPC : MonoBehaviour, IInteractable
{
    private string[] sentences;

    public string[] preQuestDialogue;
    public string[] duringQuestDialogue;
    public string[] finishQuestDialogue;
    public string[] postQuestDialogue;
    public QuestObject quest;
    public TextMeshProUGUI promptText;

    public void ShowPrompt() //Show propmpt
    {
        promptText.text = "E";
    }
    public void HidePrompt() //Hide prompt
    {
        promptText.text = "";
    }
    public void Interact() //For interacting with a person
    {
        CheckQuestStatus();
        Debug.Log(sentences);
        if (GameManager.Instance.dialogueManager.inDialogue == true)
        {
            GameManager.Instance.dialogueManager.DisplayNextString();
        }
        else
        {
            GameManager.Instance.dialogueManager.StartDialogue(sentences);
        }
    }

    public void CheckQuestStatus() //Checks the current status of the quest and then updates the sentences accordingly
    {
        if (QuestManager.questInstance.completedQuestName.Contains(quest.questName))
        {
            sentences = postQuestDialogue;
            return;
        }

        if (!QuestManager.questInstance.activeQuests.ContainsKey(quest.questName))
        {
            sentences = preQuestDialogue;
            QuestManager.questInstance.AcceptQuest(quest);
            return;
        }

        foreach (string s in Inventory.playerInventory.itemGotten)
        {
            foreach (var obv in quest.objectives)
            {
                if (s == obv.targetName)
                {
                    QuestManager.questInstance.ReportProgress(QuestObjectiveType.Collect, s);

                    if (QuestManager.questInstance.completedQuestName.Contains(quest.questName))
                    {
                        sentences = finishQuestDialogue;
                    }
                    else
                    {
                        sentences = duringQuestDialogue;
                    }

                    return;
                }
            }
        }

        sentences = duringQuestDialogue;
    }
}
