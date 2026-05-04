using UnityEngine;

namespace GravityCourier
{
    public class CourierRushRoomDefinition
    {
        public int templateId;
        public string roomName;
        public int difficulty;

        public CourierRushRoomDefinition(int templateId, string roomName, int difficulty)
        {
            this.templateId = templateId;
            this.roomName = roomName;
            this.difficulty = difficulty;
        }
    }
}
