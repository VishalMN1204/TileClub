using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TileSelect : MonoBehaviour
{
    [SerializeField] List<Image> imageList = new();
    [SerializeField] GameObject panelObject;
    [SerializeField] AudioClip selectClip;
    bool isOver = false;
    // Start is called before the first frame update
    void Start()
    {
        panelObject.SetActive(false);
    }

    public void SelectTile(Button button)
    {

        bool isSprite = button.TryGetComponent<Image>(out Image image);
        if (isSprite)
        {
            Sprite sprite = image.sprite;
            AudioSource.PlayClipAtPoint(selectClip, transform.position);
            foreach (Image _image in imageList)
            {
                if (_image.sprite == null)
                {
                    button.gameObject.SetActive(false);
                    _image.sprite = sprite;
                    break;
                }

            }
            int imageCount = imageList.Where(im => im.sprite == image.sprite).Count();
            int test = imageList.Where(im => im.sprite != null).Count();
            if (imageCount == 3)
            {
                StartCoroutine(RemoveTiles(image));
            }
            else if (imageCount <= 2 && test == imageList.Count && !isOver)
            {
                StartCoroutine(GameOver());
            }
            else
            {
                StopCoroutine(GameOver());
            }
        }
    }

    IEnumerator RemoveTiles(Image image)
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log("removed");
        imageList.Where(im => im.sprite == image.sprite).ToList().ForEach(im => im.sprite = null);
    }

    IEnumerator GameOver()
    {
        int test = imageList.Where(im => im.sprite != null).Count();
        yield return new WaitForSeconds(0.5f);
        if (test == imageList.Count)
        {
            Debug.Log("game over");
            panelObject.SetActive(true);
            isOver = true;
        }
    }
}
