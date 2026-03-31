namespace TLDHead.Tracking
{
    /// <summary>
    /// One frame of 6DoF head tracking data as received from AITrack via the
    /// OpenTrack UDP protocol (48 bytes: 6 little-endian doubles).
    /// Position values are in centimetres; rotation values are in degrees.
    /// </summary>
    public struct TrackingData
    {
        public double X;
        public double Y;
        public double Z;
        public double Yaw;
        public double Pitch;
        public double Roll;

        public static readonly TrackingData Zero = default;

        public override string ToString() =>
            $"Yaw={Yaw:F1} Pitch={Pitch:F1} Roll={Roll:F1}";
    }
}
