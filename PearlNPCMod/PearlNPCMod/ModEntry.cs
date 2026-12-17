using StardewModdingAPI; // SMAPI Library
using StardewModdingAPI.Events; // SMAPI Events Library
using StardewValley;
using System.Collections.Generic; // C# Collections library
using System; // Base C# System library

internal sealed class ModEntry : Mod // Defines a class SMAPI can reference
{
    public override void Entry(IModHelper helper) // Creates entry function SMAPI can call to start the mod
    {
        // When SMAPI loads the mod, this will handle the events/input that happen.
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.Content.AssetRequested += this.OnAssetRequested;
    }

    // The purpose of this function was to get the location and coordinates of the player to make it easier to then map the custom NPC's walk pattern to the correct locations.
    private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
    {
        // This checks to see whether the world is ready to receive input, if it's not, it will return and not run the rest of the code. (this is so that problems don't occur.)
        // It also checks to see if F8 was pressed, if not, it will return as well.
        if (!Context.IsWorldReady || e.Button != SButton.F8)
            return;

        // Holds the player's reference in a variable
        var player = Game1.player;
        // Uses that reference to find the current location
        var locationName = player.currentLocation?.Name ?? "Unknown location";
        // Uses the player's reference to find the current tile position (The player's coordinates)
        var tilePosition = player.TilePoint;


        // This displays a message on the screen with the player's current location and coordiantes. 
        Game1.addHUDMessage(
            new HUDMessage(
                $"Location: {locationName}, Coordinates: {tilePosition.X}, {tilePosition.Y}",
                HUDMessage.error_type));
    }

    // While I could make a schedule for the NPC to walk around with the Content Patcher in a json file, I wanted the NPC to pace around on the beach, instead of standing still.
    // To avoid writing a thousand lines of json for a single day, I wrote a function to generate the schedule and have them walk in a loop.
    private void OnAssetRequested(object sender, AssetRequestedEventArgs e)
    {
        // This will replace Pearl's schedule asset with the custom schedule we will make. (Only Pearl and no other NPC)
        if (!e.NameWithoutLocale.IsEquivalentTo(
            "Characters/schedules/AubreyJensen.PearlNPC_Pearl"))
        {
            return;
        }

        // Here we request all the season schedules, so that we can have her walk year round
        // (In the future, I might change this to have a different schedule depending on season)
        e.LoadFrom(
            () => new Dictionary<string, string>
            {
                // This will call the BuildSchedule function to generate the schedule for each season.
                ["spring"] = this.BuildSchedule(),
                ["summer"] = this.BuildSchedule(),
                ["fall"] = this.BuildSchedule(),
                ["winter"] = this.BuildSchedule()
            },
            // This'll allow other schedules to have priority if something else overrides this.
            // (Helps with mod compatibility with other ones)
            AssetLoadPriority.Medium);
    }

    private string BuildSchedule()
    {
        // Using the coordinates that I mapped out on the beach, using the OnButtonPressed function,
        // I made the loop that I want Pearl to walk in.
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

        // The route begins at 7:00 AM and ends at 10:00 PM, with a stop every 10 minutes.
        const int firstStop = 7 * 60;
        const int lastStop = 22 * 60;
        const int interval = 10;

        for (int minutes = firstStop, index = 0;
             minutes <= lastStop;
             minutes += interval, index++)
        {
            // This will loop through the points array, and when it reaches the end, it will start over at the beginning.
            // This is so that Pearl will continue to loop her walk pattern until the end of the day.
            var point = points[index % points.Length];

            // Stardew Valley uses a time format of HHMM, so we need to convert the minutes into that format.
            int time = minutes / 60 * 100 + minutes % 60;

            stops.Add(
                $"{time} Beach {point.X} {point.Y} {point.Direction}");
        }

        // The schedule is a string of stops separated by slashes, so we join the list of stops into a single string.
        return string.Join("/", stops);
    }

}