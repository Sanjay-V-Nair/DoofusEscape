using Model;
using UnityEngine;

namespace DoofusEscape.Entities {
    public class NormaSkeletonEntity : MonoBehaviour, IAttackerEntity, IAttackableEntity {

        [SerializeField] private int totalHealth = 100;
        [SerializeField] private int attackDamage = 10;
        [SerializeField] private EnemyType enemyType = EnemyType.NormalSkeleton;
        
        public void Attack(IAttackableEntity target) {
            
        }

        public void TakeDamage(int damage) {
            
        }
    }
}