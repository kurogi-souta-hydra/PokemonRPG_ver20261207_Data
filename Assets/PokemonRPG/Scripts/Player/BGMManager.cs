using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("BGM")]
    public AudioClip beforeClearBGM;
    public AudioClip afterClearBGM;
    public AudioClip bossBGM;

    private void Start()
    {
        // ラスボス戦を優先
        if (PlayerPrefs.GetInt("BossBattle", 0) == 1)
        {
            audioSource.clip = bossBGM;

            // フラグをリセット
            PlayerPrefs.DeleteKey("BossBattle");
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("GameClear", 0) == 1)
        {
            audioSource.clip = afterClearBGM;
        }
        else
        {
            audioSource.clip = beforeClearBGM;
        }

        audioSource.Play();
    }

    public void ChangeToAfterClearBGM()
    {
        PlayerPrefs.SetInt("GameClear", 1);
        PlayerPrefs.Save();

        audioSource.clip = afterClearBGM;
        audioSource.Play();
    }
}