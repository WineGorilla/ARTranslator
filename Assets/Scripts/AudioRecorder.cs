using UnityEngine;
using System.IO;
using System;

public class AudioRecorder : MonoBehaviour
{
    public int sampleRate = 16000;
    public int recordDuration = 5; // 录音时长
    private AudioClip recording;
    private string micDevice;
    private string filePath;

    private SpeechRecognizer uploader; // 引用上传脚本

    void Start()
    {
        //自动查找同一物体上的上传脚本
        uploader = GetComponent<SpeechRecognizer>();
        filePath = Path.Combine(Application.persistentDataPath, "record.wav");
    }

    // 点击按钮：开始录音
    public void StartRecording()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("未检测到麦克风");
            return;
        }

        micDevice = Microphone.devices[0];
        Debug.Log($"启动麦克风: {micDevice}");

        recording = Microphone.Start(micDevice, false, recordDuration, sampleRate);
        Debug.Log("开始录音...");
    }

    // 停止录音并上传
    public void StopRecording()
    {
        if (recording == null)
        {
            Debug.LogWarning("没有录音在进行");
            return;
        }

        Microphone.End(micDevice);
        Debug.Log("录音结束");

        SaveWav(filePath, recording);
        Debug.Log($"保存录音到: {filePath}");

        // 自动上传
        if (uploader != null)
        {
            Debug.Log("正在上传识别...");
            uploader.StartCoroutine(uploader.TranscribeAudio(filePath));
        }
        else
        {
            Debug.LogWarning("未找到 UploadToAssemblyAI 组件，无法上传");
        }
    }

    // 保存为 WAV 文件
    private void SaveWav(string filePath, AudioClip clip)
    {
        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        byte[] wavData = ConvertToWav(samples, clip.channels, clip.frequency);
        File.WriteAllBytes(filePath, wavData);
    }

    private byte[] ConvertToWav(float[] samples, int channels, int sampleRate)
    {
        MemoryStream stream = new MemoryStream();
        BinaryWriter writer = new BinaryWriter(stream);

        int sampleCount = samples.Length;
        int byteRate = sampleRate * channels * 2;

        // 写 WAV 文件头
        writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + sampleCount * 2);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1); // PCM
        writer.Write((short)channels);
        writer.Write(sampleRate);
        writer.Write(byteRate);
        writer.Write((short)(channels * 2));
        writer.Write((short)16);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        writer.Write(sampleCount * 2);

        foreach (float s in samples)
        {
            short val = (short)(Mathf.Clamp(s, -1f, 1f) * short.MaxValue);
            writer.Write(val);
        }

        writer.Flush();
        return stream.ToArray();
    }
}
