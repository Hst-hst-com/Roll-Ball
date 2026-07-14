using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class PlayerController : MonoBehaviour
{
    // 玩家的刚体组件
    private Rigidbody rb;
    // 记录已收集的 "PickUp" 对象数量
    private int count;
    // X 轴和 Y 轴的移动值
    private float movementX;
    private float movementY;
    // 玩家移动速度
    public float speed = 0;
    // 用于显示已收集 "PickUp" 数量的 UI 文本组件
    public TextMeshProUGUI countText;
    // 用于显示胜利文本的 UI 对象
    public GameObject winTextObject;
    // Start 函数在第一帧更新前调用
    void Start()
    {
        // 获取并存储挂载在玩家对象上的 Rigidbody 组件
        rb = GetComponent<Rigidbody>();
        // 将计数初始化为 0
        count = 0;
        // 更新计数显示
        SetCountText();
        // 初始状态下隐藏胜利文本
        winTextObject.SetActive(false);
    }
    // 检测到移动输入时调用此函数
    void OnMove(InputValue movementValue)
    {
        // 将输入值转换为用于移动的 Vector2 类型
        Vector2 movementVector = movementValue.Get<Vector2>();
        // 存储移动向量的 X 轴和 Y 轴分量
        movementX = movementVector.x;
        movementY = movementVector.y;
    }
    // FixedUpdate 函数在固定帧率帧中调用
    private void FixedUpdate()
    {
        // 利用 X/Y 轴输入值创建 3D 移动向量
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY);
        // 向刚体施加作用力以移动玩家
        rb.AddForce(movement * speed);
    }
    void OnTriggerEnter(Collider other)
    {
        // 检测玩家碰撞的对象是否带有 "PickUp" 标签
        if (other.gameObject.CompareTag("PickUp"))
        {
            // 禁用碰撞到的对象（使其消失）
            other.gameObject.SetActive(false);
            // 增加已收集 "PickUp" 对象的计数
            count = count + 1;
            // 更新计数显示
            SetCountText();
        }
    }
    // 更新已收集 "PickUp" 数量显示的函数
    void SetCountText()
    {
        // 更新计数文本为当前计数
        countText.text = "Count: " + count.ToString();
        // 检查计数是否达到或超过胜利条件
        if (count >= 12)
        {
            // 显示胜利文本
            winTextObject.SetActive(true);
            // 销毁敌人游戏对象
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 销毁当前对象
            Destroy(gameObject);
            // 更新胜利文本为显示 "You Lose!"
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }
    }
}