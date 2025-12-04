using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using static Unity.Burst.Intrinsics.X86.Avx;
using NUnit.Framework;

public class SpawnpointControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject letterPrefab;
    public string myText;

    private Transform spawnParent;
    public float delay = 0.05f;
    public float waitAfterStart = 2f;
    public bool deleteAfter = false;

    private float currentX = 0f;
    private float letterSize = 0f;

    public List<GameObject> allLetters;

    void Awake()
    {
        allLetters = new List<GameObject>();
    }
    public void KillChildren(bool indescriminately)
    {
        if(deleteAfter || indescriminately)
        {
            for(int i = 0; i < allLetters.Count; i++)
            {
                Destroy(allLetters[i]);
            }
            allLetters.Clear();
        }
    }

    public void StartSpawning()
    {
        spawnParent = transform;
        StopAllCoroutines();
        currentX = 0f;
        StartCoroutine(SpawnLetters(myText));
    }
    private IEnumerator SpawnLetters(string text)
    {
        foreach (char c in text)
        {
            SpawnLetter(c);
            yield return new WaitForSeconds(delay);
        }
    }
    private void SpawnLetter(char c)
    {
        if (c != ' ')
        {
            GameObject letterObj = Instantiate(letterPrefab, spawnParent);
            letterObj.transform.localPosition = new Vector3(currentX, 0, 0);

            // If the prefab has a text component, set the letter
            var tmpro = letterObj.GetComponent<TMPro.TMP_Text>();

            letterObj.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            if (tmpro != null) tmpro.text = c.ToString();
            tmpro.ForceMeshUpdate();
            if (letterSize == 0f)
            {
                letterSize = letterObj.GetComponent<BoxCollider2D>().size.x;
            }
            allLetters.Add(letterObj);
        }
        //counting on text not strating with space here
        currentX += letterSize;
    }
}
