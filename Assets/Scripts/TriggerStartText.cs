using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerStartText : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public TextSpawner spawner;
    public SpawnpointControl coreSpawn;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (spawner != null) spawner.startText();
            else if (coreSpawn != null) coreSpawn.StartSpawning();
            GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}
