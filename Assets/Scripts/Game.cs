using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    [SerializeField] private Player _bird;
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _restartButton;
    [SerializeField] private PlayerInput _playerInput;

    public bool IsCanPlay { get; private set; } = true;

    public event Action<bool> ResumedGame;

    private void Start()
    {
        _bird.Defeated += Defeate;
        _playerInput.CancelPressed += CancelPressed;
        _startButton.onClick.AddListener(CancelPressed);
        _restartButton.onClick.AddListener(Restart);
        SetPause();
    }

    private void OnDisable()
    {
        _bird.Defeated -= Defeate;
        _playerInput.CancelPressed -= CancelPressed;
    }

    private void CancelPressed()
    {
        if (_bird.IsAlive == false)
        {
            return;
        }

        SetPause();
    }

    private void Defeate()
    {        
        SetPause();
    }

    private void SetPause()
    {
        if (IsCanPlay)
        {
            Time.timeScale = 0f;
            IsCanPlay = false;
        }
        else
        {
            Time.timeScale = 1f;
            IsCanPlay = true;
        }

        ResumedGame?.Invoke(IsCanPlay);
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
