using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class chara : MonoBehaviour
{
    [Header("初期位置")]
    public int initPos_X;
    public int initPos_Y;

    [HideInInspector]
    public int xPos;

    [HideInInspector]
    public int yPos;

    [Header("固有スキル")]
    public SkillData skill;
    private int currentSkillUses;

    [Header("キャラクターステータス")]
    public string characterName = "test";
    public int maxHP = 100;
    public int attackPower = 20;
    public int moveRange = 3;

    [Header("ATB設定")]
    public float atbMax = 100f;
    public float atbSpeed = 10f;

    [HideInInspector]
    public float currentHP;

    [HideInInspector]
    public float currentATB;

    [Header("ATB UI")]
    public ATBBarUI atbBarUI;

    public BattleStatusUI battleStatusUI;
    public bool isDefending = false;

    [Header("戦闘設定")]
    [Min(1)]
    public int attackRange = 1;
    [Header("行動管理")]
    public bool hasMoved = false;
    public bool hasActed = false;
    // キャラクターの初期化
    void Start()
    {
        currentHP = maxHP;
        currentATB = 0f;

        // 開始時にATBバーも0にする
        if (atbBarUI != null)
        {
            atbBarUI.UpdateBar(currentATB, atbMax);
        }

        // スキル使用回数を初期化
        if (skill != null)
        {
            currentSkillUses = skill.maxUses;
        }
    }

    // 指定したマスへ移動
    public void MovePosition(int targetXPos, int targetYPos)
    {
        Vector2 movePos = Vector2.zero;

        movePos.x = targetXPos - xPos;
        movePos.y = targetYPos - yPos;

        transform.position += (Vector3)movePos;

        xPos = targetXPos;
        yPos = targetYPos;
    }

    // ダメージ処理
    public void TakeDamage(int damage)
    {
        // 防御中なら受けるダメージを半減
        if (isDefending)
        {
            damage = Mathf.CeilToInt(damage / 2f);
        }
        currentHP -= damage;

        if (currentHP < 0f)
        {
            currentHP = 0f;
        }
        if (battleStatusUI != null)
        {
            battleStatusUI.UpdatePlayerHP();
        }
        Debug.Log(
            characterName + " HP：" +
            currentHP + " / " + maxHP
        );

        if (currentHP <= 0f)
        {
            Debug.Log(characterName + " は戦闘不能！");
            gameObject.SetActive(false);
        }
    }
    // HP回復処理
    public void Heal(int amount)
    {
        if (currentHP <= 0f)
            return;

        currentHP += amount;

        if (currentHP > maxHP)
        {
            currentHP = maxHP;
        }

        if (battleStatusUI != null)
        {
            battleStatusUI.UpdatePlayerHP();
        }

        Debug.Log(
            characterName + " HP：" +
            currentHP + " / " + maxHP
        );
    }
    // スキルを使用できるか
    public bool CanUseSkill()
    {
        return skill != null && currentSkillUses > 0;
    }

    // スキル使用回数を減らす
    public void UseSkill()
    {
        if (CanUseSkill())
        {
            currentSkillUses--;
        }
    }

    // 現在の使用回数を取得
    public int GetCurrentSkillUses()
    {
        return currentSkillUses;
    }
    void Update()
    {
        UpdateATB(Time.deltaTime);
    }

    // ATBゲージを進める
    public void UpdateATB(float deltaTime)
    {
        if (currentHP <= 0f)
        {
            return;
        }

        // 更新前のATBを保存
        float previousATB = currentATB;

        currentATB += atbSpeed * deltaTime;

        if (currentATB > atbMax)
        {
            currentATB = atbMax;

            if (isDefending)
            {
                isDefending = false;
                Debug.Log(characterName + " の防御状態が解除された！");
            }
        }

        // ATBが再び満タンになった瞬間に行動フラグをリセット
        if (previousATB < atbMax && currentATB >= atbMax && hasActed)
        {
            hasMoved = false;
            hasActed = false;

            Debug.Log(characterName + " が再び行動可能になった！");
        }

        // ATBゲージの更新
        if (atbBarUI != null)
        {
            atbBarUI.UpdateBar(currentATB, atbMax);
        }
    }
    // 行動可能かどうか
    public bool CanAct()
    {
        return currentHP > 0f && currentATB >= atbMax;
    }

    // ATBがたまっているか
    public bool CanMove()
    {
        return currentATB >= atbMax;
    }
    // 行動後にATBをリセット
    public void ResetATB()
    {
        currentATB = 0f;

        if (atbBarUI != null)
        {
            atbBarUI.UpdateBar(currentATB, atbMax);
        }
    }
}
