using UnityEngine;
using UnityEngine.InputSystem;

namespace PokemonGame
{
    public class OptionPanelController : MonoBehaviour
    {
        [SerializeField] private GameObject optionPanel;
        
        private void Update()
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                // 表示・非表示を切り替える
                optionPanel.SetActive(!optionPanel.activeSelf);
            }
        }
    }
}