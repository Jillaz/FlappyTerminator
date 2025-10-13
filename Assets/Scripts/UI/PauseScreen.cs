using UnityEngine;

public class PauseScreen : MonoBehaviour
{
    [SerializeField] private UIBackground _background;

    public void PauseGame()
    {
        Time.timeScale = 0f;
        _background.gameObject.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        _background.gameObject.SetActive(false);
    }
}
