using UnityEngine;

/// <summary>
/// 局部圆周运动控制器。
/// 让物体围绕其父物体的某个中心点（或自身初始位置）进行水平旋转。
/// </summary>
public class LocalOrbit : MonoBehaviour
{
    [Tooltip("旋转速度，数值越大转得越快")]
    public float speed = 2f;
    
    [Tooltip("旋转半径，决定圆的大小")]
    public float radius = 2f;
    
    // 记录旋转中心的偏移量
    // 这使得物体可以绕着“空物体”转，而不是绕着父物体的中心转
    private Vector3 offset;

    void Start()
    {
        // 保存初始的局部位置作为旋转中心
        offset = transform.localPosition;
    }

    void Update()
    {
        // 1. 计算当前角度（弧度）
        // Time.time 随时间线性增加，乘以 speed 后作为角度参数
        var a = Time.time * speed;
        
        // 2. 计算圆周上的新位置
        // X轴使用 Sin，Z轴使用 Cos，构成 XZ 平面上的圆
        // 最后加上 offset，将圆心移动到初始设定的位置
        transform.localPosition = offset + new Vector3(Mathf.Sin(a) * radius, 0, Mathf.Cos(a) * radius);
    }
}