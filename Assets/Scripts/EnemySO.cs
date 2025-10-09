using UnityEngine;

public enum EnemyIntentType {Attack, Block}

[System.Serializable]
public struct EnemyIntent
{
    public EnemyIntentType type;
    public int value;
}

[CreateAssetMenu(menuName = "CardRogue/Enemy")]
public class EnemySO : ScriptableObject
{
    public string enemyName;
    public int maxHP = 30;
    public EnemyIntent[] pattern; // loops
}

