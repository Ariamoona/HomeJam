using UnityEngine;
using UnityEngine.UI;

public class Heart : MonoBehaviour
{
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    private Image heartImage;

    void Awake()
    {
        heartImage = GetComponent<Image>();
    }

    public void SetFull(bool isFull)
    {
        if (heartImage != null)
        {
            heartImage.sprite = isFull ? fullHeart : emptyHeart;
        }
    }
}