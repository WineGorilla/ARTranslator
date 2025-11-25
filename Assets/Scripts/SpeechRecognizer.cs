using UnityEngine;
using UnityEngine.UI; // 用于 Dropdown
using System.Collections;
using System.IO;
using UnityEngine.Networking;
using JetBrains.Annotations;

public class SpeechRecognizer : MonoBehaviour
{
    [Header("AssemblyAI API Key")]
    public string apiKey = "b0ded627b036487cb8b68d9c04265a92";

    [Header("Language Settings")]
    public Dropdown languageDropdown; // 拖拽你的 Dropdown 进来
    private string selectedLanguage = "en"; // 默认英语

    private string uploadUrl = "https://api.assemblyai.com/v2/upload";
    private string transcriptUrl = "https://api.assemblyai.com/v2/transcript";

    [Header("Result UI")]
    public Text resultText;

    public GameObject translatorObj;
    private Translator translator;

    void Start()
    {
        translator = translatorObj.GetComponent<Translator>();

        if (languageDropdown != null)
        {
            languageDropdown.onValueChanged.AddListener(OnLanguageChanged);
            selectedLanguage = GetLanguageCode(languageDropdown.options[languageDropdown.value].text);
            Debug.Log("当前语言: " + selectedLanguage);
        }
    }

    // 当用户更改 Dropdown 选项时触发
    void OnLanguageChanged(int index)
    {
        string langName = languageDropdown.options[index].text;
        selectedLanguage = GetLanguageCode(langName);
        Debug.Log($"语言已切换为: {langName} ({selectedLanguage})");
    }

    // 💡 根据文字匹配语言代码
    private string GetLanguageCode(string name)
    {
        if (name.Contains("Chinese")) return "zh";
        if (name.Contains("English")) return "en";
        if (name.Contains("Japenese")) return "ja";
        if (name.Contains("korean")) return "ko";
        if (name.Contains("Spanish")) return "es";
        if (name.Contains("French")) return "fr";
        return "en"; // 默认
    }

    public IEnumerator TranscribeAudio(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError("文件不存在: " + filePath);
            yield break;
        }

        // 上传音频文件
        byte[] audioData = File.ReadAllBytes(filePath);
        UnityWebRequest uploadReq = new UnityWebRequest(uploadUrl, "POST");
        uploadReq.uploadHandler = new UploadHandlerRaw(audioData);
        uploadReq.downloadHandler = new DownloadHandlerBuffer();
        uploadReq.SetRequestHeader("Authorization", apiKey);
        uploadReq.SetRequestHeader("Content-Type", "application/octet-stream");

        Debug.Log("正在上传音频...");
        yield return uploadReq.SendWebRequest();

        if (uploadReq.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("上传失败: " + uploadReq.error);
            yield break;
        }

        string uploadResponse = uploadReq.downloadHandler.text;
        string audioUrl = JsonUtility.FromJson<AudioUploadResponse>(uploadResponse).upload_url;
        Debug.Log("上传成功，音频URL: " + audioUrl);

        // 请求转录
        string jsonBody = "{\"audio_url\": \"" + audioUrl + "\", \"language_code\": \"" + selectedLanguage + "\"}";
        UnityWebRequest transcribeReq = new UnityWebRequest(transcriptUrl, "POST");
        byte[] jsonData = System.Text.Encoding.UTF8.GetBytes(jsonBody);
        transcribeReq.uploadHandler = new UploadHandlerRaw(jsonData);
        transcribeReq.downloadHandler = new DownloadHandlerBuffer();
        transcribeReq.SetRequestHeader("Authorization", apiKey);
        transcribeReq.SetRequestHeader("Content-Type", "application/json");

        Debug.Log($"提交转录请求（语言: {selectedLanguage}）...");
        yield return transcribeReq.SendWebRequest();

        if (transcribeReq.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("转录请求失败: " + transcribeReq.error);
            yield break;
        }

        TranscriptResponse transcript = JsonUtility.FromJson<TranscriptResponse>(transcribeReq.downloadHandler.text);
        string transcriptId = transcript.id;
        Debug.Log("创建任务: " + transcriptId);

        // 轮询结果
        string status = "queued";
        while (status != "completed" && status != "error")
        {
            yield return new WaitForSeconds(3f);
            UnityWebRequest pollReq = UnityWebRequest.Get(transcriptUrl + "/" + transcriptId);
            pollReq.SetRequestHeader("Authorization", apiKey);
            yield return pollReq.SendWebRequest();

            if (pollReq.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("轮询失败: " + pollReq.error);
                yield break;
            }

            transcript = JsonUtility.FromJson<TranscriptResponse>(pollReq.downloadHandler.text);
            status = transcript.status;
            Debug.Log($"当前状态: {status}");
        }

        if (status == "completed")
        {
            Debug.Log("转录完成，结果如下：");
            Debug.Log(transcript.text);
            resultText.text = transcript.text;

            translator.SetInputText(transcript.text);
            translator.TranslateText();
            
        }
        else
        {
            Debug.LogError("转录失败");
        }
    }

    [System.Serializable]
    private class AudioUploadResponse { public string upload_url; }

    [System.Serializable]
    private class TranscriptResponse
    {
        public string id;
        public string status;
        public string text;
    }
}

