using UnityEngine;
using TMPro;
using Unity.Collections;
public class ScoreText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    private float _score;
    private void FixedUpdate()
    {
        _scoreText.text = $"Счет: {_score.ToString("F2")}";
        _score += 0.005f;
    }
}
