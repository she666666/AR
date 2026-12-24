using UnityEngine;
using UnityEngine.UI;

public class UIBreathing : MonoBehaviour
{
    private Image btnImage;
    [Header("呼吸速度")]
    public float speed = 2.0f;
    [Header("最低透明度 (0-1)")]
    [Range(0f, 1f)]
    public float minAlpha = 0.4f;
    [Header("最高透明度 (0-1)")]
    [Range(0f, 1f)]
    public float maxAlpha = 1.0f;

    private float timer = 0f;

    void Start()
    {
        // 获取按钮身上的 Image 组件
        btnImage = GetComponent<Image>();
    }

    void Update()
    {
        if (btnImage == null) return;

        // 使用 PingPong 函数实现 0 到 1 之间的平滑往返
        timer += Time.deltaTime * speed;
        float pingPongValue = Mathf.PingPong(timer, 1f);

        // 计算当前透明度
        float currentAlpha = Mathf.Lerp(minAlpha, maxAlpha, pingPongValue);

        // 应用到按钮颜色上
        Color color = btnImage.color;
        color.a = currentAlpha;
        btnImage.color = color;
    }
}