namespace DoofusEscape.Entities {
    public interface IEntity { }
    
    public interface IAttackableEntity : IEntity {
        void TakeDamage(int damage);
    }
    
    public interface IHealableEntity : IEntity {
        void Heal(int amount);
    }
    
    public interface IAttackerEntity : IEntity {
        void Attack(IAttackableEntity target);
    }
}