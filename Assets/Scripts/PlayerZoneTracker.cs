using UnityEngine;

public class PlayerZoneTracker : MonoBehaviour
{
    public string currentZone = "";

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Road"))
            currentZone = "Road";
        else if (other.CompareTag("Field"))
            currentZone = "Field";
        else if (other.CompareTag("Swamp"))
            currentZone = "Swamp";
    }
}