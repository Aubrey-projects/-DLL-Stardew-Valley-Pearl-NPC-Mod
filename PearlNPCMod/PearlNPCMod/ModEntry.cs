using StardewModdingAPI; // SMAPI Library
using StardewValley;
using System; // Base C# System library

/// <summary>The mod entry point.</summary>
internal sealed class ModEntry : Mod // Defines a class SMAPI can reference
{
    /// <summary>The mod entry point, called after the mod is first loaded.</summary>
    /// <param name="helper">Provides simplified APIs for writing mods.</param>
    public override void Entry(IModHelper helper) // Creates entry function SMAPI can call to start the mod
    {
        helper.Events.Player.Warped += Player_Warped;
    }

    private void Player_Warped(object sender, StardewModdingAPI.Events.WarpedEventArgs e)
    {
        if (e.NewLocation.Name == "Town")
        {
            Game1.hudMessages.Add(new HUDMessage("Welcome Pearl to the town!", HUDMessage.error_type));
        }
    }
}