using UnityEngine;

public class BattleCommandUI : MonoBehaviour
{
    [Header("コマンド画面")]
    public GameObject commandPanel;
    public GameManager gameManager;
    public BattleStatusUI battleStatusUI;

    public bool IsSelectingTarget()
    {
        return isSelectingTarget;
    }
    public bool IsSelectingArea()
    {
        return currentCharacter != null &&
               currentCharacter.skill != null &&
               currentCharacter.skill.selectType == SkillSelectType.Area;
    }
    private TargetSelectMode targetSelectMode = TargetSelectMode.None;
    // 攻撃可能な距離か判定
    private bool CanAttack(Enemy enemy)
    {
        int distance =
            Mathf.Abs(currentCharacter.xPos - enemy.xPos) +
            Mathf.Abs(currentCharacter.yPos - enemy.yPos);

        return distance <= currentCharacter.attackRange
            && distance > 0;
    }
    public enum TargetSelectMode
    {
        None,
        Attack,
        Skill
    }

    // 現在コマンドを選択しているキャラクター
    private chara currentCharacter;
    private bool isSelectingTarget = false;
    void Start()
    {
        // 最初は非表示
        commandPanel.SetActive(false);
    }

    // コマンド画面を表示
    public void ShowCommand(chara character)
    {
        currentCharacter = character;
        commandPanel.SetActive(true);

        Debug.Log(character.characterName + " の戦闘コマンド");
    }

    // コマンド画面を閉じる
    public void HideCommand()
    {
        commandPanel.SetActive(false);
        currentCharacter = null;
    }

    //待機コマンド
    public void SelectWait()
    {
        if (currentCharacter == null)
        {
            Debug.Log("キャラクターが設定されていません。");
            return;
        }

        Debug.Log(currentCharacter.characterName + " は待機した。");

        // ATBをリセット
        currentCharacter.hasActed = true;
        currentCharacter.ResetATB();

        // コマンド画面を閉じる
        HideCommand();
    }

    // 攻撃コマンド
    public void SelectAttack()
    {
        Debug.Log("currentCharacter: " + currentCharacter);
        Debug.Log("commandPanel: " + commandPanel);
        Debug.Log("gameManager: " + gameManager);

        if (currentCharacter == null || commandPanel == null || gameManager == null)
        {
            Debug.LogError("必要な参照が設定されていません！");
            return;
        }

        Debug.Log("攻撃する敵を選択してください。");

        isSelectingTarget = true;
        targetSelectMode = TargetSelectMode.Attack;
        commandPanel.SetActive(false);

        gameManager.CalculateAttackBlocks(currentCharacter);
    }

    public void SelectDefend()
    {
        if (currentCharacter == null)
        {
            return;
        }

        currentCharacter.isDefending = true;
        currentCharacter.hasActed = true;
        currentCharacter.ResetATB();

        Debug.Log(currentCharacter.characterName + " は防御した！");

        HideCommand();
    }

    // スキル選択
    public void SelectSkill()
    {
        if (currentCharacter == null)
            return;

        // スキルが設定されているか確認
        if (!currentCharacter.CanUseSkill())
        {
            Debug.Log("スキルを使用できません。");
            return;
        }

        Debug.Log(
            currentCharacter.characterName +
            " のスキル：" +
            currentCharacter.skill.skillName
        );

        isSelectingTarget = true;
        targetSelectMode = TargetSelectMode.Skill;

        // 左側UIの情報表示
        battleStatusUI.ShowSkillInfo(currentCharacter);

        commandPanel.SetActive(false);

        // 範囲スキルなら範囲を強調表示
        if (currentCharacter.skill.selectType == SkillSelectType.Area)
        {
            gameManager.CalculateSkillBlocks(currentCharacter);
        }
    }

    // 敵を選択する処理
    public void SelectEnemy(Enemy enemy)
    {
        if (!isSelectingTarget || currentCharacter == null)
            return;

        if (enemy == null || !enemy.gameObject.activeInHierarchy)
            return;

        // 攻撃可能な距離か確認
        if (!CanAttack(enemy))
        {
            Debug.Log("敵が攻撃範囲外です。");
            return;
        }

        // ダメージ処理
        enemy.TakeDamage(currentCharacter.attackPower);

        Debug.Log(currentCharacter.characterName
            + " が " + enemy.enemyName + " を攻撃した！");
        currentCharacter.hasActed = true;
        // ATBをリセット
        currentCharacter.ResetATB();

        Debug.Log(currentCharacter.characterName
            + " は " + enemy.enemyName + " を攻撃対象に選択した！");

        // 対象選択を終了
        isSelectingTarget = false;

        // コマンド画面を閉じる
        HideCommand();
    }
    // 味方を選択
    public void SelectAlly(chara ally)
    {
        if (!isSelectingTarget ||
            targetSelectMode != TargetSelectMode.Skill)
            return;

        if (!CanSelectAlly())
        {
            Debug.Log("このスキルは味方を対象にできません。");
            return;
        }

        if (ally == null ||
            !ally.gameObject.activeInHierarchy ||
            ally.currentHP <= 0f)
            return;

        ExecuteSkill(ally);
    }
    public TargetSelectMode GetTargetSelectMode()
    {
        return targetSelectMode;
    }
    // 敵をスキル対象にできるか
    public bool CanSelectEnemy()
    {
        if (currentCharacter == null ||
            currentCharacter.skill == null)
            return false;

        SkillTarget target = currentCharacter.skill.targetType;

        return target == SkillTarget.Enemy ||
               target == SkillTarget.Both;
    }

