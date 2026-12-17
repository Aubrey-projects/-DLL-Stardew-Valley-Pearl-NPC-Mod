using StardewModdingAPI; // SMAPI Library
using StardewModdingAPI.Events; // SMAPI Events Library
using StardewValley;
using System; // Base C# System library

internal sealed class ModEntry : Mod // Defines a class SMAPI can reference
{
    public override void Entry(IModHelper helper) // Creates entry function SMAPI can call to start the mod
    {
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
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

}