using Godot;

public partial class LockedDiary : Area3D, IInteractable, ILockable, IReadable
{
    [Export]
    public string RequiredKeyId { get; set; } = "diary_key";

    [Export(PropertyHint.MultilineText)]
    public string DiaryContent { get; set; } = "Записи в дневнике...";

    public bool IsLocked { get; private set; } = true;

    public bool TryUnlock(string keyId)
    {
        if (keyId != RequiredKeyId)
            return false;

        IsLocked = false;
        GD.Print("Дневник разблокирован!");
        return true;
    }

    public void Interact(Player player)
    {
        if (IsLocked)
        {
            if (player.HasKey(RequiredKeyId))
                TryUnlock(RequiredKeyId);
            else
                GD.Print("Дневник заперт. Нужен ключ!");

            return;
        }

        Read(player);
    }

    public void Read(Player player)
    {
        player.ShowReadingPanel(DiaryContent);
    }
}