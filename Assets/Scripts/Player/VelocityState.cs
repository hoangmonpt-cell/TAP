namespace VStrike.Player
{
    /// <summary>
    /// Enumerates distinct locomotion velocity states used by weapons to calculate dynamic spread penalty.
    /// </summary>
    public enum VelocityState
    {
        Idle = 0,
        Walking = 1,
        Running = 2,
        Airborne = 3
    }
}
