using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Transform 扩展类。
/// 提供批量操作子物体的便捷方法，简化层级管理。
/// </summary>
public static class TransformExtensions
{
    /// <summary>
    /// 获取所有子物体的迭代器。
    /// 使用 yield return 实现延迟加载，节省内存。
    /// </summary>
    /// <param name="parent">父物体 Transform</param>
    /// <returns>子物体 Transform 的集合</returns>
    /// 
    /// 示例用法：
    /// foreach (var child in transform.Children()) { ... }
    public static IEnumerable<Transform> Children(this Transform parent)
    {
        foreach (Transform child in parent)
        {
            yield return child;
        }
    }

    /// <summary>
    /// 销毁所有子物体。
    /// </summary>
    public static void DestroyChildren(this Transform parent)
    {
        // 传入销毁逻辑
        parent.PerformActionOnChildren(child => Object.Destroy(child.gameObject));
    }
    
    /// <summary>
    /// 激活所有子物体 (SetActive(true))。
    /// </summary>
    public static void EnableChildren(this Transform parent)
    {
        parent.PerformActionOnChildren(child => child.gameObject.SetActive(true));
    }
    
    /// <summary>
    /// 禁用所有子物体 (SetActive(false))。
    /// </summary>
    public static void DisableChildren(this Transform parent)
    {
        parent.PerformActionOnChildren(child => child.gameObject.SetActive(false));
    }

    /// <summary>
    /// 通用子物体操作执行器。
    /// 内部实现了倒序遍历，确保在修改子物体列表（如删除）时的安全性。
    /// </summary>
    /// <param name="action">要对每个子物体执行的操作</param>
    private static void PerformActionOnChildren(this Transform parent, System.Action<Transform> action)
    {
        // 关键点：倒序遍历 (从 childCount - 1 到 0)
        // 如果在遍历过程中移除子物体，正序遍历会导致索引错乱或跳过元素。
        // 倒序遍历是处理集合修改时的标准做法。
        for (var i = parent.childCount - 1; i >= 0; i--)
        {
            action(parent.GetChild(i));
        }
    }
}