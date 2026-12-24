using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CultureController : MonoBehaviour
{
    [Header("侧边栏设置")]
    public RectTransform sideMenuPanel;
    public float menuWidth = 400f;    // 侧边栏的宽度
    public float animationSpeed = 5f; // 滑动动画速度
    private bool isMenuOpen = false;
    private Vector2 closedPos;
    private Vector2 openPos;

    [Header("内容页面数组 (按顺序拖入 5 个 Panel)")]
    public GameObject[] contentPages; // 0:历史, 1:珍藏, 2:制作, 3:表演, 4:特色

    void Start()
    {
        // 自动计算侧边栏的开启和关闭位置
        closedPos = new Vector2(-menuWidth, 0);
        openPos = Vector2.zero;

        sideMenuPanel.anchoredPosition = closedPos;
        isMenuOpen = false;

        // 【修改】删掉或注释掉下面这一行，不要默认显示任何页面
        // ShowPage(0); 

        // 确保所有页面都是隐藏的
        foreach (var page in contentPages)
        {
            page.SetActive(false);
        }
    }

    // 绑定到左上角的“三横线”按钮
    public void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        StopAllCoroutines();
        StartCoroutine(SlideMenu(isMenuOpen ? openPos : closedPos));
    }

    // 侧边栏平滑滑动动画
    private IEnumerator SlideMenu(Vector2 targetPos)
    {
        while (Vector2.Distance(sideMenuPanel.anchoredPosition, targetPos) > 1f)
        {
            sideMenuPanel.anchoredPosition = Vector2.Lerp(
                sideMenuPanel.anchoredPosition,
                targetPos,
                Time.deltaTime * animationSpeed
            );
            yield return null;
        }
        sideMenuPanel.anchoredPosition = targetPos;
    }

    // 绑定到侧边栏的 5 个按钮上 (通过 Inspector 填入 0 到 4)
    public void ShowPage(int pageIndex)
    {
        // 1. 遍历所有页面，先全部隐藏
        for (int i = 0; i < contentPages.Length; i++)
        {
            contentPages[i].SetActive(false);
        }

        // 2. 显示目标页面
        if (pageIndex >= 0 && pageIndex < contentPages.Length)
        {
            contentPages[pageIndex].SetActive(true);
        }

        // 3. (可选) 点击完菜单后，自动收起侧边栏
        if (isMenuOpen)
        {
            ToggleMenu();
        }
    }
}