using UnityEngine;

/// <summary>
/// GameObject 扩展类。
/// 提供一系列便捷方法，简化对 GameObject 的常见操作。
/// </summary>
public static class GameObjectExtensions
{
    /// <summary>
    /// 获取指定类型的组件，如果不存在则自动添加。
    /// </summary>
    /// <typeparam name="T">要获取或添加的组件类型</typeparam>
    /// <param name="gameObject">目标 GameObject</param>
    /// <returns>目标组件的实例</returns>
    /// 
    /// 示例用法:
    /// // 如果 GameObject 上没有 Rigidbody，则自动添加一个
    /// Rigidbody rb = gameObject.GetOrAdd<Rigidbody>();
    public static T GetOrAdd<T> (this GameObject gameObject) where T : Component
    {
        T component = gameObject.GetComponent<T>();
        // 使用 Unity 重载的 ! 运算符，可以正确识别“伪空”对象
        if (!component) component = gameObject.AddComponent<T>();
        return component;
    }

    /// <summary>
    /// 将 Unity 对象转换为安全的 C# null。
    /// 如果对象在 Unity 中有效则返回自身，否则返回 C# 的 null。
    /// 这有助于处理 Unity 的“伪空”问题。
    /// </summary>
    /// <typeparam name="T">继承自 Component 的类型</typeparam>
    /// <param name="obj">要检查的 Unity 对象</param>
    /// <returns>对象本身或 null</returns>
    /// 
    /// 示例用法:
    /// // 假设 someObject 是一个已被 Destroy 的 GameObject 引用
    /// Component comp = someObject.GetComponent<Renderer>().OrNull();
    /// if (comp == null) { /* 正确处理对象无效的情况 */ }
    public static T OrNull<T>(this T obj) where T : Component => obj ? obj : null;

    /// <summary>
    /// 销毁该 GameObject 的所有子物体。
    /// </summary>
    /// <param name="gameObject">父 GameObject</param>
    /// 
    /// 示例用法:
    /// // 清空所有子物体
    /// myPanel.DestroyChildren();
    public static void DestroyChildren(this GameObject gameObject)
    {
        // 复用 TransformExtensions 中定义的 DestroyChildren 方法
        gameObject.transform.DestroyChildren();
    }
}