namespace OSK.Petra.Settings.Attributes;

public class GameSettingAttribute<TValue>: GameSettingAttribute
{
    public TValue? Default { get; set; }
}
