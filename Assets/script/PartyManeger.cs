using System.Collections.Generic;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance;

    [Header("パーティ設定")]
    public int maxPartyCount = 4;
    [Header("テスト用キャラクター")]
    public GameObject[] testCharacterPrefabs;

    // パーティに所属するキャラクターのプレハブ
    public List<GameObject> partyMembers = new List<GameObject>();

    private void Awake()
    {
        // シングルトン化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        foreach (GameObject prefab in testCharacterPrefabs)
        {
            AddCharacter(prefab);
        }
    }

    // キャラクターをパーティに追加
    public bool AddCharacter(GameObject characterPrefab)
    {
        if (characterPrefab == null)
            return false;

        if (partyMembers.Count >= maxPartyCount)
        {
            Debug.Log("パーティが最大人数です！");
            return false;
        }

        partyMembers.Add(characterPrefab);

        Debug.Log(characterPrefab.name + "をパーティに追加しました！");
        return true;
    }

    // パーティ人数を取得
    public int GetPartyCount()
    {
        return partyMembers.Count;
    }
}