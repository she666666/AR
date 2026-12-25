using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("防止连点用的黑屏遮罩")]
    public Image fadeScreen;

    [Header("点击音效设置")]
    public AudioSource clickAudioSource; // 挂载音频源的组件
    public AudioClip clickSoundClip;     // 点击音效的音频文件

    private bool isClicking = false;

    void Start()
    {
        // 确保开始黑屏是透明的
        if (fadeScreen != null)
        {
            Color c = fadeScreen.color;
            c.a = 0f;
            fadeScreen.color = c;
        }
    }

    // 绑定到四个按钮的点击事件上
    public void OnMenuButtonClicked(string sceneName)
    {
        if (isClicking) return;
        // Stage11：旧“设置”按钮已改为AR；原序列化回调参数为空，点击后进入新版 Start。
        if (string.IsNullOrWhiteSpace(sceneName)) sceneName = "00_Start";
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning("[LegacyMenu] 无效或未加入Build Settings的场景，忽略跳转: '" + sceneName + "'");
            return;
        }
        isClicking = true;

        if (clickAudioSource != null && clickSoundClip != null)
        {
            clickAudioSource.PlayOneShot(clickSoundClip);
        }

        Debug.Log("准备跳转到: " + sceneName); // 看看这里打印的是什么
        StartCoroutine(LoadSceneSequence(sceneName));
    }

    private IEnumerator LoadSceneSequence(string sceneName)
    {
        // 3. 屏幕渐黑过渡
        float fadeDuration = 0.8f; // 让渐黑时间稍微长一点点，刚好够音效播完
        float timer = 0f;
        Color color = fadeScreen.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            fadeScreen.color = color;
            yield return null;
        }

        // 4. 异步加载目标场景
        Debug.Log("正在跳转到场景: " + sceneName);
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        if (operation == null)
        {
            isClicking = false;
            Debug.LogError("[LegacyMenu] 无法加载场景: " + sceneName);
            if (fadeScreen != null) { color.a = 0f; fadeScreen.color = color; }
            yield break;
        }
        operation.allowSceneActivation = true;
    }
}