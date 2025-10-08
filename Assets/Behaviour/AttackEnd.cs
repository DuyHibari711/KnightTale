using UnityEngine;

public class AttackEndNotifier : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Boss boss = animator.GetComponent<Boss>();
        MeleeEnemis meleeEnemis = animator.GetComponent<MeleeEnemis>();
        RangedEnemy rangedEnemy = animator.GetComponent<RangedEnemy>();
        FlyingEnemy flyingEnemy = animator.GetComponent<FlyingEnemy>();
        FlyingRangedEnemis flyingRangedEnemis = animator.GetComponent <FlyingRangedEnemis>();
        if (boss != null)
        {
            boss.EndAttack(); 
        }
        if (meleeEnemis != null)
        {
            meleeEnemis.EndAttack(); 
        }
        if (rangedEnemy != null)
        {
            rangedEnemy.EndAttack(); 
        }
        if (flyingEnemy != null)
        {
            flyingEnemy.EndAttack(); 
        }
        if (flyingRangedEnemis != null)
        {
            flyingRangedEnemis.EndAttack(); 
        }
    }
}
