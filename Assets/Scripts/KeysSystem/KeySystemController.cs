using UnityEngine;

public class KeySystemController : MonoBehaviour
{
    public bool KeysCanUse = false;
    public bool KeyDropEnabled = true;
    public int KeysBalance = 0;

    [SerializeField] int KillsMinimumForKeys = 2;
    [SerializeField] int KillsMaximumForKeys = 6;
    [SerializeField] RandomDropSystem randomDropSystem;

    private int kills = 0;
    public bool DropNeedCheck()
    {
        if (KeyDropEnabled)
        {
            kills++;
            if (kills >= KillsMaximumForKeys)
            {
                kills = 0;
                return randomDropSystem.DropKey(true); //Force drop key
            }
            else if (kills < KillsMinimumForKeys)
            {
                return randomDropSystem.DropKey(false, true); //Restrict drop key
            }
            else
            {
                    kills = 0;
                    return randomDropSystem.DropKey(false); //Regular drop chance
            }
        }
        return false; //Defaut is false   
    }
}
