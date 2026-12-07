using UnityEngine;
using UnityEngine.UI;

namespace PokemonGame
{
    // グレースケール設定
    public class GrayscaleManager : MonoBehaviour
    {
        [Header("マップオブジェクト（Renderer）")]
        [SerializeField] private Renderer[] grayscaleObjects;

        [Header("マップオブジェクトの元のマテリアル")]
        [SerializeField] private Material[] originalMaterials;

        [Header("Canvas UI（Imageなど）")]
        [SerializeField] private Graphic[] grayscaleUIObjects;

        [Header("Canvas UIの元のマテリアル")]
        [SerializeField] private Material[] originalUIMaterials;

        private bool grayscaleDisabled = false;

        private void Start()
        {
            // 保存されている累計撃破数を確認
            int defeatedCount = PlayerPrefs.GetInt("DefeatedCount", 0);

            Debug.Log("現在の累計撃破数: " + defeatedCount);

            // すでに5体以上倒していたら解除
            //if (defeatedCount >= 1) // デバック用
            if (defeatedCount >= 5)
            {
                DisableGrayscale();
            }
        }

        public void EnemyDefeated()
        {
            // BattleSystem側で保存された撃破数を取得
            int defeatedCount = PlayerPrefs.GetInt("DefeatedCount", 0);

            Debug.Log("現在の累計撃破数: " + defeatedCount);

            if (defeatedCount >= 5)
            {
                DisableGrayscale();
            }
        }

        private void DisableGrayscale()
        {
            if (grayscaleDisabled) return;

            // ========================================
            // マップオブジェクトのグレースケール解除
            // ========================================

            for (int i = 0; i < grayscaleObjects.Length; i++)
            {
                if (grayscaleObjects[i] == null)
                    continue;

                int materialIndex =
                    originalMaterials.Length == 1 ? 0 : i;

                if (materialIndex < originalMaterials.Length &&
                    originalMaterials[materialIndex] != null)
                {
                    grayscaleObjects[i].sharedMaterial =
                        originalMaterials[materialIndex];
                }
            }

            // ========================================
            // Canvas UIのグレースケール解除
            // ========================================

            for (int i = 0; i < grayscaleUIObjects.Length; i++)
            {
                if (grayscaleUIObjects[i] == null)
                    continue;

                int materialIndex =
                    originalUIMaterials.Length == 1 ? 0 : i;

                if (materialIndex < originalUIMaterials.Length &&
                    originalUIMaterials[materialIndex] != null)
                {
                    grayscaleUIObjects[i].material =
                        originalUIMaterials[materialIndex];
                }
            }

            grayscaleDisabled = true;

            Debug.Log("5体撃破を確認：グレースケールを解除しました");
        }
    }
}