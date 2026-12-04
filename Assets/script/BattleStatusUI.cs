using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleStatusUI : MonoBehaviour
{

    [Header("プレイヤーUI")]
    public GameObject playerPanel;
    public TMP_Text playerNameText;
    public TMP_Text playerHPText;
    public Image playerHPFill;

    [Header("敵UI")]
    public GameObject enemyPanel;
    public TMP_Text enemyNameText;
    public TMP_Text enemyHPText;
    public Image enemyHPFill;

    private chara currentPlayer;
    private Enemy currentEnemy;
    [Header("スキル情報UI")]
    public GameObject skillInfoPanel;
    public TMP_Text skillNameText;
    public TMP_Text skillDescriptionText;
    public TMP_Text skillUsesText;
    [Header("敵スキル情報UI")]
    public GameObject enemySkillInfoPanel;
    public TMP_Text enemySkillNameText;
    public TMP_Text enemySkillDescriptionText;
    public TMP_Text enemySkillUsesText;
    void Start()
    {
        playerPanel.SetActive(false);
        enemyPanel.SetActive(false);
        skillInfoPanel.SetActive(false);
        if (enemySkillInfoPanel != null)
        {
            enemySkillInfoPanel.SetActive(false);
        }
    }

    // プレイヤー情報を更新
    public void UpdatePlayerStatus(chara player)
    {
        if (player == null) return;

        currentPlayer = player;
        playerPanel.SetActive(true);

        playerNameText.text = player.characterName;
        UpdatePlayerHP();
    }

    // 敵情報を更新
    public void UpdateEnemyStatus(Enemy enemy)
    {
        if (enemy == null) return;

        currentEnemy = enemy;
        enemyPanel.SetActive(true);

        enemyNameText.text = enemy.enemyName;
        UpdateEnemyHP();
        ShowEnemySkillInfo(enemy);
    }

    // プレイヤーHP更新
    public void UpdatePlayerHP()
    {
        if (currentPlayer == null) return;

        playerHPText.text =
            currentPlayer.currentHP + " / " + currentPlayer.maxHP;

        playerHPFill.fillAmount =
            Mathf.Clamp01(currentPlayer.currentHP / currentPlayer.maxHP);
    }

    // 敵HP更新
    public void UpdateEnemyHP()
    {
        if (currentEnemy == null) return;

        enemyHPText.text =
            currentEnemy.currentHP + " / " + currentEnemy.maxHP;

        enemyHPFill.fillAmount =
            Mathf.Clamp01((float)currentEnemy.currentHP / currentEnemy.maxHP);
    }
    // スキル情報を表示
    public void ShowSkillInfo(chara player)
    {
        if (player == null || player.skill == null)
            return;

        skillInfoPanel.SetActive(true);

        skillNameText.text = player.skill.skillName;
        skillDescriptionText.text = player.skill.description;

        skillUsesText.text =
            "Uses: " +
            player.GetCurrentSkillUses() +
            " / " +
            player.skill.maxUses;
    }

    // スキル情報を非表示
    public void HideSkillInfo()
    {
        skillInfoPanel.SetActive(false);
    }
    public void UpdateSkillUses(chara player)
    {
        if (player == null || player.skill == null)
            return;

        skillUsesText.text =
            player.GetCurrentSkillUses() +
            " / " +
            player.skill.maxUses;
    }
    //敵のスキル情報
    public void ShowEnemySkillInfo(Enemy enemy)
    {
        if (enemy == null || enemySkillInfoPanel == null)
            return;

        enemySkillInfoPanel.SetActive(true);

        if (enemy.skill == null)
        {
            enemySkillNameText.text = "スキルなし";
            enemySkillDescriptionText.text = "";
            enemySkillUsesText.text = "";
            return;
        }

        enemySkillNameText.text = enemy.skill.skillName;

        enemySkillDescriptionText.text =
            enemy.skill.description;

        enemySkillUsesText.text =
            enemy.currentSkillUses + " / " +
            enemy.skill.maxUses;
    }
}