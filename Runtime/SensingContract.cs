using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Vurst.PluginSdk
{
    /// <summary>Image-relative coordinates: x right, y down, z provider-relative depth.
    /// Values may extend beyond the image; all components must be finite.</summary>
    public readonly struct SensingPoint
    {
        public float X { get; }
        public float Y { get; }
        public float Z { get; }
        public SensingPoint(float x, float y, float z)
        {
            if (!Finite(x) || !Finite(y) || !Finite(z))
                throw new ArgumentException("Landmark components must be finite.");
            X = x; Y = y; Z = z;
        }
        internal static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
    public enum HandSide { Unknown, Left, Right }
    public sealed class SensedHand
    {
        public HandSide Side { get; }
        public float Confidence { get; }
        public IReadOnlyList<SensingPoint> Landmarks { get; }
        public SensedHand(HandSide side, float confidence, IEnumerable<SensingPoint> landmarks)
        {
            if (!Enum.IsDefined(typeof(HandSide), side) || !SensingPoint.Finite(confidence) || confidence < 0 || confidence > 1)
                throw new ArgumentException("Invalid handedness.");
            var copy = new List<SensingPoint>(landmarks ?? throw new ArgumentNullException(nameof(landmarks)));
            if (copy.Count != 21) throw new ArgumentException("Expected 21 hand landmarks.");
            Side = side; Confidence = confidence; Landmarks = copy.AsReadOnly();
        }
    }
    /// <summary>One inference result, tied to an input frame. Empty detections are valid;
    /// expression scores are optional provider-named channels and never include raw pixels.</summary>
    public sealed class SensingFrame
    {
        public long Sequence { get; }
        public double TimestampSeconds { get; }
        public IReadOnlyList<SensingPoint> FaceLandmarks { get; }
        public IReadOnlyDictionary<string, float> Expressions { get; }
        public IReadOnlyList<SensedHand> Hands { get; }
        public bool HasFace => FaceLandmarks.Count > 0;
        public SensingFrame(long sequence, double timestampSeconds, IEnumerable<SensingPoint> face,
            IEnumerable<KeyValuePair<string, float>> expressions, IEnumerable<SensedHand> hands)
        {
            if (sequence < 0 || timestampSeconds < 0 || double.IsNaN(timestampSeconds) || double.IsInfinity(timestampSeconds))
                throw new ArgumentException("Invalid source time or sequence.");
            var faceCopy = new List<SensingPoint>(face ?? Array.Empty<SensingPoint>());
            var scores = new Dictionary<string, float>(StringComparer.Ordinal);
            if (expressions != null)
                foreach (var pair in expressions)
                {
                    if (string.IsNullOrWhiteSpace(pair.Key) || !SensingPoint.Finite(pair.Value) || pair.Value < 0 || pair.Value > 1)
                        throw new ArgumentException("Invalid expression.");
                    scores.Add(pair.Key, pair.Value);
                }
            var handCopy = new List<SensedHand>(hands ?? Array.Empty<SensedHand>());
            if (handCopy.Exists(hand => hand == null)) throw new ArgumentException("Null hand.");
            if (faceCopy.Count == 0 && scores.Count != 0) throw new ArgumentException("Expressions require a detected face.");
            Sequence = sequence; TimestampSeconds = timestampSeconds;
            FaceLandmarks = faceCopy.AsReadOnly();
            Expressions = new ReadOnlyDictionary<string, float>(scores);
            Hands = handCopy.AsReadOnly();
        }
    }
    /// <summary>Consumes explicit frames; does not open devices or persist image data.
    /// Implementations own inference scheduling; a successful empty frame clears stale tracking.</summary>
    public interface ISensingService : IVurstService
    {
        bool TryProcess(CameraFrame input, out SensingFrame result);
    }
}
