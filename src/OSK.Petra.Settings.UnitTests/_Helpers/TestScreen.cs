namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestScreen
{
    public List<TestResolution> Resolutions { get; } = [new(1280, 720), new(1920, 1080)];

    public TestResolution? NativeResolution { get; set; }
}
