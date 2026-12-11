using UnityEngine;

public class FitSpriteToWidth : MonoBehaviour
{
    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        float screenHeight = Camera.main.orthographicSize * 2;
        float screenWidth = screenHeight * Screen.width / Screen.height;
        float spriteWidth = sr.sprite.bounds.size.x;
        float scaleX = screenWidth/spriteWidth;
        transform.localScale = new Vector3(
            scaleX,
            transform.localScale.y,
            transform.localScale.x
        );
    }
}
