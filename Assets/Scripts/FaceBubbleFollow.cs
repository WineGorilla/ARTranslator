using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FaceBubbleFollow : MonoBehaviour
{
    public ARFaceManager faceManager;
    public Transform bubbleUI; // 聊天气泡（RectTransform）
    public Vector3 offset = new Vector3(0, 0.15f, 0);

    private ARFace targetFace;

    void OnEnable()
    {
        faceManager.facesChanged += OnFacesChanged;
    }

    void OnDisable()
    {
        faceManager.facesChanged -= OnFacesChanged;
    }

    void OnFacesChanged(ARFacesChangedEventArgs args)
    {
        // 新增
        if (targetFace == null && args.added.Count > 0)
        {
            targetFace = args.added[0];
        }

        // 移除
        if (args.removed.Count > 0 && args.removed.Contains(targetFace))
        {
            targetFace = null;
        }
    }

    void LateUpdate()
    {
        if (targetFace == null) return;

        // 跟随人脸
        transform.position = targetFace.transform.position + offset;

        // 朝向摄像机
        //transform.LookAt(Camera.main.transform);
    }
}
