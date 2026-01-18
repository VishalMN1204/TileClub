using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    public bool isBlocked { get; private set; }
    List<GameObject> tiles = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        //Debug.Log("Start " + gameObject.name);
    }

    // Update is called once per frame
    void FixedUpdate()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("tag 2"))
        {
            //Debug.Log("Blocked by " + collision.gameObject.name);
            tiles.Add(collision.gameObject);
            gameObject.GetComponent<Button>().interactable = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("tag 2"))
        {
            //Debug.Log("Removed the " + collision.gameObject.name);
            tiles.Remove(collision.gameObject);
            if (tiles.Count <= 0)
            {
                gameObject.GetComponent<Button>().interactable = true;

            }
        }
    }


}
