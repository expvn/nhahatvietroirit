using UnityEngine;

namespace RoiRit.Core
{
    public enum StallType
    {
        ToHe = 0,
        PuppetWorkshop = 1,
        Souvenir = 2
    }

    [System.Serializable]
    public class SpecialPlayDefinition
    {
        public string playId;
        public string playTitle;
        [TextArea(2, 3)]
        public string description = "Gọi thêm 5 khách mỗi 5 giây, hiệu lực trong 3 phút.";
        public int coinCost = 300;
        public float durationSeconds = 180f;
        public int totalGuestsToSpawn = 180;
    }
}
