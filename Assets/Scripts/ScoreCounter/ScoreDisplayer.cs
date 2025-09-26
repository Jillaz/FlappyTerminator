using TMPro;
using UnityEngine;

public class ScoreDisplayer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private ScoreCounter _counter;

    private void Start()
    {
        _counter.ScoreUpdated += DisplayScore;
    }

    private void OnDisable()
    {
        _counter.ScoreUpdated -= DisplayScore;        
    }

    private void DisplayScore(int value)
    {
        _text.text = value.ToString();
    }
}
