using Godot;

public partial class Furniture : StaticBody3D, IInteractable, IDamageable
{
    [Export]
    public float Health { get; set; } = 3;

    [Export]
    public float DamagePerHit { get; set; } = 1;

    public void Interact(Player player)
    {
        TakeDamage(DamagePerHit);
    }

    public void TakeDamage(float amount)
    {
        Health -= amount;

        GD.Print($"{Name}: осталось здоровья {Health}");

        if (Health <= 0)
        {
            GD.Print($"{Name} разрушена!");
            QueueFree();
        }
    }
}