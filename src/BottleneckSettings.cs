using System.Collections.Generic;
using BepInEx.Configuration;

namespace ProductionBottlenecks
{
    internal enum BlockedBuildingAction
    {
        FocusMap,
        OpenInspection
    }

    internal sealed class BottleneckSettings
    {
        private readonly ConfigEntry<bool> mouseHover;
        private readonly ConfigEntry<bool> controllerFocus;
        private readonly ConfigEntry<bool> buildingPanel;
        private readonly ConfigEntry<bool> listLauncher;
        private readonly ConfigEntry<BlockedBuildingAction> listAction;
        private readonly Dictionary<BlockerKind, ConfigEntry<bool>> filters;

        internal BottleneckSettings(ConfigFile config)
        {
            const string locations = "Warning Locations";
            mouseHover = config.Bind(locations, "MouseHover", true, "Show the mod's warning when pointing at a building with the mouse.");
            controllerFocus = config.Bind(locations, "ControllerWorldFocus", true, "Show the mod's warning on the building focused on the map with a controller.");
            buildingPanel = config.Bind(locations, "BuildingPanel", true, "Show the warning line in a building's inspection panel.");
            listLauncher = config.Bind(locations, "BlockedBuildingsLauncher", true, "Show the Blocked Buildings button in building panels.");
            listAction = config.Bind("Blocked Buildings", "RowAction", BlockedBuildingAction.FocusMap,
                "FocusMap visits the plot and opens its exact inspection panel when controller focus is ambiguous. OpenInspection opens that panel whenever available.");

            const string blockers = "Blocker Filters";
            filters = new Dictionary<BlockerKind, ConfigEntry<bool>>
            {
                [BlockerKind.MissingResource] = config.Bind(blockers, "MissingResources", true, "Include ingredient and deposit shortages in Blocked Buildings."),
                [BlockerKind.NoWorker] = config.Bind(blockers, "NoWorker", true, "Include buildings that need a worker in Blocked Buildings."),
                [BlockerKind.OutputFull] = config.Bind(blockers, "FullOutput", true, "Include buildings with full output storage in Blocked Buildings."),
                [BlockerKind.EmptyQueue] = config.Bind(blockers, "EmptyTaskQueue", true, "Include buildings that need a queued task in Blocked Buildings."),
                [BlockerKind.Weather] = config.Bind(blockers, "Weather", true, "Include weather restrictions in Blocked Buildings."),
                [BlockerKind.Other] = config.Bind(blockers, "GenericWarnings", true, "Include the generic Idle and Work blocked reasons in Blocked Buildings.")
            };
        }

        internal bool ShowWorldWarning(bool usingGamepad) => (usingGamepad ? controllerFocus : mouseHover).Value;
        internal bool ShowPanelWarning => buildingPanel.Value;
        internal bool ShowListLauncher => listLauncher.Value;
        internal BlockedBuildingAction RowAction => listAction.Value;

        internal bool Includes(BlockerKind blocker) => filters.TryGetValue(blocker, out var entry) && entry.Value;
    }
}
