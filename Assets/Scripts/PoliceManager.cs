using UnityEngine;

public class PoliceManager : MonoBehaviour
{
    public static PoliceManager instance;
    public GameObject policeCarPrefab;
    public Transform[] spawnPoints;

    void Awake() { instance = this; }

    public void SpawnPolice(Vector3 crimeLocation)
    {
        if (spawnPoints.Length == 0) return;

        // Pick closest spawn point to crime
        Transform bestSpawn = spawnPoints[0];
        float closest = Mathf.Infinity;
        foreach (Transform sp in spawnPoints)
        {
            float dist = Vector3.Distance(sp.position, crimeLocation);
            if (dist < closest)
            {
                closest = dist;
                bestSpawn = sp;
            }
        }

        Instantiate(policeCarPrefab, bestSpawn.position, bestSpawn.rotation);
    }
}