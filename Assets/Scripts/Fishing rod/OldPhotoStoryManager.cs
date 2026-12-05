
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OldPhotoStoryManager : MonoBehaviour
{
    [Header("共享对白 UI")]
    public DialogueUIManager dialogueUI;

    [Header("对话内容")]
    public List<string> dialogueList = new List<string>();

    [Header("目标场景名称")]
    public string targetSceneName = "第一张，家，旧物";

    private int currentDialogueIndex = 0;
    private bool isPlaying = false;
    private bool hasBeenCalled = false;

    void Start()
    {
        if (dialogueUI == null)
        {
            Debug.LogError(
                "OldPhotoStoryManager：请在 Inspector 中设置 Dialogue UI！"
            );
        }
    }

    void Update()
    {
        if (!isPlaying)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            ShowNextDialogue();
        }
    }

    // 由 AfterFishHoldingManager 调用
    public void StartOldPhotoStory()
    {
        if (isPlaying || hasBeenCalled)
            return;

        // 标记为已调用，避免失败后反复申请
        hasBeenCalled = true;

        if (dialogueUI == null)
        {
            Debug.LogError(
                "OldPhotoStoryManager：Dialogue UI 未设置！"
            );
            return;
        }

        if (dialogueList == null || dialogueList.Count == 0)
        {
            Debug.LogError(
                "OldPhotoStoryManager：对话列表为空！"
            );
            return;
        }

        if (string.IsNullOrWhiteSpace(targetSceneName))
        {
            Debug.LogError(
                "OldPhotoStoryManager：目标场景名称为空！"
            );
            return;
        }

        // 申请共享 UI 使用权
        if (!dialogueUI.TryAcquire(this))
        {
            Debug.Log(
                "老照片剧情取消：共享 UI 正被占用。"
            );
            return;
        }

        currentDialogueIndex = 0;
        isPlaying = true;

        dialogueUI.ShowDialogue(
            this,
            dialogueList[currentDialogueIndex]
        );

        Debug.Log("老照片剧情开始。");
    }

    void ShowNextDialogue()
    {
        currentDialogueIndex++;

        if (currentDialogueIndex < dialogueList.Count)
        {
            dialogueUI.UpdateDialogue(
                this,
                dialogueList[currentDialogueIndex]
            );
        }
        else
        {
            EndStory();
        }
    }

    void EndStory()
    {
        isPlaying = false;

        // 释放共享 UI
        dialogueUI.Release(this);

        Debug.Log("正在切换场景：" + targetSceneName);

        SceneManager.LoadScene(targetSceneName);
    }
}
