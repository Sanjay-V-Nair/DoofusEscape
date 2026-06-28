namespace DoofusEscape.Entities {
    public interface IEnemy : IEntity{ }
    
    public interface IAttackableEnemy : IEnemy, IAttackableEntity { }
    
    public interface IHealableEnemy : IEnemy, IHealableEntity { }
        
    public interface IAttackerEnemy : IEnemy, IAttackerEntity { }
}