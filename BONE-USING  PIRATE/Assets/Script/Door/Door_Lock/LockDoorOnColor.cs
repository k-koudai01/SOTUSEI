/*********************************************************************/
// * \file   LockDoorOnColor.cs
// * \brief  色に応じた鍵付きドアの処理を行うクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;

/// <summary>
/// 色に応じた鍵付きドアの処理を行うクラス
/// </summary>
[RequireComponent(typeof(SceneChange))]
public class LockDoorOnColor : MonoBehaviour, IActivatable
{
    //==================================================================
    // 変数
    //==================================================================

    [Header("ドアの設定")]

    [SerializeField]
    private KeyColor needKeyColor = KeyColor.Red;

    [SerializeField]
    private bool requiresKey = true;

    private bool isOpen = false;

    private SceneChange sceneChange;

    //==================================================================
    // プロパティ
    //==================================================================

    public KeyColor NeedKeyColor => needKeyColor;

    public bool RequiresKey => requiresKey;

    public bool IsOpen => isOpen;

    //==================================================================
    // 初期化  
    //==================================================================

    private void Start()
    {
        sceneChange = GetComponent<SceneChange>();
    }

    //==================================================================
    // ドアを開く処理
    //==================================================================

    public void OpenDoor()
    {
        if(isOpen) { return; }

        //Debug.Log($"{gameObject.name}のドアが開きました");

        isOpen = true;

        if(!RequiresKey) { EnterDoor(); }
    }

    //==================================================================
    // ドアに入る処理
    //==================================================================

    public void EnterDoor()
    {
        if(!isOpen) { return; }

        Debug.Log($"{gameObject.name}のドアに入りました");

        sceneChange.ChangeScene(sceneChange.SceneName);
    }

    //==================================================================
    // アクティベート処理
    //==================================================================

    public void Activate()
    { 
        OpenDoor();
    }
}
