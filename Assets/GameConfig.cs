using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig")]
public class GameConfig : ScriptableObject
{
    public int playerSpeed = 10;
    public int enemySpeed = 5;
    public int maxScore = 100;
}