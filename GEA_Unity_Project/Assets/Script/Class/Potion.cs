using UnityEngine;

public class Potion : Item
{
    public int heal;

    public override void Use()
    {
        Debug.Log( name + ", 체력" + heal + "회복");
    }
}
