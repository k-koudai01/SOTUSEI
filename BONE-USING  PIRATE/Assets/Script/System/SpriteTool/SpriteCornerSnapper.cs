using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace SpriteTool
{
    public static class SpriteCornerSnapper
    {
        //==================================================
        // スナップ処理
        //==================================================

        public static void TrySnapSelected(GameObject[] selectedObjects, float snapDistance)
        {
            // 選択されたオブジェクトが存在するか確認
            if(selectedObjects == null || selectedObjects.Length == 0)
            {
                Debug.LogWarning("スナップするオブジェクトが選択されていません");
                return;
            }

            //==================================================
            // スナップ対象の取得
            //==================================================

            // Scene内のSpriteRendererをすべて取得
            SpriteRenderer[] allRenderers =
                Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);

            // 選択中のオブジェクトを除いたスナップ対象を格納
            List<SpriteRenderer> targetRenderers = new List<SpriteRenderer>();

            foreach(SpriteRenderer renderer in allRenderers)
            {
                if(!renderer.gameObject.activeInHierarchy) continue;
                if(renderer.sprite == null) continue;

                bool isSelected = false;

                foreach(GameObject selected in selectedObjects)
                {
                    // 選択オブジェクト自身、またはその子オブジェクトを除外
                    if(renderer.transform.IsChildOf(selected.transform) ||
                        renderer.gameObject == selected)
                    {
                        isSelected = true;
                        break;
                    }
                }

                if(!isSelected)
                {
                    targetRenderers.Add(renderer);
                }
            }

            //==================================================
            // スナップ処理
            //==================================================

            int snapCount = 0;

            foreach(GameObject selected in selectedObjects)
            {
                SpriteRenderer selectedRenderer =
                    selected.GetComponentInChildren<SpriteRenderer>();

                if(selectedRenderer == null || selectedRenderer.sprite == null)
                    continue;

                // 選択オブジェクトの四隅のワールド座標を取得
                Vector3[] selectedCorners =
                    SpriteCornerUtility.GetWorldCorners(selectedRenderer);

                float closestDistance = snapDistance;
                Vector3 bestOffset = Vector3.zero;
                bool found = false;

                foreach(SpriteRenderer target in targetRenderers)
                {
                    // スナップ先の四隅のワールド座標を取得
                    Vector3[] targetCorners =
                        SpriteCornerUtility.GetWorldCorners(target);

                    foreach(Vector3 selectedCorner in selectedCorners)
                    {
                        foreach(Vector3 targetCorner in targetCorners)
                        {
                            // 選択側とスナップ先の頂点間の距離を計算
                            float distance =
                                Vector2.Distance(selectedCorner, targetCorner);

                            // 現在の最短距離より近ければ、移動量を更新
                            if(distance < closestDistance)
                            {
                                closestDistance = distance;
                                bestOffset = targetCorner - selectedCorner;
                                found = true;
                            }
                        }
                    }
                }

                // 最も近い頂点が見つかった場合に移動
                if(found)
                {
                    // Undoで元の位置に戻せるよう、変更前の状態を記録
                    Undo.RecordObject(selected.transform, "Sprite Corner Snap");

                    selected.transform.position += bestOffset;

                    snapCount++;
                }
            }

            Debug.Log($"{snapCount}個のオブジェクトをスナップしました。");
        }
    }
}