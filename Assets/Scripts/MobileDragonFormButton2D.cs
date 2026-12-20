using UnityEngine;
using UnityEngine.EventSystems;

public class MobileDragonFormButton2D : MonoBehaviour, IPointerDownHandler
{
    HeroDragonTransformation2D transformation;
    void Start() { transformation = FindObjectOfType<HeroDragonTransformation2D>(); }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (transformation == null) transformation = FindObjectOfType<HeroDragonTransformation2D>();
        if (transformation != null) transformation.ActivateTransformation();
    }
}
