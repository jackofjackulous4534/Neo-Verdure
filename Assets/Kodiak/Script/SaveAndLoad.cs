using UnityEngine;

public class SaveAndLoad : MonoBehaviour
{
    [SerializeField] HealthTracker healthT;
    [SerializeField] MeleeAttack meleeA;
    [SerializeField] PlayerMovement playerM;
    [SerializeField] UpgradeSaver upgradeS;

    void Awake()
    {
        healthT = GetComponent<HealthTracker>();
        meleeA = GetComponent<MeleeAttack>();
        playerM = GetComponent<PlayerMovement>();
    }
    public void Load()
    {
        healthT.Load();
        meleeA.Load();
        playerM.Load();
    }
    public void Save()
    {
        healthT.Save();
        meleeA.Save();
        playerM.Save();
    }
    public void SetDefault()
    {
        healthT.ResetStats();
        meleeA.ResetStats();
        playerM.ResetStats();
    }
}
