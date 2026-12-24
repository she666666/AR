using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JigsawPiece : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public int pieceId;
    public int gridSize;

    private Canvas parentCanvas;
    private RectTransform rectTransform;

    private float pointerDownTimer = 0f;
    private bool isHolding = false;
    public float holdThreshold = 0.1f;

    [Header("吸附距离阈值 (如果拼不上，请调大)")]
    public float snapThreshold = 100f;

    private Transform currentRoot;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
    }

    private Transform GetRoot()
    {
        Transform root = transform;
        while (root.parent != null && root.parent.name != "ScatterArea" && root.parent.GetComponent<RectTransform>() != null)
        {
            root = root.parent;
        }
        return root;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pointerDownTimer = Time.time;
        isHolding = true;
        currentRoot = GetRoot();
        currentRoot.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isHolding && Time.time - pointerDownTimer < holdThreshold) return;

        RectTransform rootRect = currentRoot.GetComponent<RectTransform>();
        float scale = parentCanvas.scaleFactor;
        Vector2 newPos = rootRect.anchoredPosition + eventData.delta / scale;

        Vector2 canvasSize = parentCanvas.GetComponent<RectTransform>().rect.size;
        float halfW = rootRect.rect.width / 2;
        float halfH = rootRect.rect.height / 2;

        newPos.x = Mathf.Clamp(newPos.x, -canvasSize.x / 2 + halfW, canvasSize.x / 2 - halfW);
        newPos.y = Mathf.Clamp(newPos.y, -canvasSize.y / 2 + halfH, canvasSize.y / 2 - halfH);

        rootRect.anchoredPosition = newPos;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
        TrySnapToNeighbors();
    }

    private void TrySnapToNeighbors()
    {
        Transform myRoot = currentRoot;
        JigsawPiece[] allPieces = FindObjectsOfType<JigsawPiece>();

        foreach (var otherPiece in allPieces)
        {
            if (otherPiece == this) continue;

            Transform otherRoot = otherPiece.GetRoot();
            if (myRoot == otherRoot) continue; // 已经是同一个组了，跳过

            // 判断逻辑上是否相邻
            if (!ArePiecesAdjacent(pieceId, otherPiece.pieceId, gridSize)) continue;

            // 计算当前世界坐标下，我距离对方有多远
            Vector3 myWorldPos = transform.position;
            Vector3 otherWorldPos = otherPiece.transform.position;

            // 计算考虑缩放后的实际真实宽高
            float realW = otherPiece.GetComponent<RectTransform>().rect.width * otherRoot.lossyScale.x;
            float realH = otherPiece.GetComponent<RectTransform>().rect.height * otherRoot.lossyScale.y;

            int idDiff = pieceId - otherPiece.pieceId;
            Vector3 targetPos = Vector3.zero;

            if (idDiff == -1) targetPos = new Vector3(otherWorldPos.x - realW, otherWorldPos.y, myWorldPos.z);
            else if (idDiff == 1) targetPos = new Vector3(otherWorldPos.x + realW, otherWorldPos.y, myWorldPos.z);
            else if (idDiff == -gridSize) targetPos = new Vector3(otherWorldPos.x, otherWorldPos.y + realH, myWorldPos.z);
            else if (idDiff == gridSize) targetPos = new Vector3(otherWorldPos.x, otherWorldPos.y - realH, myWorldPos.z);

            // 如果距离足够近，执行吸附
            if (Vector2.Distance(myWorldPos, targetPos) < snapThreshold)
            {
                SnapTo(otherRoot, targetPos - myWorldPos);
                return;
            }
        }
    }

    private bool ArePiecesAdjacent(int idA, int idB, int grid)
    {
        if (Mathf.Abs(idA - idB) == 1 && (idA / grid) == (idB / grid)) return true;
        if (Mathf.Abs(idA - idB) == grid) return true;
        return false;
    }

    private void SnapTo(Transform otherRoot, Vector3 worldOffset)
    {
        // 1. 平移我的整个大组，让我刚好贴住对方
        currentRoot.position += worldOffset;

        // 2. 把我的大组，变成对方大组的子物体
        currentRoot.SetParent(otherRoot, true);

        // 3. 检查是否全部拼完
        JigsawManager.Instance.CheckLevelComplete();
    }
}