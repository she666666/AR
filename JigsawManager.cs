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

    private int totalPieces;
    private bool isPlaying = false;
    private bool isGameOver = false;

    private float gameTime = 60f;

    void Awake() { Instance = this; }

    public void StartLevel()
    {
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

        if (previewImageObj != null) previewImageObj.SetActive(true);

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
        totalPieces = piecesSprites.Length;
        if (totalPieces == 0) return;

        int gridSize = Mathf.RoundToInt(Mathf.Sqrt(totalPieces));
        float pieceWidth = 200f;
        float pieceHeight = 200f;

        for (int i = 0; i < totalPieces; i++)
        {
            GameObject pieceObj = Instantiate(piecePrefab, scatterArea);
            pieceObj.transform.SetAsLastSibling();

            Image img = pieceObj.GetComponent<Image>();
            img.sprite = piecesSprites[i];
            img.color = new Color(1, 1, 1, 1);

            RectTransform rect = pieceObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 200);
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
                if (img != null && resultSprite != null) img.sprite = resultSprite;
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