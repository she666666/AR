using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JigsawManager : MonoBehaviour
{
    public static JigsawManager Instance;

    [Header("拼图设置")]
    public GameObject piecePrefab;
    public Transform scatterArea;
    public Sprite[] piecesSprites;

    [Header("UI 引用")]
    public GameObject previewImageObj;
    public TextMeshProUGUI previewCountdownText;
    public TextMeshProUGUI gameTimerText;
    public GameObject resultPanel;

    [Header("结算按钮 (直接拖入)")]
    public GameObject btnBack;  // 成功时显示的按钮
    public GameObject btnRetry; // 失败时显示的按钮

    [Header("完成后的 UI")]
    public GameObject resultColorImage;
    public Sprite resultSprite;

    // Stage9: 当前关卡的数据（由 GuessLevelController 传入时优先使用，旧无参调用仍回退原第一关字段）。
    private Sprite[] activePieces;
    private Sprite activeResultSprite;

    private int totalPieces;
    private bool isPlaying = false;
    private bool isGameOver = false;

    private float gameTime = 60f;

    void Awake() { Instance = this; }

    public void StartLevel()
    {
        StartLevel(piecesSprites, resultSprite);
    }

    // Stage9: 每关独立九片 + 完整结果图；原第一关由 jigsawLevels[0] 传入原九片。
    public void StartLevel(Sprite[] levelPieces, Sprite levelResultSprite)
    {
        if (levelPieces == null || levelPieces.Length != 9)
        {
            Debug.LogError("[Jigsaw] 需要九块拼图，当前数量: " + (levelPieces == null ? 0 : levelPieces.Length));
            return;
        }
        activePieces = levelPieces;
        activeResultSprite = levelResultSprite;
        StopAllCoroutines();
        gameObject.SetActive(true);
        StartCoroutine(LevelSequence());
    }

    private IEnumerator LevelSequence()
    {
        isGameOver = false;
        isPlaying = false;

        foreach (Transform child in scatterArea)
        {
            Destroy(child.gameObject);
        }

        // 初始化各种 UI 为隐藏
        if (resultColorImage != null) resultColorImage.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
        if (gameTimerText != null) gameTimerText.gameObject.SetActive(false);
        if (scatterArea != null) scatterArea.gameObject.SetActive(false);

        if (previewImageObj != null)
        {
            previewImageObj.SetActive(true);
            Image previewImage = previewImageObj.GetComponent<Image>();
            if (previewImage != null)
            {
                previewImage.sprite = activeResultSprite != null ? activeResultSprite : resultSprite;
                previewImage.preserveAspect = true;
            }
        }

        for (int i = 5; i > 0; i--)
        {
            if (previewCountdownText != null)
                previewCountdownText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        if (previewImageObj != null) previewImageObj.SetActive(false);
        if (scatterArea != null) scatterArea.gameObject.SetActive(true);
        if (gameTimerText != null) gameTimerText.gameObject.SetActive(true);

        InitJigsaw();

        isPlaying = true;
        gameTime = 60f;

        while (gameTime > 0 && isPlaying)
        {
            gameTime -= Time.deltaTime;
            if (gameTimerText != null)
            {
                gameTimerText.text = Mathf.CeilToInt(gameTime).ToString();
            }
            yield return null;
        }

        if (isPlaying && gameTime <= 0)
        {
            isPlaying = false;
            GameOver(false);
        }
    }

    private void InitJigsaw()
    {
        Sprite[] levelPieces = (activePieces != null && activePieces.Length > 0) ? activePieces : piecesSprites;
        totalPieces = levelPieces == null ? 0 : levelPieces.Length;
        if (totalPieces == 0) return;

        int gridSize = Mathf.RoundToInt(Mathf.Sqrt(totalPieces));
        float pieceHeight = 200f;
        float pieceWidth = 200f;
        // Stage9: 按完整图比例决定每片宽高，避免新增的竖版/横版皮影被强制压成正方形。
        Sprite fullSprite = activeResultSprite != null ? activeResultSprite : resultSprite;
        if (fullSprite != null && fullSprite.rect.height > 0f)
            pieceWidth = pieceHeight * (fullSprite.rect.width / fullSprite.rect.height);

        for (int i = 0; i < totalPieces; i++)
        {
            GameObject pieceObj = Instantiate(piecePrefab, scatterArea);
            pieceObj.transform.SetAsLastSibling();

            Image img = pieceObj.GetComponent<Image>();
            img.sprite = levelPieces[i];
            img.color = new Color(1, 1, 1, 1);

            RectTransform rect = pieceObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(pieceWidth, pieceHeight);
            rect.localScale = Vector3.one;

            JigsawPiece pieceScript = pieceObj.GetComponent<JigsawPiece>();
            if (pieceScript != null)
            {
                pieceScript.pieceId = i;
                pieceScript.gridSize = gridSize;
            }

            rect.anchoredPosition = GetRandomScatterPosition(pieceWidth, pieceHeight);
        }
    }

    private Vector2 GetRandomScatterPosition(float width, float height)
    {
        float randomX = Random.Range(-400f, 400f);
        float randomY = Random.Range(-300f, 300f);
        return new Vector2(randomX, randomY);
    }

    public void CheckLevelComplete()
    {
        if (!isPlaying) return;

        if (scatterArea.childCount == 1)
        {
            isPlaying = false;
            GameOver(true);
        }
    }

    private void GameOver(bool isWin)
    {
        if (isGameOver) return;
        isGameOver = true;

        if (resultPanel != null) resultPanel.SetActive(true);
        if (gameTimerText != null) gameTimerText.gameObject.SetActive(false);
        if (scatterArea != null) scatterArea.gameObject.SetActive(false);

        if (isWin)
        {
            // --- 成功 ---
            if (btnBack != null) btnBack.SetActive(true);   // 显示 Back
            if (btnRetry != null) btnRetry.SetActive(false); // 隐藏 Retry

            // 显示完整原图
            if (resultColorImage != null)
            {
                resultColorImage.SetActive(true);
                Image img = resultColorImage.GetComponent<Image>();
                Sprite finalSprite = activeResultSprite != null ? activeResultSprite : resultSprite;
                if (img != null && finalSprite != null)
                {
                    img.sprite = finalSprite;
                    img.preserveAspect = true;
                }
            }
        }
        else
        {
            // --- 失败 ---
            if (btnBack != null) btnBack.SetActive(false);   // 隐藏 Back
            if (btnRetry != null) btnRetry.SetActive(true);  // 显示 Retry
        }
    }

    public void OnRetryClicked()
    {
        StartCoroutine(LevelSequence());
    }

    public void ReturnToLevelSelect()
    {
        CancelInvoke();
        if (scatterArea != null) scatterArea.gameObject.SetActive(true);
        FindObjectOfType<GuessLevelController>().BackToSelect();
    }
}