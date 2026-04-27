using System;
using System.Linq;
using UnityEngine;

public class Hero : MonoBehaviour
{
    [SerializeField] private GameObject powerOrbPrefab;
    [SerializeField] private float powerOrbHeight = 1f;
    [SerializeField] private Light defaultLight;
    
    private void Start()
    {
        // 这里展示了原生的向量计算方式，比较繁琐，需要手动构建 Vector3
        // GameObject powerOrb = Instantiate(powerOrbPrefab, transform.position, Quaternion.identity);
        // Vector3 newPosition = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
        // // Vector3 newPosition = transform.position + Vector3.up;  // new Vector3(0, 1, 0);
        // Vector3 newPosition = transform.position + new Vector3(0, powerOrbHeight, 0);
        // powerOrb.transform.position = newPosition;
        
        // 这里展示了扩展方法的链式调用（With 和 Add），虽然被注释了，但展示了更灵活的写法
        // GameObject powerOrb = Instantiate(powerOrbPrefab, transform.position.With(y: powerOrbHeight).Add(x: 2.5f, y: .5f), Quaternion.identity);
        
        // 使用 .With(y: ...) 扩展方法，只修改 Y 轴高度，保持 X/Z 不变，代码更简洁
        GameObject powerOrb = Instantiate(powerOrbPrefab, transform.position.With(y: powerOrbHeight), Quaternion.identity);
        
        // 尝试直接获取组件并启用，如果组件不存在会报错（null reference）
        // powerOrb.GetComponent<BobUpDown>().enabled = true;  // null -> Error
        
        // 使用 GetOrAdd 扩展方法：如果组件不存在则自动添加，避免报错
        // powerOrb.GetOrAdd<BobUpDown>().enabled = true;
        
        // 使用 OrNull 和空合并运算符 ?? 进行安全的空值检查
        // var powerOrbDistance = powerOrb.GetComponent<BobUpDown>().OrNull()?.moveDistance ?? 0;
        // Light light = powerOrb.GetComponent<Light>().OrNull() ?? defaultLight;
        // perform some operations on the light
        
        // 将生成的能量球设为当前物体的子物体，使其跟随 Hero 移动
        powerOrb.transform.SetParent(transform);

        // 原生的遍历子物体方式，使用 for 循环和 childCount
        // for (int i = 0; i < transform.childCount; i++)
        // {
        //     Transform child = transform.GetChild(i);
        //     // perform some action on child
        //     Debug.Log(child.name);
        // }

        // 使用扩展方法 Children() 配合 foreach，代码更优雅（支持 LINQ）
        // foreach (Transform child in transform.Children())
        
        // 使用 C# 原生的 foreach 遍历 Transform，这是 Unity 支持的标准写法
        foreach (Transform child in transform)
        {
            // perform some action on child
            Debug.Log(child.name);
        }

        // 使用 LINQ 筛选出所有激活状态的子物体
        // var activeChildren = transform.Children().Where(child => child.gameObject.activeInHierarchy).ToList();
        //
        // Debug.Log(activeChildren.Count);
        
        // 使用扩展方法：批量禁用所有子物体（例如：收起武器或隐身）
        transform.DisableChildren();
        
        // 使用扩展方法：销毁 powerOrb 下的所有子物体（清理特效或子道具）
        // 注意：这里调用的 DestroyChildren 是我们在 TransformExtensions 中定义的扩展方法
        powerOrb.DestroyChildren(); //powerOrb.transform.DestroyChildren();
    }
}