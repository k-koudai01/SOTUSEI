/*********************************************************************/
// * \file   Fps.cs
// * \brief  FPSを固定するためのクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;

/// <summary>
/// FPS固定クラス
/// </summary>
public class Fps : MonoBehaviour
{
    void Start()
    {
        const int FPS = 60;

        QualitySettings.vSyncCount = 0;

        Application.targetFrameRate = FPS;
    }
}
