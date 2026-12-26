using Godot;
public partial class Door : Node3D, IInteractable, ILockable
{
    [Export]
    public string RequiredKeyId { get; set; } = "door_key";

    [Export]
    public float OpenAngle { get; set; } = 90f;

    public bool IsLocked { get; private set; } = true;
    private bool _isOpen = false;
	private AnimationPlayer _animationPlayer;


	public override void _Ready()
	{
    	_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
	}
    public bool TryUnlock(string keyId)
    {
        if (keyId != RequiredKeyId)
            return false;

        IsLocked = false;
        GD.Print("Дверь разблокирована!");
        return true;
    }

    public void Interact(Player player)
    {
        if (IsLocked)
        {
            if (player.HasKey(RequiredKeyId))
                TryUnlock(RequiredKeyId);
            else
                GD.Print("Дверь заперта. Нужен ключ!");

            return;
        }

        _isOpen = !_isOpen;

		if (_isOpen)
		{
    		_animationPlayer.Play("Open");
		}
		else
		{
    		_animationPlayer.PlayBackwards("Open");
		}
    }
}