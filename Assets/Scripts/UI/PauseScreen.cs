using UnityEngine;

public class PauseScreen : MonoBehaviour
{
    [SerializeField] private UIBackground _background;
    [SerializeField] private Game _game;

    private void Start()
    {
        _game.ResumedGame += ResumeGame;
    }

    private void OnDisable()
    {
        _game.ResumedGame -= ResumeGame;
    }

    public void ResumeGame(bool value)
    {
        _background.gameObject.SetActive(!value);
    }
}
