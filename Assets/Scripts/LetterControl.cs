using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LetterControl : MonoBehaviour
{

    private TextMeshPro mText;
    private Rigidbody2D mBody;
    private char mChar;

    public GameObject SelectImage;
    public Color letterSelectColor = Color.white;
    public Color letterDefaultColor = Color.black;
    private bool mSelected = false;

    public bool BOLDED = false;

    public float timeToFullScale = 1.0f;

    private float startTime = 0f;
    private float currTime;

    InputAction select;
    InputAction bold;
    void Start()
    {
        mText = GetComponent<TextMeshPro>();
        mBody = GetComponent<Rigidbody2D>();
        select = InputSystem.actions.FindAction("Attack");
        bold = InputSystem.actions.FindAction("BOLD");
        mChar = mText.text[0];
    }

    public void boldAndGravity()
    {
        if (mSelected)
        {
            mBody.bodyType = RigidbodyType2D.Dynamic;
            mSelected = false;
            selectLetter();
            mText.text = "<b>" + mText.text;
            startTime = Time.fixedTime;
            currTime = startTime;
            BOLDED = true;
        }
    }

    /*
    * A functio that selects the letter (possibly spawn in two object to hide the text 
    * and spawn i nthe letter at the point?
    * */
    public void selectLetter()
    {
        //make it obvious this letter is selected
        SelectImage.SetActive(mSelected);
        if (mSelected)
        {
            mText.color = letterSelectColor;
        }
        else mText.color = letterDefaultColor;
    }
    void Update()
    {
        //Check for mouse click 
        if (Input.GetMouseButton(0))
        {
            RaycastHit2D raycastHit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            raycastHit = Physics2D.Raycast(ray.origin, ray.direction);
            if (raycastHit)
            {
                //raycastHit.collider.transform != null &
                if (raycastHit.transform.gameObject == gameObject)
                {
                    mSelected = true;
                    selectLetter();
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.B))
        {
            boldAndGravity();
        }
        if(mBody.gravityScale < 0.99f & startTime != 0)
        {
            scaleGravity();
        }
        /*if(currTime >= startTime+timeToFullScale)
        {

        }*/
    }
    private void scaleGravity()
    {
        //takes time when the effect should finish scaling minus current time
        //float timeDiff = startTime + timeToFullScale*2 - currTime;
        //and normalizes to valu between 0 and 1 
        /*mBody.gravityScale = (1-timeDiff)/ timeToFullScale;
        Mathf.SmoothStep(0, 1, (1 - timeDiff) / timeToFullScale);
        */
        //OR, SECOND IDEA 
        if (startTime + timeToFullScale < currTime) mBody.gravityScale = 1;

        currTime += Time.fixedDeltaTime;
    }

    public char GetLetter()
    {
        return mChar;
    }
}
