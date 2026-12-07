using TMPro;
using UnityEngine;
/// <summary>
/// Done by: Charlie Dobson
/// Display the current quest
/// </summary>
public class QuestUIDisplay : MonoBehaviour
{
    public TextMeshProUGUI questTitle;
    public TextMeshProUGUI questDescription;
    public void DisplayQuest(ActiveQuest quest) //Displays the quest title and Description
    {
        questTitle.text = quest.activeQuest.questName;
        questDescription.text = quest.activeQuest.questDescription;
    }

    public void UnDisplayQuest() //Undisplays the quests title and description
    {
        questTitle.text = "";
        questDescription.text = "";
    }
}
