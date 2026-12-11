using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace platform.UI
{
    public class WinUI : MonoBehaviour
    {
        [SerializeField] float timeScale = 0f;
        [SerializeField] Button resetButton;
        [SerializeField] Button quitButton;

        void OnEnable()
        {
            Time.timeScale = timeScale;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            if (resetButton != null)
            {
                resetButton.onClick.AddListener(ReloadScene);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
        }

        void OnDisable()
        {
            Time.timeScale = 1f;

            if (resetButton != null)
            {
                resetButton.onClick.RemoveListener(ReloadScene);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(QuitGame);
            }
        }

        void ReloadScene()
        {
            Time.timeScale = 1f;
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }

        void QuitGame()
        {
            Time.timeScale = 1f;
            #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
            #else
                        Application.Quit();
            #endif
        }
    }
}
