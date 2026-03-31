using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerData", menuName = "Data/PlayerData")]
public class PlayerData : ScriptableObject
{
    [SerializeField] private int score = 0;
    [SerializeField] private int level = 1;

    public int Score => score;
    public int Level => level;

    public void SetScore(int newScore)
    {
        this.score = newScore;
    }

    public void IncreaseScore(int add)
    {
        this.score += add;
    }

    public void ResetData()
    {
        this.score = 0;
        this.level = 1;
    }

    public void SetLevel(int newLevel)
    {
        this.level = newLevel;
    }

    public void IncreaseLevel()
    {
        this.level+=1;
    }
}