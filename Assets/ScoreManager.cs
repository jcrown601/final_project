using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private int score;

    public void AddPoints(int points)
    {
        score += points;
        scoreText.text = $"Score: {score}";
    }
}