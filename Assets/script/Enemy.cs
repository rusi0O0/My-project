using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("敵の基本情報")]
    public string enemyName = "ゴブリン";

    [Header("戦闘ステータス")]
    public int maxHP = 60;
    public int attackPower = 12;
    public int defensePower = 3;
    public int moveRange = 2;

    [Header("ATB設定")]
    public float atbMax = 100f;
    public float atbSpeed = 8f;

    [Header("初期位置")]
    public int initPos_X;
    public int initPos_Y;
    [Header("スキル設定")]
    public SkillData skill;
    [Range(0f, 100f)]
    public float skillUseChance = 30f;
    [HideInInspector]
    public int currentSkillUses;

    [HideInInspector]
    public int xPos;

    [HideInInspector]
    public int yPos;

    [HideInInspector]
    public int currentHP;

    [HideInInspector]
    public float currentATB;
    // 指定座標に他のキャラクターがいるか確認

    [Header("ATB UI")]
    public ATBBarUI atbBarUI;
    private bool IsOccupied(int x, int y)
    {
        chara[] allies = FindObjectsOfType<chara>();

        foreach (chara ally in allies)
        {
            if (!ally.gameObject.activeInHierarchy)
                continue;

            if (ally.xPos == x && ally.yPos == y)
                return true;
        }

        Enemy[] enemies =
            FindObjectsOfType<Enemy>();

        foreach (Enemy enemy in enemies)
        {
            if (enemy == this ||
                !enemy.gameObject.activeInHierarchy)
                continue;

            if (enemy.xPos == x && enemy.yPos == y)
                return true;
        }

        return false;
    }

    void Start()
    {
        currentHP = maxHP;
        currentATB = 0f;
        if (skill != null)
        {
            currentSkillUses = skill.maxUses;
        }
    }


    void Update()
    {
        UpdateATB(Time.deltaTime);
        if (atbBarUI != null)
        {
            atbBarUI.UpdateBar(currentATB, atbMax);
        }

        if (CanAct())
        {
            chara target = FindNearestPlayer();

            if (target != null)
            {
                // 先にスキル使用を判定
                if (TryUseSkill(target))
                {
                    return;
                }
                // プレイヤーとの距離を計算
                int distance =
                    Mathf.Abs(target.xPos - xPos) +
                    Mathf.Abs(target.yPos - yPos);

                // 隣接している場合は攻撃
                if (distance == 1)
                {
                    AttackPlayer(target);
                }
                // 隣接していない場合は移動
                else
                {
                    MoveTowardPlayer(target);
                }
                ResetATB();
            }
        }

}
    private bool TryUseSkill(chara target)
    {
        if (skill == null || currentSkillUses <= 0 || target == null)
            return false;

        // スキル対象が射程内か確認
        int dx = Mathf.Abs(target.xPos - xPos);
        int dy = Mathf.Abs(target.yPos - yPos);

        bool inRange;

        if (skill.selectType == SkillSelectType.Area)
        {
            // 範囲スキル：正方形範囲
            inRange = dx <= skill.range && dy <= skill.range;
        }
        else
        {
            // 単体スキル：マンハッタン距離
            inRange = dx + dy <= skill.range;
        }

        if (!inRange)
            return false;

        // ランダムで使用するか決定
        if (Random.Range(0f, 100f) >= skillUseChance)
            return false;

        // 現段階ではプレイヤー側へのダメージスキルを実装
        if (skill.targetType == SkillTarget.Enemy ||
            skill.targetType == SkillTarget.Both)
        {
            if (skill.effectType == SkillEffect.Damage)
            {
                if (skill.selectType == SkillSelectType.Area)
                {
                    // 範囲内の味方全員に攻撃
                    chara[] allies = FindObjectsOfType<chara>();

                    foreach (chara ally in allies)
                    {
                        if (ally == null || !ally.gameObject.activeInHierarchy)
                            continue;

                        int distanceX = Mathf.Abs(ally.xPos - xPos);
                        int distanceY = Mathf.Abs(ally.yPos - yPos);

                        if (distanceX <= skill.range &&
                            distanceY <= skill.range)
                        {
                            ally.TakeDamage(skill.power);
                        }
                    }
                }
                else
                {
                    target.TakeDamage(skill.power);
                }
            }
        }

        currentSkillUses--;

        Debug.Log(enemyName + " がスキル「" + skill.skillName + "」を使用した！");

        ResetATB();
        return true;
    }
    public bool CanUseSkill()
    {
        return skill != null && currentSkillUses > 0;
    }

    public void UseSkill()
    {
        if (CanUseSkill())
        {
            currentSkillUses--;
        }
    }

    // 指定位置へ移動
    public void MovePosition(int targetX, int targetY)
    {
        transform.position = new Vector3(targetX, targetY, 0f);

        xPos = targetX;
        yPos = targetY;
    }

    // ダメージを受ける
    public void TakeDamage(int damage)
    {
        // 防御力を差し引いたダメージを計算
        int actualDamage = damage - defensePower;

        // 最低ダメージは1
        if (actualDamage < 1)
            actualDamage = 1;

        currentHP -= actualDamage;

        if (currentHP < 0)
            currentHP = 0;

        Debug.Log(
            enemyName + " は " + actualDamage + " のダメージを受けた！"
        );

        Debug.Log(
            enemyName + " HP：" +
            currentHP + " / " + maxHP
        );

        if (currentHP <= 0)
        {
            Debug.Log(enemyName + " は倒れた！");
            gameObject.SetActive(false);
        }
    }

    // ATBゲージを進める

    public void UpdateATB(float deltaTime)
    {
        if (currentHP <= 0)
        {
            return;
        }

        currentATB += atbSpeed * deltaTime;

        if (currentATB > atbMax)
        {
            currentATB = atbMax;
        }

        if (atbBarUI != null)
        {
            atbBarUI.UpdateBar(currentATB, atbMax);
        }
    }

    // 行動可能か判定
    public bool CanAct()
    {
        return currentHP > 0 && currentATB >= atbMax;
    }
    // 最も近いプレイヤーを探す
    private chara FindNearestPlayer()
    {
        chara[] allies = FindObjectsOfType<chara>();

        chara nearestPlayer = null;
        int shortestDistance = int.MaxValue;

        foreach (chara ally in allies)
        {
            // 戦闘不能や無効化されたキャラクターは無視
            if (!ally.gameObject.activeInHierarchy)
            {
                continue;
            }

            // マス目上の距離を計算
            int distance =
                Mathf.Abs(ally.xPos - xPos) +
                Mathf.Abs(ally.yPos - yPos);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestPlayer = ally;
            }
        }

        return nearestPlayer;
    }

    private void MoveTowardPlayer(chara target)
    {
        if (target == null)
        {
            return;
        }

        int bestX = xPos;
        int bestY = yPos;
        int shortestDistance =
            Mathf.Abs(target.xPos - xPos) +
            Mathf.Abs(target.yPos - yPos);

        // 移動範囲内のマスを調べる
        for (int x = -moveRange; x <= moveRange; x++)
        {
            for (int y = -moveRange; y <= moveRange; y++)
            {
                // 移動距離が範囲を超えるマスは無視
                if (Mathf.Abs(x) + Mathf.Abs(y) > moveRange)
                {
                    continue;
                }

                int checkX = xPos + x;
                int checkY = yPos + y;

                // 現在位置は候補から除外
                if (checkX == xPos && checkY == yPos)
                {
                    continue;
                }

                // 他のキャラクターがいるマスは移動できない
                if (IsOccupied(checkX, checkY))
                {
                    continue;
                }

                int distance =
                    Mathf.Abs(target.xPos - checkX) +
                    Mathf.Abs(target.yPos - checkY);

                // 今よりターゲットに近づけるマスなら候補にする
                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    bestX = checkX;
                    bestY = checkY;
                }
            }
        }

        // 移動先が見つかった場合のみ移動
        if (bestX != xPos || bestY != yPos)
        {
            MovePosition(bestX, bestY);

            Debug.Log(
                enemyName + " が (" +
                bestX + ", " + bestY + ") に移動した"
            );
        }
        else
        {
            Debug.Log(enemyName + " は移動できるマスがない");
        }
    }
    // プレイヤーを攻撃する
    private void AttackPlayer(chara target)
    {
        if (target == null)
        {
            return;
        }

        target.TakeDamage(attackPower);

        Debug.Log(
            enemyName + " が " +
            target.characterName + " を攻撃した！"
        );
    }

    // 行動後にATBをリセット
    public void ResetATB()
    {
        currentATB = 0f;
    }
}
