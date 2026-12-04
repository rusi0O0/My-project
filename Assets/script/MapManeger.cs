using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TerrainUtils;

public class MapManeger : MonoBehaviour
{
    // オブジェクト・プレハブ（インスペクタから指定）
    public Transform blockParent;          // マップブロックの親オブジェクト
    public GameObject blockPrefab_Grass;   // 草ブロック
    public GameObject blockPrefab_Water;   // 水場ブロック

    // マップサイズ
    public const int MAP_WIDTH = 9;        // 横幅
    public const int MAP_HEIGHT = 9;       // 縦幅

    // 草ブロックが生成される確率
    private const int GENERATE_RATIO_GRASS = 90;

    // マップブロックのデータ
    private mapblock[,] mapBlocks;
    public GameManager gameManager;

    [Header("キャラクター配置")]
    public chara[] playerCharacters;
    public EnemySpawner enemySpawner;
    public enum TerrainType
    {
        Grass,
        Water,
        Rock
    }
    private TerrainType[,] terrainMap;
    private void GenerateTerrain()
    {
        terrainMap = new TerrainType[MAP_WIDTH, MAP_HEIGHT];

        // 最初はすべて草地
        for (int x = 0; x < MAP_WIDTH; x++)
        {
            for (int y = 0; y < MAP_HEIGHT; y++)
            {
                terrainMap[x, y] = TerrainType.Grass;
            }
        }

        // 水場を1～2か所生成
        int pondCount = Random.Range(1, 3);

        for (int i = 0; i < pondCount; i++)
        {
            // 水場の開始地点
            int centerX = Random.Range(2, 7);
            int centerY = Random.Range(2, 7);

            List<Vector2Int> waterBlocks = new List<Vector2Int>();

            Vector2Int start = new Vector2Int(centerX, centerY);

            waterBlocks.Add(start);
            terrainMap[centerX, centerY] = TerrainType.Water;

            // 水場の大きさ
            int pondSize = Random.Range(5, 10);

            // 水場を隣接するマスへ広げる
            for (int j = 1; j < pondSize; j++)
            {
                List<Vector2Int> candidates = new List<Vector2Int>();

                foreach (Vector2Int block in waterBlocks)
                {
                    Vector2Int[] directions =
                    {
                    Vector2Int.up,
                    Vector2Int.down,
                    Vector2Int.left,
                    Vector2Int.right
                };

                    foreach (Vector2Int direction in directions)
                    {
                        Vector2Int next = block + direction;

                        if (next.x < 0 || next.x >= MAP_WIDTH ||
                            next.y < 0 || next.y >= MAP_HEIGHT)
                            continue;

                        if (terrainMap[next.x, next.y] != TerrainType.Grass)
                            continue;

                        if (!candidates.Contains(next))
                            candidates.Add(next);
                    }
                }

                if (candidates.Count == 0)
                    break;

                Vector2Int selected =
                    candidates[Random.Range(0, candidates.Count)];

                terrainMap[selected.x, selected.y] = TerrainType.Water;
                waterBlocks.Add(selected);
            }
        }
    }
    void Start()
    {
        // マップデータを初期化
        mapBlocks = new mapblock[MAP_WIDTH, MAP_HEIGHT];

        // マップ生成開始位置
        Vector2 defaultPos = new Vector2(
            -(MAP_WIDTH / 2),
            -(MAP_HEIGHT / 2)
        );
        GenerateTerrain();

        // ブロック生成
        for (int i = 0; i < MAP_WIDTH; i++)
        {
            for (int j = 0; j < MAP_HEIGHT; j++)
            {
                // ブロックの座標を決定
                Vector2 pos = defaultPos;

                pos.x += i;
                pos.y += j;

                // ブロックの種類を決定
                bool isGrass = terrainMap[i, j] == TerrainType.Grass;

                // オブジェクトを生成
                GameObject obj;

                if (isGrass)
                {
                    // 草ブロック生成
                    obj = Instantiate(
                        blockPrefab_Grass,
                        blockParent
                    );
                }
                else
                {
                    // 水場ブロック生成
                    obj = Instantiate(
                        blockPrefab_Water,
                        blockParent
                    );
                }

                // 2D座標を設定
                obj.transform.position = new Vector3(
                    pos.x,
                    pos.y,
                    0
                );

                // オブジェクトからMapBlockを取得
                var mapBlock = obj.GetComponent<mapblock>();

                // 配列mapBlocksにブロックデータを格納
                mapBlocks[i, j] = mapBlock;

                // ブロックデータに位置情報を設定
                mapBlock.xPos = (int)pos.x;
                mapBlock.yPos = (int)pos.y;
                // マップ生成後にキャラクターを配置
            }
        }
        PlaceCharacters();
    }
    private void PlacePlayer(chara character, Vector2Int position)
    {
        if (character == null)
            return;

        mapblock block = GetBlock(position.x, position.y);

        if (block == null || !block.passable)
        {
            Debug.LogWarning("味方の配置先が通行不可です：" + position);
            character.gameObject.SetActive(false);
            return;
        }

        character.initPos_X = position.x;
        character.initPos_Y = position.y;
        character.xPos = position.x;
        character.yPos = position.y;

        character.transform.position =
            new Vector3(position.x, position.y, 0f);

        character.currentHP = character.maxHP;
        character.currentATB = 0f;
    }

