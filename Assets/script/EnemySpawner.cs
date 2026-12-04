using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class EnemySpawnData
{
    public GameObject enemyPrefab;

    [Range(0, 100)]
    public int spawnWeight = 50;
}

public class EnemySpawner : MonoBehaviour
{
    [Header("出現数")]
    public int minSpawnCount = 3;
    public int maxSpawnCount = 7;

    [Header("敵の種類と出現確率")]
    public List<EnemySpawnData> enemySpawnList;

    [Header("生成した敵の格納先")]
    public Transform enemyParent;

    // 敵を生成する
    public bool SpawnEnemies(MapManeger mapManager)
    {
        if (mapManager == null || enemyParent == null)
        {
            Debug.LogError("MapManegerまたはEnemyParentが未設定です！");
            return false;
        }

        if (minSpawnCount < 0 || maxSpawnCount < minSpawnCount)
        {
            Debug.LogError("敵の出現数の設定が不正です！");
            return false;
        }

        // 出現数をランダムに決定
        int spawnCount = Random.Range(
            minSpawnCount,
            maxSpawnCount + 1
        );

        Debug.Log("今回の敵の出現数：" + spawnCount);

        List<GameObject> spawnedEnemies = new List<GameObject>();

        for (int i = 0; i < spawnCount; i++)
        {
            // 敵の種類を抽選
            GameObject prefab = SelectEnemyPrefab();

            if (prefab == null)
            {
                Debug.LogError("生成できる敵Prefabがありません！");
                RemoveSpawnedEnemies(spawnedEnemies);
                return false;
            }

            // スポーン位置を取得
            Vector2Int position;

            if (!mapManager.TryGetRandomEnemySpawnPosition(out position))
            {
                Debug.LogError("敵のスポーン可能なマスが不足しています！");
                RemoveSpawnedEnemies(spawnedEnemies);
                return false;
            }

            // 敵を生成
            GameObject enemyObject = Instantiate(
                prefab,
                new Vector3(position.x, position.y, 0f),
                Quaternion.identity,
                enemyParent
            );

            Enemy enemy = enemyObject.GetComponent<Enemy>();

            if (enemy == null)
            {
                Debug.LogError("EnemyスクリプトがPrefabにありません！");
                Destroy(enemyObject);
                RemoveSpawnedEnemies(spawnedEnemies);
                return false;
            }

            // 初期位置とステータスを設定
            enemy.initPos_X = position.x;
            enemy.initPos_Y = position.y;

            enemy.xPos = position.x;
            enemy.yPos = position.y;

            enemy.currentHP = enemy.maxHP;
            enemy.currentATB = 0f;

            spawnedEnemies.Add(enemyObject);

            Debug.Log(
                enemy.enemyName + " を (" +
                position.x + ", " + position.y +
                ") に生成しました！"
            );
        }

        return true;
    }

    // 出現確率に応じてPrefabを抽選
    private GameObject SelectEnemyPrefab()
    {
        int totalWeight = 0;

        foreach (EnemySpawnData data in enemySpawnList)
        {
            if (data.enemyPrefab != null &&
                data.enemyPrefab.GetComponent<Enemy>() != null &&
                data.spawnWeight > 0)
            {
                totalWeight += data.spawnWeight;
            }
        }

        if (totalWeight <= 0)
            return null;

        int randomValue = Random.Range(0, totalWeight);

        foreach (EnemySpawnData data in enemySpawnList)
        {
            if (data.enemyPrefab == null ||
                data.enemyPrefab.GetComponent<Enemy>() == null ||
                data.spawnWeight <= 0)
                continue;

            randomValue -= data.spawnWeight;

            if (randomValue < 0)
                return data.enemyPrefab;
        }

        return null;
    }

    // スポーン失敗時に生成済みの敵を削除
    private void RemoveSpawnedEnemies(List<GameObject> enemies)
    {
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }
    }
}
