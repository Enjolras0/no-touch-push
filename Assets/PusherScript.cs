using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PusherScript : MonoBehaviour
{
    [Header("推动方向设置")]
    [SerializeField] private bool isHorizontal = false;     // true: 水平推动，false: 垂直（Z轴）
    [SerializeField] private bool isRightToLeft = false;   // 仅在水平时有效：true 向左，false 向右

    [Header("推动参数")]
    [SerializeField] private float PushSpeed = 2f;         // 推动速度

    [Header("手部交互")]
    [SerializeField] private LayerMask handLayerMask;      // 推荐设为专门的 "Hands" Layer

    private bool isPushing = false;
    private bool isPullingBack = false;

    private Vector3 initPos;
    private float pullTimer = 0f;

    void Start()
    {
        initPos = transform.position;

        // 自动添加 Collider（如果没有的话），方便手碰撞检测
        if (GetComponent<Collider>() == null)
        {
            gameObject.AddComponent<BoxCollider>();
        }
    }

    void Update()
    {
        // 拉回初始位置
        if (isPullingBack)
        {
            pullTimer += Time.deltaTime;
            transform.position = Vector3.Lerp(transform.position, initPos, pullTimer);

            if (pullTimer >= 1f)
            {
                transform.position = initPos;
                isPullingBack = false;
                pullTimer = 0f;
            }
        }
        // 正在推动
        else if (isPushing)
        {
            Vector3 pos = transform.position;

            if (isHorizontal)
            {
                if (isRightToLeft)
                    pos.x -= PushSpeed * Time.deltaTime;
                else
                    pos.x += PushSpeed * Time.deltaTime;
            }
            else
            {
                pos.z += PushSpeed * Time.deltaTime;
            }

            transform.position = pos;
        }
    }

    // 手碰到 Pusher → 开始推动
    private void OnTriggerEnter(Collider other)
    {
        if (IsHand(other.gameObject))
        {
            StartPushing();
        }
    }

    // 手持续接触 → 保持推动（防止意外中断）
    private void OnTriggerStay(Collider other)
    {
        if (IsHand(other.gameObject))
        {
            StartPushing();
        }
    }

    // 手离开 → 停止推动并拉回
    private void OnTriggerExit(Collider other)
    {
        if (IsHand(other.gameObject))
        {
            StopPushing();
        }
    }

    // 判断是否是手（支持 Layer 或名字匹配）
    private bool IsHand(GameObject obj)
    {
        // 优先用 Layer 判断（推荐方式）
        if (handLayerMask != 0 && ((handLayerMask.value & (1 << obj.layer)) != 0))
            return true;

        // 备选：通过名字判断（Capsule Hands 的手指通常含这些关键字）
        if (obj.name.Contains("Capsule") ||
            obj.name.Contains("bone") ||
            obj.name.Contains("Bone") ||
            obj.name.Contains("Hand"))
            return true;

        return false;
    }

    public void StartPushing()
    {
        isPushing = true;
        isPullingBack = false;
        pullTimer = 0f;
    }

    public void StopPushing()
    {
        isPushing = false;
        isPullingBack = true;
        pullTimer = 0f;
    }

    // 对外接口（如果你其他脚本需要手动控制）
    public void SetPushSpeed(float speed)
    {
        PushSpeed = speed;
    }
}