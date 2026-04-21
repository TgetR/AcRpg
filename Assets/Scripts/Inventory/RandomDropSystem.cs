using UnityEngine;

public class RandomDropSystem : MonoBehaviour
{
    [SerializeField] int rolls = 1; // change if need more random

    [SerializeField] int teleporterChanceInPercent = 5;
    public bool DropTeleporter()
    {
        bool rand = RollRandom(teleporterChanceInPercent);
        if (rand) return true;
        return false;
    }


    [SerializeField] int keyChanceInPercent = 20;
    public bool DropKey(bool forceDropAnyway = false)
    {
        if (!forceDropAnyway)
        {
            bool rand = RollRandom(keyChanceInPercent);

            if(rand) return true; //Drop key

            else return false; //Don't drop key
        }

        else  
            return true; //Force drop key
    }
    public bool DropKey(bool forceDropAnyway = false, bool restrict = false)
    {
        if(restrict && forceDropAnyway)
        { 
            Debug.LogWarning("Conflict of parameters in DropKey() method. Restrict and ForceDrop are both true. Key will be dropped anyway.");
            return true; // Force drop has priority over restrict, so drop key
        }

        else if(restrict) return false; //Don't drop key

        else return DropKey(forceDropAnyway); //Call the original DropKey method with forceDropAnyway parameter
    }

    bool RollRandom(int chancheInPercent)
    {
        int rand = 0;
        for(int i = 0; i < rolls; i++)
        {
            rand = Random.Range(0, 100);
        }

        if(rand < keyChanceInPercent) return true;
        return false;
    }
}
