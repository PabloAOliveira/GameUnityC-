using UnityEngine;

public class EnemyChaseState : CharacterState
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
        if (enemy.player == null) return;

        Vector2 direction = (Vector2)enemy.player.position - (Vector2)transform.position;
        transform.Translate(direction.normalized * enemy.speed * Time.deltaTime);
    }

    public override void FixedUpdateState()
    {
    }

    public override void ExitState()
    {
    }
}
