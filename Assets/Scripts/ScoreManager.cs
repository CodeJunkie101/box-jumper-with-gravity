using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    private float score;

    void Update()
    {
        score += Time.deltaTime;
        scoreText.text = "Time Survived: " + Mathf.FloorToInt(score);
    }
    public void ResetScore()
{
    score = 0f;
}

}
