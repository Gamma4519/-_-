using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    [Header("Выпадение валюты")]
    public int minBesc = 25;
    public int maxBesc = 100;

    private bool rewardGiven = false;
    private bool isApplicationQuitting = false;

    void OnApplicationQuit()
    {
        isApplicationQuitting = true;
    }

    public void DropReward()
    {
        if (rewardGiven || isApplicationQuitting) return;
        rewardGiven = true;

        if (UpgradeManager.Instance != null)
        {
            int amount = Random.Range(minBesc, maxBesc + 1);
            UpgradeManager.Instance.AddBesc(amount);
            Debug.Log($"💀 Враг убит, выпало {amount} БЕСК");
        }
    }
}