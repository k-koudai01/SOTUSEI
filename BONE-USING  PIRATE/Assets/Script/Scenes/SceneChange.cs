/*********************************************************************/
// * \file   SceneChange.cs
// * \brief  シーン遷移クラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// シーン遷移クラス
/// </summary>
public class SceneChange : MonoBehaviour
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    // 遷移先のシーン名をInspectorで設定できるようにする
    [SerializeField]
    private string sceneName;

    [Tooltip("トリガー進入時にシーン遷移を行うかどうか")]
    [SerializeField]
    private bool isRequireTriggerEnter = true;

    //===================================================================== 
    // プロパティ
    //=====================================================================

    public string SceneName => sceneName;

    //=====================================================================
    // シーン遷移処理
    //=====================================================================

    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    //=====================================================================
    // 衝突時の処理
    //=====================================================================

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!isRequireTriggerEnter) { return; }

        // プレイヤーと衝突した場合にシーンを変更する
        if (collision.gameObject.CompareTag("Player"))
        {
            ChangeScene(sceneName);
        }
    }
}
