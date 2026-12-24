namespace MonitorKontrol.Monitors
{
    /// <summary>A setting's current value and the highest value the monitor accepts for it.</summary>
    public struct VcpValue
    {
        public VcpValue(int current, int maximum)
        {
            Current = current;
            Maximum = maximum;
        }

        public int Current { get; }
        public int Maximum { get; }

        public VcpValue WithCurrent(int current)
        {
            return new VcpValue(current, Maximum);
        }
    }
}
