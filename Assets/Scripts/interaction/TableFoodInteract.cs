using UnityEngine;
using System.Collections.Generic;

public class TableFoodInteract : InteractableBase
{
    [Header("桌面放置设置")]
    public Transform dropPoint;

    [Header("玩家携带管理器")]
    public PlayerCarryController carryController;

    [Header("需要放置的盘子")]
    public PickupObjectInteract foodPlate;

    [Header("食物消失顺序")]
    public List<GameObject> foodItems = new List<GameObject>();

    [Header("吃完食物后的剧情")]
    public FoodStoryManager foodStoryManager;

    private bool foodPlaced = false;
    private bool storyStarted = false;

    private int currentFoodIndex = 0;

    protected override void OnInteract()
    {
        // 如果剧情已经开始，不再接受交互
        if (storyStarted)
            return;

        // 第一步：将盘子放到桌面
        if (!foodPlaced)
        {
            if (carryController == null || foodPlate == null || dropPoint == null)
                return;

            if (!carryController.HasObject())
                return;

            if (carryController.CurrentCarriedObject != foodPlate)
                return;

            carryController.DropObject(dropPoint);

            // 禁止再次拿起盘子
            foodPlate.SetPickupEnabled(false);

            foodPlaced = true;

            return;
        }

        // 第二步：逐个隐藏食物
        while (currentFoodIndex < foodItems.Count)
        {
            GameObject currentFood = foodItems[currentFoodIndex];

            currentFoodIndex++;

            if (currentFood != null && currentFood.activeSelf)
            {
                currentFood.SetActive(false);

                // 检查是否还有剩余食物
                if (!HasRemainingFood())
                {
                    StartFoodStory();
                }

                return;
            }
        }

        // 所有食物都已经隐藏
        StartFoodStory();
    }

    // 检查是否还有未隐藏的食物
    private bool HasRemainingFood()
    {
        for (int i = currentFoodIndex; i < foodItems.Count; i++)
        {
            if (foodItems[i] != null && foodItems[i].activeSelf)
            {
                return true;
            }
        }

        return false;
    }

    // 启动吃完食物后的剧情
    private void StartFoodStory()
    {
        if (storyStarted)
            return;

        if (foodStoryManager == null)
        {
            Debug.LogError("TableFoodInteract：没有设置 FoodStoryManager！");
            return;
        }

        storyStarted = true;
        foodStoryManager.StartStory();
    }
}