using UnityEngine;

public class EnemyIdleState : CharacterState
{
    private EnemyAI enemy;

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();
    }

    public override void EnterState()
    {
    }

    public override void UpdateState()
    {
        if (enemy.player != null)
        {
            if (Vector2.Distance(transform.position, enemy.player.position) < enemy.detectionRange)
            {
                ChangeState(GetComponent<EnemyChaseState>());
            }
        }
    }

    public override void FixedUpdateState()
    {
    }

    public override void ExitState()
    {
    }
}
