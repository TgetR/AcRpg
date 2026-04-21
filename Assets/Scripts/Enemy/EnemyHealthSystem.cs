using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{
    public int LocationNumber = 0;
    public int HP = 10;
    [SerializeField] private bool _IsArenaUnit = false;
    [SerializeField] private int xpReach = 50;
    [SerializeField] private int goldReach = 35;

    private QuestChecker _questChecker;
    private ArenaSpawner _arenaSpawner;
    private StatsManager _Smanager;
    private KeySystemController _KeySystem;
    private RandomDropSystem _RandomDropSystem;
    private ArenaCounter _arenaCounter;
    private bool _itemDropped = false;
    
    void Start()
    {
        if (_IsArenaUnit)
        {
            _arenaCounter = GameObject.FindGameObjectWithTag("ArenaCounter").GetComponent<ArenaCounter>();
            _arenaSpawner = _arenaCounter.transform.parent.GetChild(1).GetComponent<ArenaSpawner>();
        } 

        GameObject gameController = GameObject.FindGameObjectWithTag("GameController");
        _questChecker = gameController.GetComponent<QuestChecker>();
        _Smanager = gameController.GetComponent<StatsManager>();
        _KeySystem = gameController.GetComponent<KeySystemController>();
        _RandomDropSystem = gameController.GetComponent<RandomDropSystem>();
    }

    void Update()
    {
        if (HP <= 0)
        {
            if (_KeySystem.DropNeedCheck() && !_itemDropped)
            {
                Instantiate(Resources.Load("Prefabs/Key"), transform.position, Quaternion.identity);
                _itemDropped = true;
            }
            else if(_RandomDropSystem.DropTeleporter() && !_itemDropped)
            {
                Instantiate(Resources.Load("Prefabs/Teleporter"), transform.position, Quaternion.identity);
                _itemDropped = true;
            }


            Destroy(this.gameObject);
            _Smanager.xpCount += xpReach;
            _Smanager.Gold += goldReach;
            if(_IsArenaUnit) _arenaCounter.AddKill(xpReach,goldReach);
            _questChecker.AddEnemyKill();
        }
    }

    public void ChangeHealth(int heatlh)
    {
        HP += heatlh;
    }
}
