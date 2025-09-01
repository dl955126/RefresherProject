using UnityEngine;
using UnityEngine.UI;

public class View : MonoBehaviour
{
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] Image healthBar;


    // Update is called once per frame
    void Update()
    {
        healthBar.fillAmount = (1.0f * playerHealth.currenthealth) / playerHealth.maxHealth;
    }
}
