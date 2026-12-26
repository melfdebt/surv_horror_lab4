using Godot;
using System;

[GlobalClass]
public partial class Player : CharacterBody3D
{
    private float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    [Export]
    private float Speed = 5.0f;
    [Export]
    private float MouseSensitivity = 0.002f;
    [Export]
    private Godot.Collections.Array<Node> Inventory = new Godot.Collections.Array<Node>();
    private int _notesCollected = 0;
    private bool _won = false;
    private bool _lost = false;
    private bool _isReading = false;

    private Godot.Collections.Array<string> _keys =
    new Godot.Collections.Array<string>();

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
        RayCast3D rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
        rayCast.AddException(this);
    }

    public override void _PhysicsProcess(double delta)
    {

        if (_won || _lost)
        {
            Velocity = Vector3.Zero;
            MoveAndSlide();
            return;
        }

        if (_isReading)
        {
            Velocity = Vector3.Zero;
            return;
        }


        Vector3 velocity = Velocity;
        velocity.Y -= gravity * (float)delta;

        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        Vector3 movementDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = movementDirection.X * Speed;
        velocity.Z = movementDirection.Z * Speed;
        
        Velocity = velocity;
        MoveAndSlide();
    }


    public void LoseGame()
    {
        GD.Print("LoseGame вызван!");
        if (_won || _lost)
            return;

        _lost = true;

        Label message = GetNode<Label>("CanvasLayer/CameraLabel");
        message.Text = "GAME OVER!";
        message.Visible = true;
        message.Modulate = Colors.Red;
        message.ZIndex = 100;
    }

    
    public override void _Process(double delta)
    {
        Panel reading_panel = GetNode<Panel>("CanvasLayer/ReadingPanel");

        if (reading_panel.Visible && Input.IsActionJustPressed("close_reading"))
        {
            reading_panel.Visible = false;

            Label text = GetNode<Label>("CanvasLayer/ReadingPanel/BookText");
            text.Text = "";
            _isReading = false;
            return;
        }

        if (_won || _lost)
            return;

        Label label = GetNode<Label>("CanvasLayer/CameraLabel");
        RayCast3D rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");

        rayCast.ForceRaycastUpdate();

        Node target = rayCast.GetCollider() as Node;

        while (target != null && target is not IInteractable)
        {
            target = target.GetParent();
        }

        if (target is IInteractable interactable)
        {
            label.Text = $"Press 'E' to interact with {target.Name}";

            if (Input.IsActionJustPressed("interact"))
            {
                interactable.Interact(this);
            }
        }
        else
        {
            label.Text = "";
        }
    }

    public void AddNote()
    {
        if (_won)
            return;

        _notesCollected++;

        Label counter = GetNode<Label>("CanvasLayer/LabelItemsNumber");
        counter.Text = _notesCollected.ToString();

        if (_notesCollected >= 8)
        {
            GD.Print("ПОБЕДА! СЧЁТЧИК ДОСТИГ 8");
            _won = true;

            Label message = GetNode<Label>("CanvasLayer/CameraLabel");
            message.Text = "YOU WIN!";
        }
    }

    public void ShowReadingPanel(string content)
    {
        Panel panel = GetNode<Panel>("CanvasLayer/ReadingPanel");
        Label text = GetNode<Label>("CanvasLayer/ReadingPanel/BookText");

        text.Text = content;
        panel.Visible = true;

        _isReading = true;
    }
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            Camera3D camera = GetNode<Camera3D>("Camera3D");
            camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
            Vector3 cameraRotation = camera.Rotation;
            cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
            camera.Rotation = cameraRotation;
        }
        if (@event.IsActionPressed("quit"))
        {
            GetTree().Quit();
        }
    }

    public void AddKey(string keyId)
    {
        if (!_keys.Contains(keyId))
        {
            _keys.Add(keyId);
            GD.Print($"Ключ добавлен в инвентарь: {keyId}");
        }
    }

    public bool HasKey(string keyId)
    {
        return _keys.Contains(keyId);
    }

}
