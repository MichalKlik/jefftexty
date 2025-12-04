using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button start;
    public Button quit;

    public TextSpawner spawn;

    public float delayAction = 1f;

    private float sTime = 0f;
    private float eTime = 0f;

    // Update is called once per frame
    void Start()
    {
        spawn.startText();
    }
    void Update()
    {
        if(sTime > eTime & eTime != 0f)
            SceneManager.LoadScene(1);
        sTime += Time.deltaTime;
    }

    public void PressStart()
    {
        //SceneManager.LoadScene(1);
        Debug.Log("Pressed");
        sTime = Time.time;
        eTime = sTime + delayAction;
    }
    public void PressQuit()
    {
        Application.Quit();
    }
}
