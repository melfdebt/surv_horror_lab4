using Godot;
using System;

public partial class Book : Area3D, IInteractable, IReadable
{
    [Export(PropertyHint.MultilineText)]
    public string BookContent { get; set; } = "";

    public void Interact(Player player)
    {
        Read(player);
    }

    public void Read(Player player)
    {
        player.ShowReadingPanel(BookContent);
    }
}
