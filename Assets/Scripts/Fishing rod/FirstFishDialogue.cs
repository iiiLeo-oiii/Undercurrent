
using System.Collections.Generic;
using UnityEngine;

public class FirstFishDialogue : MonoBehaviour
{
    [Header("共享对白 UI")]
    public DialogueUIManager dialogueUI;

    [Header("玩家移动脚本")]
    public PlayerController playerController;

    [Header("第一次钓鱼的对话内容")]
    public List<string> dialogueList = new List<string>()
    {
        "这里填写第一句对话。",
        "这里填写第二句对话。",
        "这里填写第三句对话。"
    };

    private int dialogueIndex = 0;
    private bool dialogueStarted = false;
    private bool dialogueFinished = false;
    private bool hasTriggered = false;

    private Transform fishHoldPoint;
    private bool originalMovementEnabled;

    void Start()
    {
        // 获取鱼的持有位置
        AfterFishHoldingManager fishManager =
            FindObjectOfType<AfterFishHoldingManager>();

        if (fishManager != null)
        {
            fishHoldPoint = fishManager.fishHoldPoint;
        }
        else
        {
            Debug.LogError(
                "FirstFishDialogue：找不到 AfterFishHoldingManager！"
            );
        }

        if (dialogueUI == null)
        {
            Debug.LogError(
                "FirstFishDialogue：请在 Inspector 中设置 Dialogue UI！"
            );
        }

        if (playerController != null)
        {
            originalMovementEnabled = playerController.enabled;
        }
    }

    void Update()
    {
        // 第一次钓到鱼，鱼回到手上后触发
        if (!hasTriggered &&
            fishHoldPoint != null &&
            fishHoldPoint.childCount > 0)
        {
            hasTriggered = true;
            StartDialogue();
        }

        // 对话期间，点击鼠标左键继续
        if (dialogueStarted &&
            !dialogueFinished &&
            Input.GetMouseButtonDown(0))
        {
            ShowNextDialogue();
        }
    }

    void StartDialogue()
    {
        if (dialogueUI == null ||
            dialogueList == null ||
            dialogueList.Count == 0)
        {
            Debug.LogWarning(
                "FirstFishDialogue：Dialogue UI 未设置或对话内容为空。"
            );

            dialogueFinished = true;
            return;
        }

        // 申请共享 UI 使用权
        if (!dialogueUI.TryAcquire(this))
        {
            Debug.Log("第一次钓鱼对话取消：共享 UI 正被占用。");

            dialogueFinished = true;
            return;
        }

        dialogueStarted = true;
        dialogueIndex = 0;

        // 显示第一句
        dialogueUI.ShowDialogue(
            this,
            dialogueList[dialogueIndex]
        );

        // 暂停玩家移动
        if (playerController != null)
        {
            originalMovementEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        Debug.Log("第一次钓鱼对话开始！");
    }

    void ShowNextDialogue()
    {
        dialogueIndex++;

        // 所有对话已经播放完毕
        if (dialogueIndex >= dialogueList.Count)
        {
            EndDialogue();
            return;
        }

        dialogueUI.UpdateDialogue(
            this,
            dialogueList[dialogueIndex]
        );
    }

    void EndDialogue()
    {
        dialogueStarted = false;
        dialogueFinished = true;

        // 释放共享 UI
        dialogueUI.Release(this);

        // 恢复玩家移动
        if (playerController != null)
        {
            playerController.enabled = originalMovementEnabled;
        }

        Debug.Log("第一次钓鱼对话结束！");
    }
}
