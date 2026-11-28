using UnityEditor;
using UnityEngine;

namespace SpriteTool
{
    /// <summary>
    /// SpriteRendererを受け取り、そのSpriteの四隅の座標を配列で返えすユーティリティクラス
    /// </summary>
    public static class SpriteCornerUtility
    {
        /// <summary>
        /// SpriteRendererの四隅のワールド座標を取得する
        /// </summary>
        public static Vector3[] GetWorldCorners(SpriteRenderer spriteRenderer)
        {
            //SpriteRendererからSpriteを取得
            Sprite sprite = spriteRenderer.sprite;

            // Spriteの境界情報を取得
            Bounds bounds = sprite.bounds;

            // 四隅のローカル座標を取得
            Vector3 bottomLeft = new Vector3
            (
                -bounds.extents.x,
                -bounds.extents.y,
                0f
            );

            Vector3 topLeft = new Vector3
            (
                -bounds.extents.x,
                bounds.extents.y,
                0f
            );

            Vector3 topRight = new Vector3
            (
                bounds.extents.x,
                bounds.extents.y,
                0f
            );

            Vector3 bottomRight = new Vector3
            (
                bounds.extents.x,
                -bounds.extents.y,
                0f
            );

            // ローカル座標をワールド座標に変換
            return new Vector3[]
            {
                spriteRenderer.transform.TransformPoint(bottomLeft),
                spriteRenderer.transform.TransformPoint(topLeft),
                spriteRenderer.transform.TransformPoint(topRight),
                spriteRenderer.transform.TransformPoint(bottomRight)
            };

        }

    }
}