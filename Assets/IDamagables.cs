

using System;

public interface IDamageables
{
    public event Action<int> OnHealthChanged;
    public void TakeDamage(int damage);
    
}