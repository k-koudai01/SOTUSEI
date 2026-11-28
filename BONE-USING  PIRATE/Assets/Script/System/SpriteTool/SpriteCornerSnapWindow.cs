using UnityEngine;
using UnityEditor;

namespace SpriteTool
{
    public class SpriteCornerSnapWindow : EditorWindow
    {
        //==================================================
        // 変数
        //==================================================

        private float snapDistance = 1.0f;

        //==================================================
        // ウィンドウの表示
        //==================================================

        [MenuItem("Tools/Sprite Corner Snap")]
        public static void ShowWindow()
        {
            GetWindow<SpriteCornerSnapWindow>("Sprite Corner Snap");
        }

        //==================================================
        // ウィンドウの描画
        //==================================================

        private void OnGUI()
        {
            // ウィンドウのタイトル
            GUILayout.Label("Sprite Corner Snap", EditorStyles.boldLabel);

            // 数値入力欄を表示する
            snapDistance = EditorGUILayout.FloatField
            (
                "Snap Distance",
                snapDistance
            );

            // 余白の追加
            EditorGUILayout.Space();

            // ボタンを表示する
            if(GUILayout.Button("Snap Selected Objects"))
            {
                // 選択されているオブジェクトを取得する
                // HierarchyやSceneビューで現在選択されているGameObjectを取得する
                GameObject[] selectedObjects = Selection.gameObjects;

                SpriteCornerSnapper.TrySnapSelected
                (
                    selectedObjects,
                    snapDistance
                );
            }
        }
    }
}