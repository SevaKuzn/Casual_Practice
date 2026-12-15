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
        _recordText.text = $"RECORD: {_record.ToString("F0")}";
        _scoreText.text = $"SCORE: {_score.ToString("F0")}";
        _score += 0.1f;

        if (_score > _record)
        {
            _record = _score;
        }
    }
}
