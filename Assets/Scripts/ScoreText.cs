using UnityEngine;
using TMPro;
using Unity.Collections;
public class ScoreText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _recordText;
    private float _score;
    private static float _record;
    
    private void FixedUpdate()
    {
        _recordText.text = $"Рекорд: {_record.ToString("F2")}";
        _scoreText.text = $"Счет: {_score.ToString("F2")}";
        _score += 0.005f;

        if (_score > _record)
        {
            _record = _score;
        }
    }
}
