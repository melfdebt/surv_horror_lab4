using Godot;

[GlobalClass]
public partial class MoveComponent : Node
{
    [Export]
    public float Speed { get; set; } = 3.0f;

    [Export]
    public float StopDistance { get; set; } = 3.0f;

    private CharacterBody3D _body;
    private Node3D _target;

    private float _freezeTimer = 0f;

    public bool IsMovementDisabled { get; set; } = false;

    public override void _Ready()
    {
        _body = GetParent<CharacterBody3D>();
    }

    // Назначаем цель для движения.
    public void SetTarget(Node3D target)
{
    _target = target;

    if (_target != null)
        GD.Print($"Призрак направляется к: {_target.Name}");
}

    // Временно останавливаем Призрака.
    public void Freeze(float duration)
    {
        _freezeTimer = Mathf.Max(_freezeTimer, duration);
        IsMovementDisabled = true;
    }

    
public override void _PhysicsProcess(double delta)
{
    if (_freezeTimer > 0)
    {
        _freezeTimer -= (float)delta;

        if (_freezeTimer <= 0)
        {
            _freezeTimer = 0;
            IsMovementDisabled = false;
        }
    }

    // Проверяем, существует ли цель
    if (_target != null && !GodotObject.IsInstanceValid(_target))
        _target = null;

    if (IsMovementDisabled || _target == null ||
    !GodotObject.IsInstanceValid(_target))
    {
        
        _body.Velocity = Vector3.Zero;
        _body.MoveAndSlide();
        return;
    }
    GD.Print($"Движение: {IsMovementDisabled}, цель: {_target?.Name}");
    Vector3 direction = _target.GlobalPosition - _body.GlobalPosition;
    direction.Y = 0;

    float distance = direction.Length();
    GD.Print($"Расстояние: {distance}, скорость: {Speed}, направление: {direction}");
    if (distance <= StopDistance)
    {
        _body.Velocity = Vector3.Zero;
    }
    else
    {
        direction = direction.Normalized();
        _body.Velocity = direction * Speed;
    }

    _body.MoveAndSlide();
}

}