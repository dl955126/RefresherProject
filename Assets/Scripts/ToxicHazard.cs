using UnityEngine;

public class ToxicHazard : MonoBehaviour
{
    [SerializeField] PlayerMovement myPlayer;
    [SerializeField] GameObject ToxicScreen;
    bool isInToxicHazard;
    float timeBetweenDamage;

    private void Update()
    {
        if (isInToxicHazard)
        {
            //damage again if player stays there
            timeBetweenDamage += Time.deltaTime;

            if (timeBetweenDamage > 2)
            {
                myPlayer.Damage();

                //reset time
                timeBetweenDamage = 0;
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        isInToxicHazard = true;
        ToxicScreen.SetActive(true);

        //damage when player enters
        myPlayer.Damage();

    }

    private void OnTriggerExit(Collider other)
    {
        isInToxicHazard = false;
        ToxicScreen.SetActive(false);

        //reset time
        timeBetweenDamage = 0;
    }
}
