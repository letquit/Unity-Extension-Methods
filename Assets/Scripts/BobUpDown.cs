using System;
using DG.Tweening; // 引入 DOTween 命名空间
using UnityEngine;

/// <summary>
/// 垂直浮动控制器。
/// 使用 DOTween 序列实现物体平滑的上下无限循环运动。
/// </summary>
public class BobUpDown : MonoBehaviour
{
    [Tooltip("浮动的垂直距离")]
    public float moveDistance = 1f;
    
    [Tooltip("完成一次往返（上+下）所需的总时间（秒）")]
    public float moveTime = 2f;
    
    [Tooltip("运动的缓动类型，影响加减速手感")]
    public Ease moveEase = Ease.InOutQuad;

    private Vector3 originalPosition; // 记录初始位置作为基准

    private void Start()
    {
        // 1. 记录出生点
        originalPosition = transform.position;
        
        // 2. 创建 DOTween 序列（时间轴）
        Sequence sequence = DOTween.Sequence();
        
        // 3. 编排动画
        // 第一阶段：向上移动。目标 Y 轴 = 初始 Y + 距离。耗时一半。
        sequence.Append(
            transform.DOMoveY(originalPosition.y + moveDistance, moveTime / 2)
                .SetEase(moveEase)
        );
        
        // 第二阶段：向下移动回原点。目标 Y 轴 = 初始 Y。耗时一半。
        sequence.Append(
            transform.DOMoveY(originalPosition.y, moveTime / 2)
                .SetEase(moveEase)
        );
        
        // 4. 设置循环
        // -1 表示无限循环 (LoopType.Restart 是默认值，即正向播放完后重头再来)
        sequence.SetLoops(-1);
    }
}