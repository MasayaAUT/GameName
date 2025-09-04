using UnityEngine;

public class Enemy : MonoBehaviour
{

    public int hp;
    public EnemyType enemyType;

    public enum EnemyType
    {
        Ground,
        Flying,
        Underground
    }

    public void TakeDamage()
    {
        hp -= 1;
    }

}
