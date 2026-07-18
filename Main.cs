using System;
using GTA;
using GTA.Math;
using LemonUI.Menus;

namespace NavAi
{
    public class Main : Script
    {
        private bool isFirstTimeInVehicle = true;
        private bool hasNavigationStarted = false;

        private Vehicle currentVehicle = null;
        private bool vehicleHasGPS = false;

        private readonly GPS gps = new GPS();
        private readonly NavigationManager navigationManager = new NavigationManager();

        private readonly Menu menu = new Menu();

        private int lastNavigationUpdate;

        public Main()
        {
            Tick += OnTick;
            Interval = 0;
        }

        private void OnTick(object sender, EventArgs e)
        {
            menu.Process();
            if (Game.GameTime - lastNavigationUpdate < 500)
                return;

            lastNavigationUpdate = Game.GameTime;

            
            try
            {
                Ped player = Game.Player.Character;
                // Player left the vehicle
                if (!player.IsInVehicle())
                {
                    isFirstTimeInVehicle = true;
                    hasNavigationStarted = false;

                    currentVehicle = null;
                    vehicleHasGPS = false;

                    navigationManager.Reset();
                    return;
                }

                ScriptSettings settings = ScriptSettings.Load("scripts\\RoutePilot.ini");
                bool isVoiceEnabled = settings.GetValue("Navigation", "VoiceAnnouncements", true);

                if (!isVoiceEnabled)
                {
                    navigationManager.Reset();
                    hasNavigationStarted = false;
                    return;
                    // No need to do this as user does not want voice announcements
                }

                Vehicle vehicle = player.CurrentVehicle;

                // Ignore unsupported vehicles
                if (vehicle == null ||
                    vehicle.IsAircraft ||
                    vehicle.IsBicycle ||
                    vehicle.IsMotorcycle ||
                    vehicle.IsBoat)
                {
                    return;
                }

                // Vehicle changed
                if (vehicle != currentVehicle)
                {
                    currentVehicle = vehicle;
                    vehicleHasGPS = DoesVehicleHaveGPS(vehicle);

                    hasNavigationStarted = false;
                    navigationManager.Reset();
                }

                // Vehicle doesn't have GPS
                if (!vehicleHasGPS)
                    return;

                // First time entering vehicle
                if (isFirstTimeInVehicle)
                {
                    isFirstTimeInVehicle = false;

                    // Optional startup sound
                    // navigationManager.PlayCalculating();
                }

                Blip waypoint = World.WaypointBlip;

                // No waypoint
                if (waypoint == null || !waypoint.Exists())
                {
                    if (navigationManager.HasPreviousTurn)
                    {
                        navigationManager.PlayArrived();
                    }

                    hasNavigationStarted = false;
                    navigationManager.Reset();
                    return;
                }

                // Waypoint created
                if (!hasNavigationStarted)
                {
                    hasNavigationStarted = true;
                    navigationManager.PlayCalculating();
                }

                NavigationInfo navigationInfo = gps.GetTurn(waypoint.Position);

                if (navigationInfo == null)
                    return;

                float speed = vehicle.Speed;

                navigationManager.Update(navigationInfo, speed);
            }
            catch (Exception ex)
            {
                GTA.UI.Screen.ShowSubtitle(ex.ToString(), 5000);
            }
        }

        private bool DoesVehicleHaveGPS(Vehicle vehicle)
        {
            switch (vehicle.ClassType)
            {
                case VehicleClass.Sedans:
                case VehicleClass.Coupes:
                case VehicleClass.SUVs:
                case VehicleClass.Sports:
                case VehicleClass.Super:
                case VehicleClass.SportsClassics:
                    return true;

                default:
                    return false;
            }
        }
    }
}