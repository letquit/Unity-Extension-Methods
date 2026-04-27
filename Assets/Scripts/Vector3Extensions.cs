using UnityEngine;

/// <summary>
/// Vector3 扩展类。
/// 提供函数式风格的向量操作方法，简化向量的创建和修改。
/// </summary>
public static class Vector3Extensions
{
    /// <summary>
    /// 创建一个新的 Vector3，仅修改指定的分量，保持其他分量不变。
    /// 类似于 C# 9.0 的 record 类型中的 "with" 表达式。
    /// </summary>
    /// <param name="vector">原始向量（被扩展的对象）</param>
    /// <param name="x">新的 X 值。如果为 null，则保持原值</param>
    /// <param name="y">新的 Y 值。如果为 null，则保持原值</param>
    /// <param name="z">新的 Z 值。如果为 null，则保持原值</param>
    /// <returns>修改后的新 Vector3 实例</returns>
    /// 
    /// 示例用法：
    /// Vector3 pos = transform.position;
    /// // 只修改 Y 轴为 10，X 和 Z 保持不变
    /// transform.position = pos.With(y: 10);
    public static Vector3 With(this Vector3 vector, float? x = null, float? y = null, float? z = null)
    {
        // ?? 运算符：如果左边是 null，则取右边的值
        return new Vector3(x ?? vector.x, y ?? vector.y, z ?? vector.z);
    }
    
    /// <summary>
    /// 创建一个新的 Vector3，将指定的分量加上给定的值，保持其他分量不变。
    /// </summary>
    /// <param name="vector">原始向量</param>
    /// <param name="x">X 轴的增量。如果为 null，则加 0</param>
    /// <param name="y">Y 轴的增量。如果为 null，则加 0</param>
    /// <param name="z">Z 轴的增量。如果为 null，则加 0</param>
    /// <returns>累加后的新 Vector3 实例</returns>
    /// 
    /// 示例用法：
    /// // 只给 X 轴增加 5，Y 和 Z 不变
    /// transform.position = transform.position.Add(x: 5);
    public static Vector3 Add(this Vector3 vector, float? x = null, float? y = null, float? z = null)
    {
        // 如果参数为 null，则默认为 0（不做加法）
        return new Vector3(vector.x + (x ?? 0), vector.y + (y ?? 0), vector.z + (z ?? 0));
    }
}