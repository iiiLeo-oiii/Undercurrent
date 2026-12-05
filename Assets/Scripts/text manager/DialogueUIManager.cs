using UnityEngine;
using TMPro;

public class DialogueUIManager : MonoBehaviour
{
    [Header("共享对白 UI")]
    public TMP_Text dialogueText;
    public GameObject dialogueBackground;

    private CanvasGroup textGroup;
    private object currentOwner;

    public bool IsOccupied => currentOwner != null;

    void Awake()
    {
        if (dialogueText != null)
        {
            textGroup = dialogueText.GetComponent<CanvasGroup>();
        }
    }

    // 申请对白 UI 使用权
    public bool TryAcquire(object owner)
    {
        if (owner == null)
            return false;

        if (currentOwner != null && currentOwner != owner)
            return false;

        currentOwner = owner;
        return true;
    }

    // 显示对白
    public bool ShowDialogue(object owner, string content)
    {
        if (currentOwner != owner)
            return false;

        if (dialogueText == null)
            return false;

        dialogueText.text = content;
        dialogueText.gameObject.SetActive(true);

        if (textGroup != null)
            textGroup.alpha = 1f;

        if (dialogueBackground != null)
            dialogueBackground.SetActive(true);

        return true;
    }

    // 更新对白内容
    public bool UpdateDialogue(object owner, string content)
    {
        if (currentOwner != owner)
            return false;

        if (dialogueText == null)
            return false;

        dialogueText.text = content;
        return true;
    }

    // 修改文字透明度
    public bool SetTextAlpha(object owner, float alpha)
    {
        if (currentOwner != owner)
            return false;

        if (textGroup == null)
            return false;

        textGroup.alpha = Mathf.Clamp01(alpha);
        return true;
    }

    // 暂时隐藏，但保留使用权
    public void HideDialogue(object owner)
    {
        if (currentOwner != owner)
            return;

        if (dialogueText != null)
            dialogueText.gameObject.SetActive(false);

        if (dialogueBackground != null)
            dialogueBackground.SetActive(false);
    }

    // 彻底结束并释放使用权
    public void Release(object owner)
    {
        if (currentOwner != owner)
            return;

        HideDialogue(owner);

        if (textGroup != null)
            textGroup.alpha = 1f;

        currentOwner = null;
    }
}