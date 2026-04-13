using UnityEngine;

public class LawBreaker : MonoBehaviour
{
    public static LawBreaker instance;
    public static bool isWanted = false;

    void Awake() { instance = this; }

    public void TriggerWanted()
    {
        if (isWanted) return;
        isWanted = true;
        Debug.Log("WANTED!");
        PoliceManager.instance.SpawnPolice(transform.position);
    }

    public void ClearWanted()
    {
        isWanted = false;
    }
}