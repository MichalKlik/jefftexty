using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetLevel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            //Resets the level, so that the player can try again, if they mess up.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
