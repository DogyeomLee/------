using UnityEngine;

public class PlayerCondition : MonoBehaviour
{
    private float maxStamina = 100;

    [SerializeField]
    private float currentStamina;

    public bool HasStamina => currentStamina > 0;


    void Awake()
    {
        currentStamina = maxStamina;
    }

    public float UseStamina(float amount)
    {
        currentStamina -= amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        return currentStamina;
    }
    public float Rest(float amount)
    {
        currentStamina += amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        return currentStamina;
    }
}
