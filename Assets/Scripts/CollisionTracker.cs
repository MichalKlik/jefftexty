using UnityEngine;
using UnityEngine.UI;

public class CollisionTracker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public BoxCollider2D Head;
    public BoxCollider2D all;

    private Vector3 initLoc;

    public SceneControl controller;
    public GameObject door;

    public AudioSource squish;

    private bool Pressed = false;

    public bool isYN = false;
    public GameObject YNDoor;

    void Start()
    {
        initLoc = new Vector3(transform.position.x, transform.position.y, 0f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Letter" & !Pressed)
        {
            char c = collision.gameObject.GetComponent<LetterControl>().GetLetter();
            if(isYN)
            {
                if(c == 'y' || c == 'Y')
                {
                    all.enabled = false;
                    squish.Play();
                    YNDoor.SetActive(false);
                    
                }
                else if (c == 'n' || c == 'N')
                {
                    all.enabled = false;
                    squish.Play();
                    door.SetActive(false);
                }
            }
            else
            {
                Debug.Log(c);
                all.enabled = false;
                squish.Play();
                if (door == null) controller.ButtonPressed();
                if (controller == null) door.SetActive(false);

                Pressed = true;
            }
            
        }
    }

    public void ButtonReset()
    {
        transform.position = initLoc;
        all.enabled = true;
        Pressed = false;
    }
}
