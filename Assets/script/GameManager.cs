using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static BattleCommandUI;
public class GameManager : MonoBehaviour
{
    // 操作するキャラクター
    public chara player;
    public BattleStatusUI battleStatusUI;
    [Header("戦闘コマンドUI")]
    public BattleCommandUI battleCommandUI;
    public bool isSpawnCompleted = false;
    public enum MoveState
    {
        None,
        CharacterSelected,
        BlockSelected
    }


    public MoveState moveState = MoveState.None;

    // 戦闘終了状態
    private bool isBattleEnded = false;
    // 現在選択している移動先
    private mapblock selectedBlock;

    // 移動可能なマス
    private List<mapblock> movableBlocks = new List<mapblock>();

    // 上下左右の移動方向
    private readonly Vector2Int[] directions =
    {
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(0, -1)
    };
    void Update()
    {
        // 戦闘終了後は操作しない
        if (isBattleEnded)
            return;

        CheckBattleEnd();

        if (isBattleEnded)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("クリックの検知その１");
            GetObjectByTapPos();
        }
    }

    // クリックした場所のオブジェクトを取得
    private void GetObjectByTapPos()
    {// コマンド画面表示中は操作しない
        if (battleCommandUI != null &&
            battleCommandUI.commandPanel.activeSelf)
        {
            return;
        }
        if (Camera.main == null)
            return;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue()
        );

        worldPos.z = 0f;

        Collider2D[] hits = Physics2D.OverlapPointAll(worldPos);
        // 対象選択中の場合
        if (battleCommandUI.IsSelectingTarget())
        {
            TargetSelectMode mode =
                battleCommandUI.GetTargetSelectMode();
            // 範囲スキルの場合
            if (mode == TargetSelectMode.Skill &&
                battleCommandUI.IsSelectingArea())
            {
                foreach (Collider2D hit in hits)
                {
                    mapblock targetBlock =
                        hit.GetComponentInParent<mapblock>();

                    if (targetBlock != null)
                    {
                        // クリックしたマスが範囲内なら発動
                        battleCommandUI.SelectSkillArea(targetBlock);
                        return;
                    }
                }

                Debug.Log("範囲内のマスを選択してください。");
                return;
            }

            foreach (Collider2D hit in hits)
            {
                // 敵を探す
                Enemy targetEnemy =
                    hit.GetComponentInParent<Enemy>();

                if (targetEnemy != null)
                {
                    if (mode == TargetSelectMode.Attack)
                    {
                        battleStatusUI.UpdateEnemyStatus(targetEnemy);
                        battleCommandUI.SelectEnemy(targetEnemy);
                        return;
                    }

                    if (mode == TargetSelectMode.Skill &&
    battleCommandUI.CanSelectEnemy())
                    {
                        battleStatusUI.UpdateEnemyStatus(targetEnemy);
                        battleCommandUI.SelectSkillEnemy(targetEnemy);
                        return;
                    }
                }

                // 味方を探す
                chara targetChara =
                    hit.GetComponentInParent<chara>();

                if (targetChara != null &&
                    mode == TargetSelectMode.Skill &&
                    battleCommandUI.CanSelectAlly())
                {
                    battleCommandUI.SelectAlly(targetChara);
                    return;
                }
            }

            // 攻撃対象選択中に敵以外をクリックした場合
            if (mode == TargetSelectMode.Attack)
            {
                Debug.Log("攻撃選択をキャンセルしました。");

                battleCommandUI.CancelTargetSelection();

                // マスの強調表示を解除
                ClearSelection();

                // キャラクター選択前の状態に戻す
                player = null;
                moveState = MoveState.None;

                return;
            }

            Debug.Log("このキャラクターは対象にできません。");
            return;
        }

        // キャラクターを優先して探す
        foreach (Collider2D hit in hits)
        {
            chara targetChara = hit.GetComponentInParent<chara>();

            if (targetChara != null)
            {
                SelectPlayer(targetChara);
                return;
            }
        }
        // 敵キャラクターを探す
        foreach (Collider2D hit in hits)
        {
            Enemy targetEnemy =
                hit.GetComponentInParent<Enemy>();

            if (targetEnemy != null)
            {
                battleStatusUI.UpdateEnemyStatus(targetEnemy);
                Debug.Log(targetEnemy.enemyName + " を選択しました。");
                return;
            }
        }
        // キャラクターでなければマスを探す
        foreach (Collider2D hit in hits)
        {
            mapblock targetBlock = hit.GetComponentInParent<mapblock>();

            if (targetBlock != null)
            {
                SelectBlock(targetBlock);
                return;
            }
        }
    }

    // キャラクターを選択
    private void SelectPlayer(chara targetChara)
    {
        // スキルの対象選択中なら、味方を対象として選択
        if (battleCommandUI.IsSelectingTarget())
        {
            battleCommandUI.SelectAlly(targetChara);
            return;
        }
        if (!targetChara.gameObject.activeInHierarchy ||
            targetChara.currentHP <= 0f)
        {
            Debug.Log("このキャラクターは操作できません。");
            return;
        }
        // 行動済みなら操作できない
        if (targetChara.hasActed)
        {
            Debug.Log(targetChara.characterName + " は行動済みです。");
            return;
        }
        // 移動済みなら再移動させず、コマンド画面を表示
        if (targetChara.hasMoved && !targetChara.hasActed)
        {
            if (!targetChara.CanAct())
            {
                Debug.Log("ATBが満タンではありません。");
                return;
            }

            battleCommandUI.ShowCommand(targetChara);
            ClearSelection();
            player = null;
            moveState = MoveState.None;
            return;
        }


        if (player == targetChara)
        {
            // ATBが満タンでなければコマンドを表示しない
            if (!targetChara.CanAct())
            {
                Debug.Log("ATBが満タンではありません。");
                return;
            }
            // コマンド表示
            battleCommandUI.ShowCommand(targetChara);
            ClearSelection();
            player = null;
            moveState = MoveState.None;
            return;
        }

        // 前の選択表示を解除
        ClearSelection();

        player = targetChara;
        moveState = MoveState.CharacterSelected;

        Debug.Log(
            player.characterName + " を選択：" +
            player.xPos + ", " + player.yPos
        );

        // 現在位置のマスを表示
        mapblock currentBlock = GetBlockAt(player.xPos, player.yPos);

        if (currentBlock != null)
            currentBlock.SetSelectionMode(true);

        // 移動可能なマスを計算して表示
        CalculateMovableBlocks();

        battleStatusUI.UpdatePlayerStatus(targetChara);
    }

    // 移動可能なマスを計算
    private void CalculateMovableBlocks()
    {
        movableBlocks.Clear();

        if (player == null)
            return;

        mapblock[] allBlocks = FindObjectsOfType<mapblock>();

        Dictionary<Vector2Int, mapblock> blockMap =
            new Dictionary<Vector2Int, mapblock>();

        foreach (mapblock block in allBlocks)
        {
            Vector2Int pos = new Vector2Int(block.xPos, block.yPos);
            blockMap[pos] = block;
        }

        Vector2Int startPos = new Vector2Int(player.xPos, player.yPos);

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Dictionary<Vector2Int, int> distances =
            new Dictionary<Vector2Int, int>();

        queue.Enqueue(startPos);
        distances[startPos] = 0;

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            int distance = distances[current];

            if (distance >= player.moveRange)
                continue;

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = current + direction;

                if (distances.ContainsKey(next))
                    continue;

                if (!blockMap.TryGetValue(next, out mapblock nextBlock))
                    continue;

                // 通行できないマスは通れない
                if (!nextBlock.passable)
                    continue;

                // 他のキャラクターがいるマスは通れない
                if (IsOccupiedByOtherCharacter(next.x, next.y))
                    continue;

                distances[next] = distance + 1;
                queue.Enqueue(next);

                movableBlocks.Add(nextBlock);
                nextBlock.SetSelectionMode(true);
            }
        }

        Debug.Log("移動可能なマス：" + movableBlocks.Count);
    }

    // 他のキャラクターが指定座標にいるか

    private bool IsOccupiedByOtherCharacter(int x, int y)
    {
        // 味方キャラクターを確認
        chara[] allies = FindObjectsOfType<chara>();

        foreach (chara ally in allies)
        {
            if (ally == player)
                continue;

            if (!ally.gameObject.activeInHierarchy ||
                ally.currentHP <= 0f)
                continue;

            if (ally.xPos == x && ally.yPos == y)
                return true;
        }

        // 敵キャラクターを確認
        Enemy[] enemies =
            FindObjectsOfType<Enemy>();

        foreach (Enemy enemy in enemies)
        {
            if (!enemy.gameObject.activeInHierarchy ||
                enemy.currentHP <= 0)
                continue;

            if (enemy.xPos == x && enemy.yPos == y)
                return true;
        }

        return false;
    }


    // 指定座標のマスを取得
    private mapblock GetBlockAt(int x, int y)
    {
        mapblock[] blocks = FindObjectsOfType<mapblock>();

        foreach (mapblock block in blocks)
        {
            if (block.xPos == x && block.yPos == y)
                return block;
        }

        return null;
    }

    // 移動先の選択と移動確定
    private void SelectBlock(mapblock targetBlock)
    {
        Debug.Log("selectblock実行");
        if (moveState == MoveState.None || player == null)
        {
            Debug.Log("先にキャラクターを選択してください。");
            return;
        }

        // 現在位置と同じマスは移動先にしない
        if (player.xPos == targetBlock.xPos &&
            player.yPos == targetBlock.yPos)
        {
            Debug.Log("現在位置と同じマスです。");
            return;
        }

        // 移動可能範囲外なら選択できない
        if (!movableBlocks.Contains(targetBlock))
        {
            Debug.Log("そのマスには移動できません。");
            return;
        }
        if (IsOccupiedByOtherCharacter(
                  targetBlock.xPos,
                  targetBlock.yPos))
        {
            Debug.Log("他のキャラクターがいるため移動できません。");
            return;
        }
        Debug.Log("③ ATB判定を開始");
        //　ATBが満タンかどうか
        if (!player.CanMove())
        {
            Debug.Log("まだ移動できません");
            return;
        }
        // 同じ移動先をもう一度クリックしたら移動確定
        if (moveState == MoveState.BlockSelected &&
            selectedBlock == targetBlock)
        {
            // 行動したキャラクターを保持
            chara movedCharacter = player;

            // 移動
            movedCharacter.MovePosition(
                targetBlock.xPos,
                targetBlock.yPos
            );
            movedCharacter.hasMoved = true;

            Debug.Log(
                movedCharacter.characterName + " が移動：" +
                targetBlock.xPos + ", " + targetBlock.yPos
            );

            // 選択状態を解除
            ClearSelection();
            player = null;
            moveState = MoveState.None;

            // 戦闘コマンドを表示
            battleCommandUI.ShowCommand(movedCharacter);

            return;
        }

        // 前の移動先を解除
        if (selectedBlock != null)
            selectedBlock.SetSelectionMode(false);

        selectedBlock = targetBlock;
        selectedBlock.SetSelectionMode(true);

        moveState = MoveState.BlockSelected;

        Debug.Log(
            "移動先を仮選択：" +
            targetBlock.xPos + ", " + targetBlock.yPos +
            "（もう一度クリックで移動）"
        );
    }

    // 選択表示を解除
    private void ClearSelection()
    {
        mapblock[] blocks = FindObjectsOfType<mapblock>();

        foreach (mapblock block in blocks)
            block.SetSelectionMode(false);

        movableBlocks.Clear();
        selectedBlock = null;
    }
    public void ClearSkillSelection()
    {
        ClearSelection();
    }

    // 攻撃可能なマスを表示
    public void CalculateAttackBlocks(chara character)
    {
        if (character == null)
            return;

        Vector2Int[] attackDirections =
        {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

        foreach (Vector2Int direction in attackDirections)
        {
            for (int i = 1; i <= character.attackRange; i++)
            {
                int targetX = character.xPos + direction.x * i;
                int targetY = character.yPos + direction.y * i;

                mapblock block = GetBlockAt(targetX, targetY);

                if (block == null)
                    break;

                block.SetSelectionMode(true);
            }
        }

        Debug.Log("攻撃範囲を表示しました！");
    }
    public void CalculateSkillBlocks(chara character)
{
    // 既存の強調表示を解除
    ClearSelection();

    int centerX = character.xPos;
    int centerY = character.yPos;
    int range = character.skill.range;

    // 使用者を中心に範囲を計算
    for (int x = -range; x <= range; x++)
    {
        for (int y = -range; y <= range; y++)
        {
            // 使用者自身のマスは除外
            if (x == 0 && y == 0)
                continue;

            int targetX = centerX + x;
            int targetY = centerY + y;

            // 範囲外ならスキップ（斜めも含む正方形範囲）
            mapblock block = GetBlockAt(targetX, targetY);

            if (block != null)
            {
                block.SetSelectionMode(true);
            }
        }
    }
}
    // 戦闘終了判定
    private void CheckBattleEnd()
    {
        // スポーンが完了していなければ勝敗判定しない
        if (!isSpawnCompleted)
            return;
        chara[] allies = FindObjectsOfType<chara>();
        Enemy[] enemies = FindObjectsOfType<Enemy>();

        bool hasAliveAlly = false;
        bool hasAliveEnemy = false;

        // 生存している味方を確認
        foreach (chara ally in allies)
        {
            if (ally.gameObject.activeInHierarchy &&
                ally.currentHP > 0)
            {
                hasAliveAlly = true;
                break;
            }
        }

        // 生存している敵を確認
        foreach (Enemy enemy in enemies)
        {
            if (enemy.gameObject.activeInHierarchy &&
                enemy.currentHP > 0)
            {
                hasAliveEnemy = true;
                break;
            }
        }

        // 勝利
        if (!hasAliveEnemy)
        {
            isBattleEnded = true;
            Debug.Log("勝利！");
            SceneManager.LoadScene("winscene");
        }
        // 敗北
        else if (!hasAliveAlly)
        {
            isBattleEnded = true;
            Debug.Log("敗北...");
            SceneManager.LoadScene("losescene");
        }
    }
}
