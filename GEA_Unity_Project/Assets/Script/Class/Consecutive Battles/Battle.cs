using UnityEngine;
using static Lesson12;

public class Battle : MonoBehaviour
{
    public int heroHp = 100;
    public int heroAttack = 30;
    public int heroDefense = 10;
    public int monsterHp = 80;
    public int monsterAttack = 25;
    public int monsterDefense = 5;
    void Attack(int turn, Fighter attacker, Fighter target)
    {
        int damage = attacker.GetDamageTo(target);
        target.TakeDamage(damage);

        Debug.Log(turn + "턴:" + attacker.name + "의 공격" + damage + "," + target.name + "체력" + target.hp);
    }

    [ContextMenu("전투")]
    void StartBattle()
    {
        int turn = 0;
        Fighter hero = new Fighter ("용사", heroHp, heroAttack, heroDefense);
        Fighter slime = new Fighter("슬라임", monsterHp, monsterAttack, monsterDefense);

        while (!hero.IsDead() && !slime.IsDead())
        {
            turn++;

            Attack(turn, hero, slime);

            if (slime.IsDead())
            {
                break;
            }

            Attack(turn, slime, hero);
        }
            string WinName = slime.IsDead() ? hero.name : slime.name;
            Debug.Log(WinName + "승리"+"(" + turn + ")"+"턴");
    }
}
