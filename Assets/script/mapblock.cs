using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mapblock : MonoBehaviour
{
    // 強調表示オブジェクト
    public GameObject selectionBlockObj;

    // ブロックデータ
    [HideInInspector]
    public int xPos;

    [HideInInspector]
    public int yPos;

    // 通行可能フラグ
    [Header("通行可能フラグ(trueなら通行可能である)")]
    public bool passable;

    void Start()
    {
        // 最初は選択表示をOFF
        SetSelectionMode(false);
    }

    /// <summary>
    /// ブロックの選択表示を切り替える
    /// </summary>
    public void SetSelectionMode(bool mode)
    {
        if (selectionBlockObj != null)
        {
            selectionBlockObj.SetActive(mode);
        }
    }
}