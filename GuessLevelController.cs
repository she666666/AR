using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GuessLevelController : MonoBehaviour
{
    [Header("UI 面板引用")]
    public GameObject levelSelectPanel; // 关卡选择面板
    public GameObject contentPanel;     // 关卡内容面板 (父级)

    [Header("普通关卡内容设置")]
    public Sprite[] levelSprites;       // 普通关卡的图片 (按顺序放入)
    public Image levelContentImage;     // 用于显示普通关卡图片的 Image 组件

    [Header("拼图关卡专属设置")]
    public GameObject jigsawGameObject; // 挂载了 JigsawManager 的拼图游戏总控制器物体
    public int jigsawLevelIndex = 0;    // 指定哪一关是拼图关（0 代表第 1 关，1 代表第 2 关，以此类推）

    [Header("九关独立拼图（每关必须9片；索引0=第一关，索引1-8=新增的8张皮影）")]
    public JigsawLevelData[] jigsawLevels;

    [Header("音效设置")]
    public AudioSource clickAudioSource;
    public AudioClip clickSoundClip;

    private int currentLevelIndex = 0; // 记录当前是第几关 (0-7)

    void Start()
    {
        // 确保初始状态正确
        levelSelectPanel.SetActive(true);
        contentPanel.SetActive(false);
        if (jigsawGameObject != null) jigsawGameObject.SetActive(false);
    }

    // 播放点击音效的辅助方法
    private void PlayClickSound()
    {
        if (clickAudioSource != null && clickSoundClip != null)
        {
            clickAudioSource.PlayOneShot(clickSoundClip);
        }
    }

    // 绑定到 8 个关卡按钮上
    // 注意：通过 Inspector 绑定按钮时，输入对应的索引值：0 到 7
    public void OpenLevel(int levelIndex)
    {
        PlayClickSound();

        // 记录当前关卡索引
        currentLevelIndex = levelIndex;

        levelSelectPanel.SetActive(false);
        contentPanel.SetActive(true);

        // 不管进哪一关，先把普通图片藏起来（防止跨关卡残留）
        if (levelContentImage != null) levelContentImage.gameObject.SetActive(false);

        // 判断是不是拼图关：优先使用每关独立九片数据；若未配置则回退旧版单关逻辑。
        JigsawLevelData jigsaw = (jigsawLevels != null && levelIndex >= 0 && levelIndex < jigsawLevels.Length) ? jigsawLevels[levelIndex] : null;
        bool hasLevelJigsaw = jigsawGameObject != null && jigsaw != null && jigsaw.pieces != null && jigsaw.pieces.Length == 9;
        if (jigsawGameObject != null && (hasLevelJigsaw || levelIndex == jigsawLevelIndex))
        {
            jigsawGameObject.SetActive(true);
            if (hasLevelJigsaw) JigsawManager.Instance.StartLevel(jigsaw.pieces, jigsaw.resultSprite);
            else JigsawManager.Instance.StartLevel();
        }
        else
        {
            // --- 进入普通内容关卡 ---
            if (jigsawGameObject != null) jigsawGameObject.SetActive(false);

            if (levelContentImage != null)
            {
                levelContentImage.gameObject.SetActive(true);
                if (levelIndex < levelSprites.Length)
                {
                    levelContentImage.sprite = levelSprites[levelIndex];
                }
            }
        }
    }

    // 绑定到“返回关卡选择”按钮
    public void BackToSelect()
    {
        PlayClickSound();

        // 切回选择面板
        contentPanel.SetActive(false);
        levelSelectPanel.SetActive(true);

        // 清理拼图状态，防止下次进入时残留已拼好的状态
        if (jigsawGameObject != null) jigsawGameObject.SetActive(false);
    }

    // 绑定到“返回主菜单”按钮
    public void BackToMainMenu()
    {
        PlayClickSound();

        // 跳转回主菜单场景 (确保 01_Menu 已在 Build Settings 中添加)
        SceneManager.LoadScene("01_Menu");
    }

    // 可选：绑定到“下一关”按钮
    public void NextLevel()
    {
        PlayClickSound();
        int nextIndex = currentLevelIndex + 1;

        int totalLevels = (jigsawLevels != null && jigsawLevels.Length > 0) ? jigsawLevels.Length : 8;
        if (nextIndex < totalLevels) // 配置九关数据时支持到第九关，否则保持原8关
        {
            OpenLevel(nextIndex);
        }
        else
        {
            Debug.Log("已经是最后一关了！");
            BackToSelect();
        }
    }
}