using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI player1ScoreText;
    public TextMeshProUGUI player2ScoreText;

    int player1Score;
    int player2Score;
    int scoreToWin = 5;


    void Start()
    {
        player1ScoreText.GetComponent<TextMeshProUGUI>().text = player1Score.ToString();
        player2ScoreText.GetComponent<TextMeshProUGUI>().text = player2Score.ToString();
        player1Score = 0;
        player2Score = 0;
    }

    public void player1Scored()
    {
        player1Score++;
        player1ScoreText.GetComponent<TextMeshProUGUI>().text = player1Score.ToString();
    }

    public void player2Scored()
    {
        player2Score++;
        player2ScoreText.GetComponent<TextMeshProUGUI>().text = player2Score.ToString();
    }

    public void GameOver()
    {
        if (player1Score > 5)
        {
            SceneManager.LoadScene("WinScreen");
        }
        else if (player2Score > 5)
        {
            SceneManager.LoadScene("WinScreen");
        }
    }

}
