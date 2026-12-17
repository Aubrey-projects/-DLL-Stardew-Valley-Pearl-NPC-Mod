using StardewModdingAPI; // SMAPI Library
using StardewModdingAPI.Events; // SMAPI Events Library
using StardewValley;
using System.Collections.Generic; // C# Collections library
using System; // Base C# System library

internal sealed class ModEntry : Mod // Defines a class SMAPI can reference
{
    public override void Entry(IModHelper helper) // Creates entry function SMAPI can call to start the mod
    {
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.Content.AssetRequested += this.OnAssetRequested;
    }

    private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || e.Button != SButton.F8)
            return;

        var player = Game1.player;
        var locationName = player.currentLocation?.Name ?? "Unknown location";
        var tilePosition = player.TilePoint;

        Game1.addHUDMessage(
            new HUDMessage(
                $"Location: {locationName}, Coordinates: {tilePosition.X}, {tilePosition.Y}",
                HUDMessage.error_type));
    }

    private void OnAssetRequested(object sender, AssetRequestedEventArgs e)
    {
        if (!e.NameWithoutLocale.IsEquivalentTo(
            "Characters/schedules/AubreyJensen.PearlNPC_Pearl"))
        {
            return;
        }

        e.LoadFrom(
            () => new Dictionary<string, string>
            {
                ["spring"] = this.BuildSchedule(),
                ["summer"] = this.BuildSchedule(),
                ["fall"] = this.BuildSchedule(),
                ["winter"] = this.BuildSchedule()
            },
            AssetLoadPriority.Medium);
    }

    private string BuildSchedule()
    {
        var points = new (int X, int Y, int Direction)[]
        {
            (28, 5, 2),
            (26, 5, 1),
            (26, 8, 2),
            (23, 8, 3),
            (23, 12, 0),
            (31, 12, 1),
            (31, 7, 2),
            (28, 7, 3)
        };

        var stops = new List<string>();

        const int firstStop = 7 * 60;
        const int lastStop = 22 * 60;
        const int interval = 10;

        for (int minutes = firstStop, index = 0;
             minutes <= lastStop;
             minutes += interval, index++)
        {
            var point = points[index % points.Length];
            int time = minutes / 60 * 100 + minutes % 60;

            stops.Add(
                $"{time} Beach {point.X} {point.Y} {point.Direction}");
        }

        return string.Join("/", stops);
    }

}