    // 味方をスキル対象にできるか
    public bool CanSelectAlly()
    {
        if (currentCharacter == null ||
            currentCharacter.skill == null)
            return false;

        SkillTarget target = currentCharacter.skill.targetType;

        return target == SkillTarget.Ally ||
               target == SkillTarget.Both;
    }
    //スキルが使用できる座標か
    public void SelectSkillArea(mapblock targetBlock)
    {
        if (currentCharacter == null || targetBlock == null)
            return;

        if (!currentCharacter.CanUseSkill())
            return;

        SkillData skill = currentCharacter.skill;

        // 使用者の現在位置を取得
        int centerX = currentCharacter.xPos;
        int centerY = currentCharacter.yPos;

        // クリックしたマスが範囲内か確認
        int distanceX = Mathf.Abs(targetBlock.xPos - centerX);
        int distanceY = Mathf.Abs(targetBlock.yPos - centerY);

        if (distanceX > skill.range || distanceY > skill.range)
        {
            Debug.Log("範囲外のマスです。");
            return;
        }

        // 範囲内の敵全員にダメージ
        foreach (Enemy enemy in FindObjectsOfType<Enemy>())
        {
            if (enemy == null || !enemy.gameObject.activeInHierarchy)
                continue;

            int dx = Mathf.Abs(enemy.xPos - centerX);
            int dy = Mathf.Abs(enemy.yPos - centerY);

            if (dx <= skill.range && dy <= skill.range)
            {
                if (skill.targetType == SkillTarget.Enemy ||
                    skill.targetType == SkillTarget.Both)
                {
                    enemy.TakeDamage(skill.power);
                }
            }
        }

        currentCharacter.UseSkill();

        // 使用回数を即時更新
        battleStatusUI.UpdateSkillUses(currentCharacter);

        currentCharacter.hasActed = true;
        currentCharacter.ResetATB();

        // 範囲表示を解除
        gameManager.ClearSkillSelection();

        isSelectingTarget = false;
        targetSelectMode = TargetSelectMode.None;

        HideCommand();
    }
    // スキルを実行
    private void ExecuteSkill(chara ally)
    {
        if (currentCharacter == null ||
            !currentCharacter.CanUseSkill())
            return;

        SkillData skill = currentCharacter.skill;

        // 回復スキル
        if (skill.effectType == SkillEffect.Heal)
        {
            ally.Heal(skill.power);
        }

        // ダメージスキル
        else if (skill.effectType == SkillEffect.Damage)
        {
            ally.TakeDamage(skill.power);
        }

        // 使用回数を消費
        currentCharacter.UseSkill();
        battleStatusUI.UpdateSkillUses(currentCharacter);

        Debug.Log(
            currentCharacter.characterName + " が " +
            skill.skillName + " を使用！"
        );

        currentCharacter.hasActed = true;
        currentCharacter.ResetATB();

        isSelectingTarget = false;
        targetSelectMode = TargetSelectMode.None;

        HideCommand();
    }
    // 敵にスキルを実行
    private void ExecuteSkill(Enemy enemy)
    {
        if (currentCharacter == null ||
            !currentCharacter.CanUseSkill())
            return;

        SkillData skill = currentCharacter.skill;

        if (skill.effectType == SkillEffect.Damage)
        {
            enemy.TakeDamage(skill.power);
        }
        else
        {
            Debug.Log("敵への回復スキルは現在未対応です。");
            return;
        }

        currentCharacter.UseSkill();
        battleStatusUI.UpdateSkillUses(currentCharacter);

        Debug.Log(
            currentCharacter.characterName + " が " +
            skill.skillName + " を使用！"
        );

        currentCharacter.hasActed = true;
        currentCharacter.ResetATB();

        isSelectingTarget = false;
        targetSelectMode = TargetSelectMode.None;

        HideCommand();
    }
    public void SelectSkillEnemy(Enemy enemy)
    {
        if (!isSelectingTarget ||
            targetSelectMode != TargetSelectMode.Skill)
            return;

        if (!CanSelectEnemy())
            return;

        if (enemy == null ||
            !enemy.gameObject.activeInHierarchy)
            return;

        ExecuteSkill(enemy);
    }
    // 攻撃対象の選択をキャンセル
    public void CancelTargetSelection()
    {
        isSelectingTarget = false;
        targetSelectMode = TargetSelectMode.None;

        HideCommand();
    }
}