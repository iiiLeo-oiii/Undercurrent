
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class FoodStoryManager : MonoBehaviour
{
    [Header("对话 UI")]
    public GameObject dialogueCanvas;
    public TextMeshProUGUI dialogueText;

    [Header("剧情对白")]
    [TextArea(2, 4)]
    public string[] dialogueLines;

    [Header("场景切换")]
    public string sceneName = "序章";

    private int currentLineIndex = 0;
    private bool isPlaying = false;

    private void Update()
    {
        if (!isPlaying)
            return;

        // 鼠标左键推进对话
        if (Input.GetMouseButtonDown(0))
        {
            NextLine();
        }
    }

    // 开始剧情
    public void StartStory()
    {
        if (isPlaying)
            return;

        if (dialogueCanvas == null || dialogueText == null)
        {
            Debug.LogError(
                "FoodStoryManager：Dialogue Canvas 或 Dialogue Text 没有设置！"
            );
            return;
        }

        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            Debug.LogError("FoodStoryManager：对话列表为空！");
            return;
        }

        isPlaying = true;
        currentLineIndex = 0;

        // 激活 Canvas 和文字
        dialogueCanvas.SetActive(true);
        dialogueText.gameObject.SetActive(true);

        dialogueText.text = dialogueLines[currentLineIndex];
    }

    // 推进下一句
    private void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex >= dialogueLines.Length)
        {
            EndStory();
            return;
        }

        dialogueText.text = dialogueLines[currentLineIndex];
    }

    // 结束剧情并切换场景
    private void EndStory()
    {
        isPlaying = false;

        if (dialogueText != null)
        {
            dialogueText.gameObject.SetActive(false);
        }

        if (dialogueCanvas != null)
        {
            dialogueCanvas.SetActive(false);
        }

        SceneManager.LoadScene(sceneName);
    }
}