    private void PlaceEnemy(Enemy enemy, Vector2Int position)
    {
        if (enemy == null)
            return;

        mapblock block = GetBlock(position.x, position.y);

        if (block == null || !block.passable)
        {
            Debug.LogWarning("敵の配置先が通行不可です：" + position);
            enemy.gameObject.SetActive(false);
            return;
        }

        enemy.initPos_X = position.x;
        enemy.initPos_Y = position.y;
        enemy.xPos = position.x;
        enemy.yPos = position.y;

        enemy.transform.position =
            new Vector3(position.x, position.y, 0f);

        enemy.currentHP = enemy.maxHP;
        enemy.currentATB = 0f;
    }

    // 敵のスポーン可能な位置をランダムに取得
    public bool TryGetRandomEnemySpawnPosition(
        out Vector2Int position)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();

        for (int x = -4; x <= 4; x++)
        {
            for (int y = 1; y <= 4; y++)
            {
                mapblock block = GetBlock(x, y);

                if (block == null || !block.passable)
                    continue;

                if (IsOccupied(x, y))
                    continue;

                candidates.Add(new Vector2Int(x, y));
            }
        }

        if (candidates.Count == 0)
        {
            position = Vector2Int.zero;
            return false;
        }

        int index = Random.Range(0, candidates.Count);
        position = candidates[index];

        return true;
    }
    private mapblock GetBlock(int x, int y)
    {
        foreach (mapblock block in mapBlocks)
        {
            // nullのブロックは無視
            if (block == null)
                continue;

            if (block.xPos == x && block.yPos == y)
                return block;
        }

        return null;
    }
    // 指定した範囲からスポーン可能なマスを探す
    private Vector2Int GetRandomSpawnPosition(int minY, int maxY)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();

        for (int x = -4; x <= 4; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                mapblock block = GetBlock(x, y);

                // ブロックが存在しない、または通行不可なら除外
                if (block == null || !block.passable)
                    continue;

                // すでにキャラクターがいる場合は除外
                if (IsOccupied(x, y))
                    continue;

                candidates.Add(new Vector2Int(x, y));
            }
        }

        // 配置可能なマスがない
        if (candidates.Count == 0)
        {
            return new Vector2Int(999, 999);
        }

        // 候補からランダムに選択
        int index = Random.Range(0, candidates.Count);

        return candidates[index];
    }
    private bool IsOccupied(int x, int y)
    {
        // 味方の配置確認
        foreach (chara character in playerCharacters)
        {
            if (character == null ||
                !character.gameObject.activeInHierarchy)
                continue;

            if (character.xPos == x && character.yPos == y)
                return true;
        }

        // すでに生成されている敵の配置確認
        Enemy[] enemies = FindObjectsOfType<Enemy>();

        foreach (Enemy enemy in enemies)
        {
            if (enemy == null ||
                !enemy.gameObject.activeInHierarchy)
                continue;

            if (enemy.xPos == x && enemy.yPos == y)
                return true;
        }

        return false;
    }
    private void PlaceCharacters()
    {
        // PartyManagerの存在確認
        if (PartyManager.Instance == null)
        {
            Debug.LogError("PartyManagerが見つかりません！");
            return;
        }

        // パーティ人数を取得
        int partyCount = PartyManager.Instance.GetPartyCount();

        if (partyCount == 0)
        {
            Debug.LogError("パーティにキャラクターが登録されていません！");
            return;
        }

        // 生成したキャラクターを管理する配列を用意
        playerCharacters = new chara[partyCount];

        // 味方キャラクターを生成・配置
        for (int i = 0; i < partyCount; i++)
        {
            GameObject prefab = PartyManager.Instance.partyMembers[i];

            if (prefab == null)
                continue;

            // キャラクターを生成
            GameObject obj = Instantiate(prefab);

            chara character = obj.GetComponent<chara>();

            if (character == null)
            {
                Debug.LogError(prefab.name + "にchara.csがありません！");
                Destroy(obj);
                continue;
            }
            // Scene上の共通ステータスUIを取得
            character.battleStatusUI = FindObjectOfType<BattleStatusUI>();

            // 配列に登録
            playerCharacters[i] = character;

            // 配置可能な場所を取得
            Vector2Int position = GetRandomSpawnPosition(-4, 0);

            if (position.x == 999)
            {
                Debug.LogError("味方のスポーン場所が不足しています！");
                Destroy(obj);
                playerCharacters[i] = null;
                continue;
            }

            PlacePlayer(character, position);
        }

        // 敵スポナーを実行
        if (enemySpawner == null)
        {
            Debug.LogError("EnemySpawnerが設定されていません！");
            return;
        }

        if (!enemySpawner.SpawnEnemies(this))
        {
            Debug.LogError("敵のスポーンに失敗しました！");
            return;
        }

        Debug.Log("全キャラクターのスポーンが完了しました！");

        if (gameManager != null)
            gameManager.isSpawnCompleted = true;
    }

}