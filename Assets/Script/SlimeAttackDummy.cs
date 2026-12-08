using UnityEngine;

public class SlimeAttackDummy : MonoBehaviour
{
    [SerializeField] private SlimeCtrl slime;
    [SerializeField] private float attackInterval = 0.5f;

    private float attackTimer;

    void Awake()
    {
        if (slime == null)
            slime = GetComponent<SlimeCtrl>();
    }

    void Update()
    {
        if (PauseManager.IsPaused) return;
        if (slime == null) return;

        attackTimer -= Time.deltaTime;
        if (attackTimer > 0f) return;

        slime.ForceAttack();
        attackTimer = attackInterval;
    }
}
