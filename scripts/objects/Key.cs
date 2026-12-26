using Godot;

public partial class Key : Area3D, IInteractable, ICollectible
{
    [Export]
    public string KeyId { get; set; } = "";

    public void Interact(Player player)
    {
        Collect(player);
    }

    public void Collect(Player player)
    {
        player.AddKey(KeyId);

        GD.Print($"Подобран ключ: {KeyId}");

        QueueFree();
    }
}
