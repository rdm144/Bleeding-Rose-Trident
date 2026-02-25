using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBar : MonoBehaviour
{
    public Slider Healthbar; // Green bar showing current hp ratio
    public Slider DamageBar; // Red bar showing damage taken
    public Text numbers;
    public float maxHealth;
    private float currenthealth;

    bool droppingRedHP;

    // Start is called before the first frame update
    void Start()
    {
        droppingRedHP = false;
    }

    public void UpdateCurrentHP(float hp)
    {
        currenthealth = hp; // Get new health value

        numbers.text = (currenthealth).ToString();

        if (Healthbar != null)
            Healthbar.value = CalculateHPRatio(); // Recalculate ratio of current health to max health

        if (DamageBar.value > Healthbar.value && droppingRedHP == false)
        {
            droppingRedHP = true;
            StartCoroutine(DropRedHP());
        }
        else if (DamageBar.value < Healthbar.value)
            DamageBar.value = Healthbar.value;
    }

    public float CalculateHPRatio()
    {
        if (maxHealth != 0)
            return currenthealth / maxHealth;
        else
        {
            Debug.LogError("Cannot calculate health bar value because maxHealth is zero!");
            return 0.0f; // Error check. Avoids dividing by zero.
        }
    }

    public IEnumerator DropRedHP()
    {
        // check if already running
        // check that damage bar is not null
        // wait a few frames
        // slowly decrease red health until it equals current hp

        const float decrement = 0.01f;
        const int frameCount = 1;
        while (DamageBar.value > Healthbar.value)
        {
            DamageBar.value -= decrement;
            for (int i = 0; i < frameCount; i++)
                yield return new WaitForFixedUpdate();
        }

        DamageBar.value = Healthbar.value;
        droppingRedHP = false;
        yield return null;
    }
}
