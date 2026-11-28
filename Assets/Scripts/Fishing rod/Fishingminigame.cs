using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingMinigame : MonoBehaviour
{
    [Header("UI")]
    public GameObject fishingUI;
    public GameObject fishingWheelUI;

    public RectTransform fishingBar;
    public RectTransform greenZone;
    public RectTransform playerMarker;

    public Slider progressSlider;
    public TextMeshProUGUI timerText;

    [Header("Controllers")]
    public FishingWheelController wheelController;
    public PlayerController playerController;

    [Header("Fishing Float")]
    public FishingFloat fishingFloat;

    [Header("Game Settings")]
    public float gameTime = 10f;

    [Header("Crank Settings")]
    [Tooltip("曲柄每旋转一度，活动条移动多少 UI 像素")]
    public float crankSensitivity = 2f;

    [Tooltip("活动条自动漂移速度")]
    public float markerDriftSpeed = 80f;

    [Header("Green Zone Settings")]
    [Tooltip("绿色区域最小宽度")]
    public float minGreenZoneWidth = 40f;

    [Tooltip("绿色区域最大宽度")]
    public float maxGreenZoneWidth = 120f;

    [Tooltip("绿色区域移动速度")]
    public float greenZoneSpeed = 60f;

    [Tooltip("边缘留白")]
    public float greenZoneEdgePadding = 5f;

    [Header("Progress Settings")]
    [Tooltip("处于绿色区域内时，每秒增加多少进度")]
    public float progressIncreaseSpeed = 0.35f;

    [Tooltip("离开绿色区域时，每秒减少多少进度")]
    public float progressDecreaseSpeed = 0.2f;

    [Header("Fish Holding Manager")]
    public AfterFishHoldingManager afterFishHoldingManager;

    private float currentTime;

    private float markerX;
    private float greenZoneX;

    private float progress;

    private float markerDirection = 1f;
    private float greenZoneDirection = 1f;

    private static bool isPlaying = false;

    // 是否已经拿到鱼竿
    public bool canFish = false;

    public static bool IsPlaying
    {
        get { return isPlaying; }
    }

    void Start()
    {
        SetGameUI(false);

        isPlaying = false;

        canFish = false;
    }

    void Update()
    {
        if (!isPlaying)
            return;

        if (fishingBar == null ||
            greenZone == null ||
            playerMarker == null ||
            wheelController == null)
        {
            Debug.LogError(
                "FishingMinigame：请检查 UI 和 WheelController 引用！"
            );

            CancelGame();

            return;
        }

        // 倒计时
        currentTime -= Time.deltaTime;

        if (timerText != null)
        {
            timerText.text =
                Mathf.CeilToInt(currentTime).ToString();
        }

        // 获取曲柄旋转输入
        float crankDelta =
            wheelController.ConsumeRotationDelta();

        // 更新活动条
        UpdatePlayerMarker(crankDelta);

        // 更新绿色区域
        UpdateGreenZone();

        // 更新进度
        UpdateProgress();

        // 进度满了，立即成功
        if (progress >= 1f)
        {
            FinishGame(true);

            return;
        }

        // 时间结束，失败
        if (currentTime <= 0f)
        {
            FinishGame(false);
        }
    }

    // =====================================================
    // 随机生成绿色区域
    // =====================================================

    void RandomizeGreenZone()
    {
        float barWidth = fishingBar.rect.width;

        float padding = Mathf.Max(
            0f,
            greenZoneEdgePadding
        );

        float availableWidth = Mathf.Max(
            1f,
            barWidth - padding * 2f
        );

        float minWidth = Mathf.Clamp(
            minGreenZoneWidth,
            1f,
            availableWidth
        );

        float maxWidth = Mathf.Clamp(
            maxGreenZoneWidth,
            minWidth,
            availableWidth
        );

        // 随机长度
        float randomWidth = Random.Range(
            minWidth,
            maxWidth
        );

        greenZone.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            randomWidth
        );

        float halfWidth = randomWidth / 2f;

        float minX =
            fishingBar.rect.xMin +
            halfWidth +
            padding;

        float maxX =
            fishingBar.rect.xMax -
            halfWidth -
            padding;

        // 随机位置
        greenZoneX = Random.Range(
            minX,
            maxX
        );

        greenZone.anchoredPosition =
            new Vector2(
                greenZoneX,
                greenZone.anchoredPosition.y
            );

        // 随机初始移动方向
        greenZoneDirection =
            Random.value > 0.5f ? 1f : -1f;

        Debug.Log(
            "绿色区域生成：位置 " +
            greenZoneX +
            "，宽度 " +
            randomWidth
        );
    }

    // =====================================================
    // 活动条移动
    // =====================================================

    void UpdatePlayerMarker(float crankDelta)
    {
        float barWidth = fishingBar.rect.width;

        float markerHalfWidth =
            playerMarker.rect.width / 2f;

        float minX =
            fishingBar.rect.xMin +
            markerHalfWidth;

        float maxX =
            fishingBar.rect.xMax -
            markerHalfWidth;

        // 自动漂移
        markerX +=
            markerDirection *
            markerDriftSpeed *
            Time.deltaTime;

        // 曲柄控制
        markerX +=
            crankDelta *
            crankSensitivity;

        // 边界反弹
        if (markerX <= minX)
        {
            markerX = minX;

            markerDirection = 1f;
        }
        else if (markerX >= maxX)
        {
            markerX = maxX;

            markerDirection = -1f;
        }

        playerMarker.anchoredPosition =
            new Vector2(
                markerX,
                playerMarker.anchoredPosition.y
            );
    }

    // =====================================================
    // 绿色区域自动移动
    // =====================================================

    void UpdateGreenZone()
    {
        float halfWidth =
            greenZone.rect.width / 2f;

        float padding = Mathf.Max(
            0f,
            greenZoneEdgePadding
        );

        float minX =
            fishingBar.rect.xMin +
            halfWidth +
            padding;

        float maxX =
            fishingBar.rect.xMax -
            halfWidth -
            padding;

        greenZoneX +=
            greenZoneDirection *
            greenZoneSpeed *
            Time.deltaTime;

        if (greenZoneX <= minX)
        {
            greenZoneX = minX;

            greenZoneDirection = 1f;
        }
        else if (greenZoneX >= maxX)
        {
            greenZoneX = maxX;

            greenZoneDirection = -1f;
        }

        greenZone.anchoredPosition =
            new Vector2(
                greenZoneX,
                greenZone.anchoredPosition.y
            );
    }

    // =====================================================
    // 进度判定
    // =====================================================

    void UpdateProgress()
    {
        float markerHalfWidth =
            playerMarker.rect.width / 2f;

        float greenHalfWidth =
            greenZone.rect.width / 2f;

        float markerLeft =
            markerX - markerHalfWidth;

        float markerRight =
            markerX + markerHalfWidth;

        float greenLeft =
            greenZoneX - greenHalfWidth;

        float greenRight =
            greenZoneX + greenHalfWidth;

        // 两个区域是否重叠
        bool isInside =
            markerRight >= greenLeft &&
            markerLeft <= greenRight;

        if (isInside)
        {
            progress +=
                progressIncreaseSpeed *
                Time.deltaTime;
        }
        else
        {
            progress -=
                progressDecreaseSpeed *
                Time.deltaTime;
        }

        progress = Mathf.Clamp01(progress);

        if (progressSlider != null)
        {
            progressSlider.value = progress;
        }
    }

    // =====================================================
    // 开始小游戏
    // =====================================================

    public void StartGame()
    {
        if (!canFish)
            return;

        if (fishingUI == null ||
            fishingWheelUI == null ||
            fishingBar == null ||
            greenZone == null ||
            playerMarker == null ||
            wheelController == null ||
            playerController == null)
        {
            Debug.LogError(
                "FishingMinigame：请检查 Inspector 中的所有必要引用！"
            );

            return;
        }

        // 随机绿色区域
        RandomizeGreenZone();

        // 重置活动条
        markerX = 0f;

        markerDirection = 1f;

        playerMarker.anchoredPosition =
            new Vector2(
                markerX,
                playerMarker.anchoredPosition.y
            );

        // 重置进度
        progress = 0f;

        if (progressSlider != null)
        {
            progressSlider.value = 0f;
        }

        // 重置倒计时
        currentTime = gameTime;

        if (timerText != null)
        {
            timerText.text =
                Mathf.CeilToInt(currentTime).ToString();
        }

        // 重置曲柄
        wheelController.ResetCrank();

        // 显示 UI
        SetGameUI(true);

        // 开始游戏
        isPlaying = true;

        // 暂停玩家操作并显示鼠标
        playerController.SetFishingMinigameMode(true);

        Debug.Log("钓鱼小游戏开始！");
    }

    // =====================================================
    // 显示 / 隐藏 UI
    // =====================================================

    void SetGameUI(bool active)
    {
        if (fishingUI != null)
        {
            fishingUI.SetActive(active);
        }

        if (fishingWheelUI != null)
        {
            fishingWheelUI.SetActive(active);
        }
    }

    // =====================================================
    // 按 E 取消小游戏
    // =====================================================

    public void CancelGame()
    {
        isPlaying = false;

        SetGameUI(false);

        if (wheelController != null)
        {
            wheelController.StopDragging();
        }

        if (playerController != null)
        {
            playerController.SetFishingMinigameMode(false);
        }

        Debug.Log("钓鱼小游戏已取消。");
    }

    // =====================================================
    // 游戏结束
    // =====================================================

    void FinishGame(bool fishingSuccess)
    {
        isPlaying = false;

        SetGameUI(false);

        if (wheelController != null)
        {
            wheelController.StopDragging();
        }

        if (playerController != null)
        {
            playerController.SetFishingMinigameMode(false);
        }

        // 成功
        if (fishingSuccess)
        {
            Debug.Log("钓鱼成功！");

            if (fishingFloat != null &&
                fishingFloat.fishingRodManager != null)
            {
                fishingFloat.fishingRodManager.StartSuccessfulReturn(
                    afterFishHoldingManager
                );
            }
            else
            {
                Debug.LogError(
                    "FishingMinigame：鱼漂没有设置 Fishingrodmanager！"
                );
            }
        }
        // 失败
        else
        {
            Debug.Log("钓鱼失败！");

            if (fishingFloat != null)
            {
                fishingFloat.ContinueFishing();
            }
        }
    }

    // =====================================================
    // 保留原有方法
    // =====================================================

    public void GiveFishAfterSuccess()
    {
        Debug.Log("GiveFishAfterSuccess 已执行");

        if (afterFishHoldingManager != null)
        {
            afterFishHoldingManager.CatchRandomFish();
        }
        else
        {
            Debug.LogError(
                "FishingMinigame：没有设置 AfterFishHoldingManager！"
            );
        }
    }
}