using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;


public class ScoreUI : MonoBehaviour
{
    private TMP_Text _scoreText;

    private void Awake()
    {
        _scoreText = GetComponent<TMP_Text>(); 
    }

    public void UpdateScore(PlayerMovement playerMovement)
    {
        _scoreText.text = $"Score: {playerMovement.playerscore}";
    }
}
