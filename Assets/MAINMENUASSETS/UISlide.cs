using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UISlide : MonoBehaviour
{
    public RectTransform uiContainer;
    public Vector2 targetPosition;
    public float slideSpeed = 2f;
    private Vector2 originalPosition;
    private bool shouldSlide = false;
    private Vector2 currentTarget;

    public Image startButtonImage;
    public Sprite pressedSprite;
    public Sprite originalSprite;
    public float hoverDuration = 1f;
    public float slideDelay = 0.5f;
    public float slideBackDelay = 2f; 
    public AudioSource buttonSound;

    void Start()
    {
        originalPosition = uiContainer.anchoredPosition;
    }

    void Update()
    {
        if (shouldSlide)
        {
            uiContainer.anchoredPosition = Vector2.Lerp(uiContainer.anchoredPosition, currentTarget, Time.deltaTime * slideSpeed);

            if (Vector2.Distance(uiContainer.anchoredPosition, currentTarget) < 0.1f)
            {
                shouldSlide = false;
            }
        }
    }
    public void StartButtonPressed()
    {
        StartCoroutine(SwapButtonImage());
        StartCoroutine(StartSlidingWithDelay());

        if (buttonSound != null)
        {
            buttonSound.Play();
        }
    }

    private IEnumerator SwapButtonImage()
    {
        startButtonImage.sprite = pressedSprite;
        yield return new WaitForSeconds(hoverDuration);
        startButtonImage.sprite = originalSprite;
    }

    private IEnumerator StartSlidingWithDelay()
    {
        yield return new WaitForSeconds(slideDelay);
        currentTarget = targetPosition;
        shouldSlide = true;
    }

    public void DelayedSlideBack()
    {
        StartCoroutine(SlideBackWithDelay());
    }
    private IEnumerator SlideBackWithDelay()
    {
        yield return new WaitForSeconds(slideBackDelay);

        SlideBack();
    }
    public void SlideBack()
    {
        currentTarget = originalPosition;
        shouldSlide = true;
    }
}
