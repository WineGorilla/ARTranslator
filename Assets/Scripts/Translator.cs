using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System.Security.Cryptography;
using SimpleJSON;   // 用于解析 JSON

public class Translator : MonoBehaviour
{
    public Dropdown sourceDropdown;
    public Dropdown targetDropdown;

    private string inputText;
    public Text outputText;

    private string sourceLang = "auto";
    private string targetLang = "en";

    // 百度翻译 APP ID + KEY
    private string appid = "20251121002502544";
    private string key   = "lCi5tO2jJXeJb3C0Myqn";

    public void SetInputText(string text)
    {
        inputText = text;
    }

    public void TranslateText()
    {
        if (string.IsNullOrEmpty(inputText))
        {
            SetOutput("请输入翻译内容");
            return;
        }

        sourceLang = GetLanguageCode(sourceDropdown.options[sourceDropdown.value].text);
        targetLang = GetLanguageCode(targetDropdown.options[targetDropdown.value].text);

        StartCoroutine(BaiduTranslate(inputText, sourceLang, targetLang));
    }

    private IEnumerator BaiduTranslate(string text, string from, string to)
    {
        SetOutput("Loading...");

        string salt = Random.Range(10000, 99999).ToString();
        string sign = GetMD5(appid + text + salt + key);

        string url =
            "https://fanyi-api.baidu.com/api/trans/vip/translate" +
            $"?q={UnityWebRequest.EscapeURL(text)}" +
            $"&from={from}&to={to}&appid={appid}&salt={salt}&sign={sign}";

        UnityWebRequest req = UnityWebRequest.Get(url);
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            SetOutput("翻译失败: " + req.error);
            yield break;
        }

        string raw = req.downloadHandler.text;
        Debug.Log("百度返回：" + raw);

        string parsed = ParseBaiduResult(raw);
        SetOutput(parsed);
        TranslationHistorySimple.Instance.AddRecord(from, to, text, parsed);
    }

    private string ParseBaiduResult(string raw)
    {
        var json = JSON.Parse(raw);

        // 处理错误
        if (json["error_code"] != null)
        {
            return "翻译错误：" + json["error_msg"];
        }

        // 解析多个句子
        StringBuilder sb = new StringBuilder();
        foreach (var item in json["trans_result"])
        {
            sb.AppendLine(item.Value["dst"]);
        }

        return sb.ToString().Trim();
    }

    private string GetMD5(string s)
    {
        MD5 md5 = MD5.Create();
        byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(s));

        StringBuilder sb = new StringBuilder();
        foreach (byte b in bytes)
            sb.Append(b.ToString("x2"));

        return sb.ToString();
    }

    private void SetOutput(string text)
    {
        if (outputText != null)
            outputText.text = text;
    }

    private string GetLanguageCode(string name)
    {
        if (name.Contains("Chinese")) return "zh";
        if (name.Contains("English")) return "en";
        if (name.Contains("Japanese")) return "jp";
        if (name.Contains("Korean")) return "kor";
        if (name.Contains("French")) return "fra";
        if (name.Contains("Spanish")) return "spa";
        return "auto";
    }


}
