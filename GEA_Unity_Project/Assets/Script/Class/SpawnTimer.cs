using System.Threading;
using UnityEngine;

public class SpawnTimer : MonoBehaviour
{
    public float interval = 2f;
    float timer = 0f;
    int count = 1;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer -= interval;
            Debug.Log("스폰" + count++);
        }
    }
}
