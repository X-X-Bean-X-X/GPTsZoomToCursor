using System;
using Colossal.UI.Binding;
using Game;
using Game.SceneFlow;
using Game.UI;

namespace GPTZoomToCursor
{
    public sealed class ToolbarSystem : UISystemBase
    {
        private const string Group = "GPTZoomToCursorToolbar";

        protected override void OnCreate()
        {
            base.OnCreate();
            BindToggle("enabled", settings => settings.EnableMod, (settings, value) => settings.EnableMod = value);
            BindToggle("zoomOut", settings => settings.ZoomOutFromCursor,
                (settings, value) => settings.ZoomOutFromCursor = value);
            BindToggle("automaticTilt", settings => settings.EnableAutomaticCameraTilt,
                (settings, value) => settings.EnableAutomaticCameraTilt = value);
        }

        private void BindToggle(string key, Func<ZoomToCursorSettings, bool> get, Action<ZoomToCursorSettings, bool> set)
        {
            AddUpdateBinding(new GetterValueBinding<bool>(Group, key, () =>
            {
                var settings = Mod.Options;
                return settings != null && get(settings);
            }));

            AddBinding(new TriggerBinding<bool>(Group, key + "Changed", value =>
            {
                var settings = ActiveSettings();
                if (settings == null || get(settings) == value)
                    return;

                set(settings, value);
                settings.ApplyAndSave();
            }));
        }

        private static ZoomToCursorSettings ActiveSettings()
        {
            var game = GameManager.instance;
            if (game == null || game.gameMode != GameMode.Game || game.isGameLoading)
                return null;

            return Mod.Options;
        }
    }
}
