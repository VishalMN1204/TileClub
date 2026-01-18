using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TileGroup : MonoBehaviour
{
    [SerializeField] List<GameObject> _buttonsList;
    bool isLevelWin = false;
    bool canCount = true;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        LevelWin();

    }

    private void LevelWin()
    {
        StopCoroutine(LevelOver());
        if (canCount)
        {
            isLevelWin = _buttonsList.Cast<GameObject>().All(child => !child.activeInHierarchy);

        }
        if (isLevelWin)
        {
            StartCoroutine(LevelOver());
            isLevelWin = false;
            canCount = false;
        }
    }

    IEnumerator LevelOver()
    {
        yield return new WaitForSeconds(1f);
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextScene >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
        Debug.Log("You won");
    }
}
