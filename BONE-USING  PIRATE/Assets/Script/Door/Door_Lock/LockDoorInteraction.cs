/*********************************************************************/
// * \file   LockDoorInteraction.cs
// * \brief  鍵付きドアを調べるためのクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;

/// <summary>
/// 鍵付きドアを調べるためのクラス
/// </summary>
[RequireComponent(typeof(LockDoorOnColor))]
public class LockDoorInteraction : Interactable
{
    //==========================================================
    // 変数宣言
    //==========================================================

    private LockDoorOnColor lockDoor;

    //==========================================================
    // 初期化
    //==========================================================

    private void Awake()
    {
        lockDoor = GetComponent<LockDoorOnColor>();
    }

    //==========================================================
    // インタラクト処理
    //==========================================================

    protected override void Interact()
    {
        if(lockDoor.IsOpen) { return; }

        /* 鍵を持っていない */
        if(!InventoryManager.Instance.HasKey(lockDoor.DoorColor))
        {
            Debug.Log("対応する鍵を持っていません");
            return;
        }

        /* 鍵を持っている */
        InventoryManager.Instance.UseKey(lockDoor.DoorColor);
        lockDoor.OpenDoor();
    }
}
