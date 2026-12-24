using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class MainSceneController : MonoBehaviour
{
    [Header("3D 门轴引用 (挂空物体)")]
    public Transform doorLeftPivot;
    public Transform doorRightPivot;

    [Header("相机与 UI 引用")]
    public Transform mainCamera;
    public Image fadeScreen;          // 黑屏遮罩
    public GameObject titleText;      // “戏影”文字对象

    [Header("视频与音频引用")]
    public VideoPlayer videoPlayer;   // 视频播放器
    public GameObject videoScreenObj; // 播放视频的 RawImage 对象
    public AudioSource videoAudioSource; // 独立音频源

    [Header("动画与场景参数")]
    public float openDuration = 3.0f;     // 开门耗时
    public float openAngle = 105f;        // 开门角度
    public float cameraPushDistance = 2.0f; // 相机推进距离
    public string nextSceneName = "01_Menu"; // 下一个场景名

    private bool isTransitioning = false;

    void Start()
    {
        // 初始化：隐藏文字、视频画面，确保黑屏透明
        if (titleText != null) titleText.SetActive(false);
        if (videoScreenObj != null) videoScreenObj.SetActive(false);

        if (fadeScreen != null)
        {
            Color color = fadeScreen.color;
            color.a = 0f;
            fadeScreen.color = color;
        }

        // 防御性设置：强制关闭 VideoPlayer 的自带音频，防止与独立 AudioSource 冲突
        if (videoPlayer != null)
        {
            videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
        }
    }

    // 绑定到全屏 Button 的点击事件
    public void OnScreenClicked()
    {
        if (isTransitioning) return;
        StartCoroutine(OpenDoorSequence());
    }

    private IEnumerator OpenDoorSequence()
    {
        isTransitioning = true;

        // ================= 1. 开门与相机推进 =================
        Quaternion leftStartRot = doorLeftPivot.localRotation;
        Quaternion rightStartRot = doorRightPivot.localRotation;
        Vector3 camStartPos = mainCamera.position;

        Quaternion leftEndRot = leftStartRot * Quaternion.Euler(0, openAngle, 0);
        Quaternion rightEndRot = rightStartRot * Quaternion.Euler(0, -openAngle, 0);
        Vector3 camEndPos = camStartPos + mainCamera.forward * cameraPushDistance;

        float timer = 0f;
        while (timer < openDuration)
        {
            timer += Time.deltaTime;
            float t = timer / openDuration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            doorLeftPivot.localRotation = Quaternion.Slerp(leftStartRot, leftEndRot, smoothT);
            doorRightPivot.localRotation = Quaternion.Slerp(rightStartRot, rightEndRot, smoothT);
            mainCamera.position = Vector3.Lerp(camStartPos, camEndPos, smoothT);
            yield return null;
        }

        // ================= 2. 显示“戏影”并停留 2 秒 =================
        if (titleText != null) titleText.SetActive(true);
        yield return new WaitForSeconds(2.0f);
        if (titleText != null) titleText.SetActive(false);

        // ================= 3. 屏幕渐渐变黑 =================
        yield return StartCoroutine(FadeToBlack(0.5f));

        // ================= 4. 隐藏门模型与背景 =================
        // 在黑屏状态下隐藏，玩家视觉上不会有突兀感
        doorLeftPivot.gameObject.SetActive(false);
        doorRightPivot.gameObject.SetActive(false);

        // ================= 5. 准备并播放视频与音频 =================
        if (videoScreenObj != null) videoScreenObj.SetActive(true);

        videoPlayer.Stop();
        videoPlayer.Prepare();

        // 等待视频准备完成
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }

        // 屏幕从黑变透明，露出视频第一帧
        Color color = fadeScreen.color;
        color.a = 0f;
        fadeScreen.color = color;

        // 播放视频与独立音频
        videoPlayer.Play();

        if (videoAudioSource != null && videoAudioSource.clip != null)
        {
            videoAudioSource.Play();
        }
        else
        {
            Debug.LogWarning("未检测到音频或音频文件为空，请检查 Inspector！");
        }

        // ================= 6. 等待视频和音频全部播完 =================
        // 只要其中有一个还在播，就继续等待
        while (videoPlayer.isPlaying || (videoAudioSource != null && videoAudioSource.isPlaying))
        {
            yield return null;
        }

        // 确保停止音频（防止拖尾）
        if (videoAudioSource != null) videoAudioSource.Stop();

        // ================= 7. 播放完毕，再次黑屏 =================
        yield return StartCoroutine(FadeToBlack(1.0f));

        if (videoScreenObj != null) videoScreenObj.SetActive(false);

        // ================= 8. 跳转场景 =================
        SceneManager.LoadScene(nextSceneName);
    }

    // 辅助协程：屏幕渐黑
    private IEnumerator FadeToBlack(float duration)
    {
        float timer = 0f;
        Color color = fadeScreen.color;

        // 确保从当前透明度开始（如果是全透明就是0）
        float startAlpha = color.a;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, 1f, timer / duration);
            fadeScreen.color = color;
            yield return null;
        }
        color.a = 1f; // 确保最终纯黑
        fadeScreen.color = color;
    }
}