using UnityEngine;

public class InheritPractice : MonoBehaviour
{
    [ContextMenu("상속 실습")]
    void UseItems()
    {
        Item stone = new Item();
        stone.name = "돌";
        stone.Use();

        Potion heal = new Potion();
        heal.heal = 30;
        heal.name = "빨간 물약";
        heal.Use();
    }
}
