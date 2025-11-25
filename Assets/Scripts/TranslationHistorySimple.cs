using UnityEngine;
using UnityEngine.UI;
using System.Text;

public class TranslationHistorySimple : MonoBehaviour
{
    public static TranslationHistorySimple Instance;

    public Text historyText;   // 绑定 ScrollView 子节点里的 HistoryText
    private StringBuilder sb = new StringBuilder();

    void Awake()
    {
        Instance = this;
        
    }

    /// <summary>
    /// 添加新的翻译记录
    /// </summary>
    public void AddRecord(string fromLang, string toLang, string source, string translated)
    {
        // sb.AppendLine($"【{fromLang} → {toLang}】");
        sb.AppendLine(source);
        sb.AppendLine(translated);
        sb.AppendLine();  // 空行

        historyText.text = sb.ToString();

    }
}

