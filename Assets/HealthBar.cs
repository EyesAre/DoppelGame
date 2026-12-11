using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public MonoBehaviour target;
    private IDamageables damageable;
    public Slider slider;
    void Awake()
    {
        damageable = target as IDamageables;
        if (damageable != null)
        {
            damageable.OnHealthChanged += UpdateHealthBar;
        }
    }
    void Start()
    {
        slider.gameObject.SetActive(false);
    }

    void UpdateHealthBar(int health)
        {
            slider.gameObject.SetActive(true);
            slider.value = health;
        }
    void Update()
    {
        
    }
}
