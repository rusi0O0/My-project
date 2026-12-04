using UnityEngine;

public class RewardManager : MonoBehaviour
{
    // 報酬の種類
    public enum RewardType
    {
        Initial,  // 初回報酬
        Stage     // ステージクリア報酬
    }

    [Header("報酬設定")]
    public RewardType currentRewardType;

    // 報酬候補の数
    private int rewardCount;

    void Start()
    {
        // 報酬の種類によって候補数を変更
        switch (currentRewardType)
        {
            case RewardType.Initial:
                rewardCount = 3;
                break;

            case RewardType.Stage:
                rewardCount = 5;
                break;
        }

        Debug.Log("報酬候補数：" + rewardCount);
    }
}
