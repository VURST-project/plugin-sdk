using System;
using System.Collections.Generic;

namespace Vurst.PluginSdk
{
    public sealed class CameraDevice
    {
        public string Id { get; }
        public string DisplayName { get; }
        public CameraDevice(string id, string displayName)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Device ID required.", nameof(id));
            Id = id; DisplayName = displayName ?? id;
        }
    }

    /// <summary>Immutable CPU RGBA8 snapshot; the producer may immediately reuse its input buffer.
    /// Pixel rows are in provider order, described by RotationDegrees and VerticallyMirrored.
    /// Timestamp is monotonic acquisition time, in seconds, not wall time.</summary>
    public sealed class CameraFrame
    {
        readonly byte[] _rgba;
        public int Width { get; }
        public int Height { get; }
        public int RotationDegrees { get; }
        public bool VerticallyMirrored { get; }
        public long Sequence { get; }
        public double TimestampSeconds { get; }
        public ReadOnlySpan<byte> Rgba => _rgba;
        public CameraFrame(int width, int height, int rotationDegrees, bool verticallyMirrored,
            long sequence, double timestampSeconds, ReadOnlySpan<byte> rgba)
        {
            if (width <= 0 || height <= 0 || width > 8192 || height > 8192 ||
                rgba.Length != (long)width * height * 4) throw new ArgumentException("Invalid RGBA8 dimensions.");
            if (rotationDegrees != 0 && rotationDegrees != 90 && rotationDegrees != 180 && rotationDegrees != 270)
                throw new ArgumentException("Rotation must be a right angle.");
            if (sequence < 0 || timestampSeconds < 0 || double.IsNaN(timestampSeconds) || double.IsInfinity(timestampSeconds))
                throw new ArgumentException("Invalid frame time or sequence.");
            Width = width; Height = height; RotationDegrees = rotationDegrees;
            VerticallyMirrored = verticallyMirrored; Sequence = sequence; TimestampSeconds = timestampSeconds;
            _rgba = rgba.ToArray();
        }
    }

    public interface ICameraService : IVurstService
    {
        IReadOnlyList<CameraDevice> ListDevices();
        void SelectDevice(string id);
        bool TryReadFrame(out CameraFrame frame);
    }
}
