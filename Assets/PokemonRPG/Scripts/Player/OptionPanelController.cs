using UnityEngine;
using UnityEngine.InputSystem;

namespace PokemonGame
{
    public class OptionPanelController : MonoBehaviour
    {
        [SerializeField] private GameObject optionPanel;

        private void Update()
        {
            bool optionPressed = false;

            // ----------------------------------------
            // PC：Escキー
            // ----------------------------------------

            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                optionPressed = true;
            }

            // ----------------------------------------
            // コントローラー：Selectボタン
            // ----------------------------------------

            Gamepad pad = Gamepad.current;

            if (pad != null &&
                pad.selectButton.wasPressedThisFrame)
            {
                optionPressed = true;
            }

            // ----------------------------------------
            // オプションを開閉
            // ----------------------------------------

            if (optionPressed)
            {
                optionPanel.SetActive(!optionPanel.activeSelf);
                Debug.Log("OptionPanel: " + optionPanel.activeSelf);
                Debug.Log("TitleText: " +
                    optionPanel.transform.Find("TitleText").gameObject.activeInHierarchy);
            }
        }

        // ----------------------------------------
        // スマートフォン：オプションボタン
        // ----------------------------------------

        public void ToggleOptionPanel()
        {
            optionPanel.SetActive(!optionPanel.activeSelf);
        }
    }
}
