using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Health target;
    public Slider slider;
    void OnEnable() { if (target) target.Changed += UpdateBar; }
    void OnDisable() { if (target) target.Changed -= UpdateBar; }
    void Start() { if (target && slider) slider.value = (float)target.CurrentHealth / target.maxHealth; }
    void UpdateBar(int current, int max) { if (slider) slider.value = max > 0 ? (float)current / max : 0; }
}