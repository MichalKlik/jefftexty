using UnityEngine;

public class TextSpawner : MonoBehaviour
{
    //public string[] Texts; - put each text into its spawnpoint actually
    public GameObject[] Spawnpoints;

    private int currentSpawning = 0;
    private float currentDelay = 0f;

    private float startTime = 0f;
    private float endTime = 0f;

    public bool triggers = false;

    // Update is called once per frame
    void Update()
    {
        if(startTime > endTime & currentSpawning < Spawnpoints.Length & endTime > 0f & !triggers)
        {
            //kill that should be killed
            Spawnpoints[currentSpawning++].GetComponent<SpawnpointControl>().KillChildren(false);
            startText();
        }
        startTime += Time.deltaTime;
    }

    public void startText()
    {
        //this is a right mess, jesus
        if (triggers & currentSpawning != 0) Spawnpoints[currentSpawning].GetComponent<SpawnpointControl>().KillChildren(false);
        if (currentSpawning < Spawnpoints.Length)
        {
            Spawnpoints[currentSpawning].GetComponent<SpawnpointControl>().StartSpawning();
            startTime = Time.time;
            currentDelay = Spawnpoints[currentSpawning].GetComponent<SpawnpointControl>().waitAfterStart;
            endTime = startTime + currentDelay;
        }
        if (triggers) currentSpawning++;
    }
    
    public void KillAllOnScreenText()
    {
        for(int i = 0; i < Spawnpoints.Length; i++)
        {
            Spawnpoints[i].GetComponent<SpawnpointControl>().KillChildren(true);
        }
        currentSpawning = 0;
        endTime = 0f;
    }
}
