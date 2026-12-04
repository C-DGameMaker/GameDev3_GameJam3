using TMPro;
using UnityEngine;

public class QuestUIDisplay : MonoBehaviour
{
    public TextMeshProUGUI questTitle;
    public TextMeshProUGUI questDescription;
    public void DisplayQuest(ActiveQuest quest)
    {
        questTitle.text = quest.activeQuest.questName;
        questDescription.text = quest.activeQuest.questDescription;
    }

    public void UnDisplayQuest()
    {
        questTitle.text = "";
        questDescription.text = "";
    }
}
