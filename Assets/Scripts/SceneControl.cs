using UnityEngine;

public class SceneControl : MonoBehaviour
{
    public GameObject Button;
    public GameObject floor1;
    public GameObject floor2;

    public TextSpawner[] spawner;

    private int currSpawner = 0;

    private float sTime = 0f;
    private float eTime = 0f;

    public float[] delay;

    // Update is called once per frame
    private void Start()
    {
        spawner[currSpawner].startText();
        ButtonPressed();
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R) & eTime <= 0f)
        {
            //hold down for a bit, show resseting... on screen?
            //NEED SMALLER TEXT?
            ResetCurrentScene();
        }
        if(sTime > eTime & eTime > 0f) 
        {
            eTime = 0f;
            spawner[currSpawner++].KillAllOnScreenText();
            StartNextSpawner();
        }
        sTime += Time.deltaTime;
    }

    public void ButtonPressed()
    {
        if(currSpawner == 4)
        {
            floor1.SetActive(false);
            spawner[currSpawner].KillAllOnScreenText();
        }
        if (currSpawner == 5)
        {
            floor2.SetActive(false);
        }
        sTime = Time.time;
        eTime = sTime + delay[currSpawner];
    }

    private void StartNextSpawner()
    {
        spawner[currSpawner].startText();
        Button.GetComponent<CollisionTracker>().ButtonReset();
    }

    private void ResetCurrentScene()
    {
        spawner[currSpawner].KillAllOnScreenText();
        StartNextSpawner();
        eTime = 0f;
    }
}
