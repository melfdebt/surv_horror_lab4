
using Godot;


public partial class Note : Area3D, IInteractable
{
    private bool _collected = false;

    public void Interact(Player player)
	{
    	if (_collected)
        	return;

    	_collected = true;

    	player.AddNote();

    	GD.Print("Записка подобрана!");

    	QueueFree();
	}
}

