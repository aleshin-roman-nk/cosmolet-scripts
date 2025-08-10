namespace ship
{
    [System.Serializable]
    public class ShipStates
    {
        public float MaxTilt;
        public float MaxLateralSpeed;
        public float TiltSpeed;
        public float MaxForwardSpeed;
        public float[] TurnLevels;
    
        public int Armor;
        public int Price;
        public int RepairPrice;
    }
}
