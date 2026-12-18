using UnityEngine;

public class ZoneSpawnChk : MonoBehaviour
{

    public Transform[] spawnZones;
    
    [SerializeField] private MailSender mailSender;

    public void onButtonPress()
    {
        
//        printSpawnZones();
        if (AllZonesHaveChild())
        {
            Debug.Log( "All zones have children" );

            if (mailSender == null)
            {
                Debug.LogWarning("ZoneSpawnChk: mailSender is not assigned.");
                return;
            }

            mailSender.onMailSpawned();
            
            if (spawnZones != null)
            {
                //Debug.Log("destroy!");
                foreach (Transform zone in spawnZones)
                {
                    if (zone == null) continue;
                    
                    for (int i = zone.childCount - 1; i >= 0; i--)
                    {
                        Destroy(zone.GetChild(i).gameObject);
                    }
                }
            }
        
        }
    }

    public void printSpawnZones() //  slop vibecoded AI for testing
    {
        if (spawnZones == null || spawnZones.Length == 0)
        {
           Debug.Log("spawnZones is null or empty");
        }
        else
        {
            string allZones = "";
            for (int i = 0; i < spawnZones.Length; i++)
            {
                Transform z = spawnZones[i];
                allZones += z != null ? $"[{i}] {z.name} (children: {z.childCount}), " : $"[{i}] null, ";
            }
            Debug.Log(allZones);
        }
    }

    public bool AllZonesHaveChild()
    {
        if (spawnZones == null || spawnZones.Length == 0)
            return false;

        bool hasAnyZone = false;

        for (int i = 0; i < spawnZones.Length; i++)
        {
            if (spawnZones[i] == null)
                continue;

            hasAnyZone = true;

            if (spawnZones[i].childCount == 0)
                return false;
        }
        
        return hasAnyZone;
    }

}
