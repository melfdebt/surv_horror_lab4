using Godot;

public partial class GhostEnemy : CharacterBody3D, IDamageable
{
    [Export]
    public float SlowDuration { get; set; } = 2.0f;

    [Export]
    public float SlowSpeed { get; set; } = 1.0f;

	[Export]
	public Node3D PatrolPoints { get; set; }

	private Godot.Collections.Array<Marker3D> _patrolMarkers = new Godot.Collections.Array<Marker3D>();

	private Marker3D _currentPatrolPoint;

    private MoveComponent _moveComponent;
	private VisibilityComponent _visibilityComponent;
    private float _normalSpeed;
    private float _slowTimer = 0f;


	private float _attackTimer = 0f;

	[Export]
	public float AttackInterval { get; set; } = 1.0f;

	[Export]
	public float AttackDamage { get; set; } = 1.0f;


	private void AttackFurniture(Node3D target, double delta)
	{
		GD.Print($"Проверка атаки. Расстояние: {GlobalPosition.DistanceTo(target.GlobalPosition)}");
    	if (_attackTimer > 0)
    	{
        	_attackTimer -= (float)delta;
        	return;
    	}

    	if (GlobalPosition.DistanceTo(target.GlobalPosition) <= 3.5f)
    	{
        	if (target is IDamageable damageable)
        	{
            	damageable.TakeDamage(AttackDamage);
            	GD.Print("Призрак атакует мебель!");
            	_attackTimer = AttackInterval;
        	}
    	}
	}

    public override void _Ready()
    {
        _moveComponent = GetNode<MoveComponent>("MoveComponent");
        _normalSpeed = _moveComponent.Speed;
		_visibilityComponent = GetNode<VisibilityComponent>("VisibilityComponent");
		if (PatrolPoints != null)
		{
    		foreach (Node child in PatrolPoints.GetChildren())
    		{
        		if (child is Marker3D marker)
            		_patrolMarkers.Add(marker);
    		}
		}
		GetNode<Area3D>("ContactArea").BodyEntered += OnContact;
    }

	private void OnContact(Node3D body)
	{
    	if (body is Player player)
    	{
        	player.LoseGame();
    	}
	}


    public override void _Process(double delta)
    {
        if (_slowTimer > 0)
        {
            _slowTimer -= (float)delta;

            if (_slowTimer <= 0)
            {
                _slowTimer = 0;
                _moveComponent.Speed = _normalSpeed;
                GD.Print("Призрак восстановил скорость.");
            }
        }
		Node3D visibleTarget = _visibilityComponent.CurrentTarget;
		if (visibleTarget != null && !GodotObject.IsInstanceValid(visibleTarget))
		{
    		visibleTarget = null;
		}
		if (visibleTarget != null)
    		GD.Print($"Призрак видит цель: {visibleTarget.Name}");

		if (visibleTarget != null)
		{
    		_moveComponent.SetTarget(visibleTarget);
    		_currentPatrolPoint = null;

    		if (visibleTarget is IDamageable && visibleTarget is not Player)
    		{
        		AttackFurniture(visibleTarget, delta);
    		}
    		else
    		{
        		_attackTimer = 0;
    		}
		}
		else
		{
    		// Если никого не видит — патрулирует.
    		if (_currentPatrolPoint == null ||
        		GlobalPosition.DistanceTo(_currentPatrolPoint.GlobalPosition) <= _moveComponent.StopDistance)
    		{
        		ChooseRandomPatrolPoint();
    		}

    		_moveComponent.SetTarget(_currentPatrolPoint);
		}
		SetAlwaysVisible();
    }

	// Делает Призрака постоянно видимым.
	public void SetAlwaysVisible()
	{
    	GetNode<MeshInstance3D>("MeshInstance3D").Visible = true;
	}

	// Скрывает Призрака.
	public void SetHidden()
	{
    	GetNode<MeshInstance3D>("MeshInstance3D").Visible = false;
	}

    // Получение урона временно замедляет Призрака.
    public void TakeDamage(float amount)
    {
        _moveComponent.Speed = SlowSpeed;
        _slowTimer = SlowDuration;

        GD.Print("Призрак замедлен!");
    }

	private void ChooseRandomPatrolPoint()
	{
    	if (_patrolMarkers.Count == 0)
        	return;

    	int index = GD.RandRange(0, _patrolMarkers.Count - 1);

    	// Стараемся не выбирать ту же точку повторно.
    	if (_patrolMarkers.Count > 1 && _patrolMarkers[index] == _currentPatrolPoint)
        	index = (index + 1) % _patrolMarkers.Count;

    	_currentPatrolPoint = _patrolMarkers[index];
	}
}