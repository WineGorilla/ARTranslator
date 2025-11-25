using UnityEngine;
using UnityEngine.UI;

public class ExpandHistoryButton : MonoBehaviour
{
    public GameObject historyPanel;   // 指向 HistoryPanel
    public Text buttonText;           // 按钮的文字

    private bool isExpanded = false;

    void Start()
    {
        // 初始隐藏
        historyPanel.SetActive(false);
        UpdateText();
    }

    public void Toggle()
    {
        isExpanded = !isExpanded;

        // 显示或隐藏 HistoryPanel
        historyPanel.SetActive(isExpanded);

        UpdateText();
    }

    void UpdateText()
    {
        if (buttonText != null)
            buttonText.text = isExpanded ? "<" : ">";
    }
}

