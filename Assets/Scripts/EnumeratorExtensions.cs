using System.Collections.Generic;

/// <summary>
/// 枚举器扩展类。
/// 提供将 IEnumerator 转换为 IEnumerable 的方法，以便支持 foreach 或 LINQ 操作。
/// </summary>
public static class EnumeratorExtensions
{
    /// <summary>
    /// 将枚举器包装为可枚举集合。
    /// 这允许你对“游标”使用 LINQ 查询或 foreach 循环。
    /// </summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <param name="enumerator">要包装的枚举器</param>
    /// <returns>一个可枚举的序列</returns>
    /// 
    /// 示例用法：
    /// var list = new List<int> { 1, 2, 3 };
    /// var enumerator = list.GetEnumerator();
    /// 
    /// // 跳过枚举器的第一个元素，然后转换为 IEnumerable 进行后续操作
    /// enumerator.MoveNext(); 
    /// foreach (var item in enumerator.ToIEnumerable()) 
    /// {
    ///     // 处理剩余元素 (2, 3)
    /// }
    public static IEnumerable<T> ToIEnumerable<T>(this IEnumerator<T> enumerator)
    {
        // 只要枚举器还有下一个元素
        while (enumerator.MoveNext())
        {
            // 产出当前元素
            yield return enumerator.Current;
        }
    }
}