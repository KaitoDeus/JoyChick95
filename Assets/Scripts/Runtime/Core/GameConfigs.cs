using UnityEngine;

namespace JoyChick95
{
    /// <summary>Data-driven parody menu item configuration (no real-world brand names).</summary>
    [CreateAssetMenu(fileName = "MenuItemSO", menuName = "JoyChick95/Menu Item Config")]
    public class MenuItemSO : ScriptableObject
    {
        public MenuItemType itemType;
        public string displayNameEn;
        public string displayNameVi;
        public int priceVnd = 45000;
        public float prepDurationSec = 6f;
        public StationCode sourceStation = StationCode.Fryman;
        public bool requiresDrinkAtSoda = true;
    }

    /// <summary>Static configuration mapping stations, departments, and default Ground/Upper floor rules.</summary>
    [CreateAssetMenu(fileName = "StationConfigSO", menuName = "JoyChick95/Station Config")]
    public class StationConfigSO : ScriptableObject
    {
        public StationCode stationCode;
        public Department department;
        public string labelEn;
        public string labelVi;
        public string taskNoteEn;
        public string taskNoteVi;
        public FloorZoneId defaultZone;
        public float fryCookDurationSec = 9.5f;
        public float holdingTimeLimitSec = 60f;
        public float dumbwaiterTransitSec = 2f;
    }
}
