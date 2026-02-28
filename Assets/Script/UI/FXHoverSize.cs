using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;

public class FXHoverSize : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    public float scaleFactor = 1.25f;

    public float duration = 0.25f;

    public Ease easeType = Ease.OutBack;

    private Vector3 originalScale;

    public AudioSource sound;

    public AudioClip hoverClip;

    public AudioClip clickClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(originalScale * scaleFactor, duration).SetEase(easeType).SetUpdate(true);
        if (sound != null && hoverClip != null)
        {
            sound.PlayOneShot(hoverClip);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(originalScale, duration).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOPunchScale(new Vector3(-0.1f, -0.1f, 0), 0.1f).SetEase(Ease.OutQuad).SetUpdate(true);
        if (sound != null && clickClip != null)
        {
            sound.PlayOneShot(clickClip);
        }
    }

    void OnDisable()
    {
        transform.DOKill();
        transform.localScale = originalScale;
    }
}
