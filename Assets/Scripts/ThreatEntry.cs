using UnityEngine;

public class ThreatEntry
{
    public GameObject player;
    public float threat;

    public ThreatEntry(GameObject player, float initialThreat)
    {
        this.player = player;
        this.threat = initialThreat;
    }
}
