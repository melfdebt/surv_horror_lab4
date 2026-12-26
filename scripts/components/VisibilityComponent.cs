using Godot;

[GlobalClass]
public partial class VisibilityComponent : Node
{
    private CharacterBody3D _ghost;
    private Area3D _detectionArea;
    private RayCast3D _sightRay;
    private MoveComponent _moveComponent;
	public Node3D CurrentTarget { get; private set; }

    private Godot.Collections.Array<Node3D> _detectedBodies =
        new Godot.Collections.Array<Node3D>();

    public override void _Ready()
    {
        _ghost = GetParent<CharacterBody3D>();
        _detectionArea = _ghost.GetNode<Area3D>("DetectionArea");
        _sightRay = _ghost.GetNode<RayCast3D>("SightRay");
        _moveComponent = _ghost.GetNode<MoveComponent>("MoveComponent");

        // Не позволяем лучу сталкиваться с самим Призраком.
        _sightRay.AddException(_ghost);

        _detectionArea.BodyEntered += OnBodyEntered;
        _detectionArea.BodyExited += OnBodyExited;

        // Проверяем тела, которые уже находились в зоне при запуске.
        foreach (Node3D body in _detectionArea.GetOverlappingBodies())
        {
            OnBodyEntered(body);
        }
    }

    private void OnBodyEntered(Node3D body)
	{
    	//GD.Print("Призрак обнаружил объект: ", body.Name);

    	if (body is Player || body is IDamageable)
    	{
        	if (!_detectedBodies.Contains(body))
            	_detectedBodies.Add(body);

        	GD.Print("Объект добавлен в список целей!");
    	}
	}

    private void OnBodyExited(Node3D body)
    {
        _detectedBodies.Remove(body);
    }

    public override void _Process(double delta)
    {
        Node3D target = null;

        // Сначала ищем игрока, которого Призрак действительно видит.
        foreach (Node3D body in _detectedBodies)
        {
            if (GodotObject.IsInstanceValid(body) &&
                body is Player &&
                CanSee(body))
            {
                target = body;
                break;
            }
        }

        // Если игрока не видно, ищем разрушаемый предмет.
        if (target == null)
        {
            foreach (Node3D body in _detectedBodies)
            {
                if (GodotObject.IsInstanceValid(body) &&
                    body is IDamageable &&
                    CanSee(body))
                {
                    target = body;
                    break;
                }
            }
        }

        if (target != null && !GodotObject.IsInstanceValid(target))
            target = null;

        CurrentTarget = target;
    }

    private bool CanSee(Node3D target)
{
    _sightRay.TargetPosition =
        _sightRay.ToLocal(target.GlobalPosition);

    _sightRay.ForceRaycastUpdate();

    if (!_sightRay.IsColliding())
    {
        GD.Print("Луч ни во что не попал");
        return false;
    }

    Node collider = _sightRay.GetCollider() as Node;

    //GD.Print("Луч попал в: ", collider.Name);

    while (collider != null)
    {
        if (collider == target)
            return true;

        collider = collider.GetParent();
    }

    return false;
}
}