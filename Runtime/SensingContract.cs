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
    /// <summary>Unit quaternion rotating the canonical neutral face into upright camera coordinates.
    /// +X image right, +Y image up, +Z toward camera (right-handed). No world calibration applied.</summary>
    public readonly struct SensingRotation
    {
        public float X { get; }
        public float Y { get; }
        public float Z { get; }
        public float W { get; }
        public SensingRotation(float x, float y, float z, float w)
        {
            var norm = Math.Sqrt((double)x*x + (double)y*y + (double)z*z + (double)w*w);
            if (double.IsNaN(norm) || double.IsInfinity(norm) || norm < 1e-12)
                throw new ArgumentException("Rotation must be finite and nonzero.");
            X = (float)(x/norm); Y = (float)(y/norm); Z = (float)(z/norm); W = (float)(w/norm);
        }
        internal bool IsValid => X != 0 || Y != 0 || Z != 0 || W != 0;
    }
    /// <summary>Relative gaze cue: +X image right, +Y image up for a frontal neutral head.
    /// Both components range from -1 to 1; not calibrated eye angle or gaze confidence.</summary>
    public readonly struct SensingGaze
    {
        public float X { get; }
        public float Y { get; }
        public SensingGaze(float x, float y)
        {
            if (!SensingPoint.Finite(x) || !SensingPoint.Finite(y) || Math.Abs(x)>1 || Math.Abs(y)>1)
                throw new ArgumentException("Gaze components must be finite and between -1 and 1.");
            X = x; Y = y;
        }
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
    /// <summary>Canonical anatomical 33-point body indices shared by sensing providers.</summary>
    public enum BodyLandmark
    {
        Nose, LeftEyeInner, LeftEye, LeftEyeOuter, RightEyeInner, RightEye, RightEyeOuter,
        LeftEar, RightEar, MouthLeft, MouthRight,
        LeftShoulder, RightShoulder, LeftElbow, RightElbow, LeftWrist, RightWrist,
        LeftPinky, RightPinky, LeftIndex, RightIndex, LeftThumb, RightThumb,
        LeftHip, RightHip, LeftKnee, RightKnee, LeftAnkle, RightAnkle,
        LeftHeel, RightHeel, LeftFootIndex, RightFootIndex
    }

    /// <summary>Body position with optional visibility/presence probabilities in [0,1].
    /// A missing probability is unknown, never an assertion that a joint is visible.</summary>
    public readonly struct SensingBodyPoint
    {
        public SensingPoint Point { get; }
        public float? Visibility { get; }
        public float? Presence { get; }
        public SensingBodyPoint(SensingPoint point, float? visibility = null, float? presence = null)
        {
            bool Valid(float? value) => !value.HasValue || (SensingPoint.Finite(value.Value) && value.Value >= 0 && value.Value <= 1);
            if (!Valid(visibility) || !Valid(presence)) throw new ArgumentException("Invalid body landmark confidence.");
            Point = point; Visibility = visibility; Presence = presence;
        }
    }

    /// <summary>One detected body; both landmark sets have 33 entries in BodyLandmark order.
    /// Image coordinates are normalized upright image-relative X right, Y down, Z provider-relative.
    /// World coordinates are estimated metric, hip-centered (+X image right, +Y down, +Z away
    /// from camera); not absolute position, camera extrinsics or ground-truth dimensions.</summary>
    public sealed class SensedBody
    {
        public const int LandmarkCount = 33;
        public IReadOnlyList<SensingBodyPoint> ImageLandmarks { get; }
        public IReadOnlyList<SensingBodyPoint> WorldLandmarks { get; }
        public SensedBody(IEnumerable<SensingBodyPoint> imageLandmarks, IEnumerable<SensingBodyPoint> worldLandmarks)
        {
            var image = new List<SensingBodyPoint>(imageLandmarks ?? throw new ArgumentNullException(nameof(imageLandmarks)));
            var world = new List<SensingBodyPoint>(worldLandmarks ?? throw new ArgumentNullException(nameof(worldLandmarks)));
            if (image.Count != LandmarkCount || world.Count != LandmarkCount)
                throw new ArgumentException("Expected 33 image and world body landmarks.");
            ImageLandmarks = image.AsReadOnly();
            WorldLandmarks = world.AsReadOnly();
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
        public SensingRotation? HeadRotation { get; }
        public SensingGaze? LeftEyeGaze { get; }
        public SensingGaze? RightEyeGaze { get; }
        public bool HasFace => FaceLandmarks.Count > 0;
        public SensedBody Body { get; }
        public bool HasBody => Body != null;
        public SensingFrame(long sequence, double timestampSeconds, IEnumerable<SensingPoint> face,
            IEnumerable<KeyValuePair<string, float>> expressions, IEnumerable<SensedHand> hands)
            : this(sequence, timestampSeconds, face, expressions, hands, null, null, null) { }

        public SensingFrame(long sequence, double timestampSeconds, IEnumerable<SensingPoint> face,
            IEnumerable<KeyValuePair<string, float>> expressions, IEnumerable<SensedHand> hands,
            SensingRotation? headRotation, SensingGaze? leftEyeGaze, SensingGaze? rightEyeGaze)
            : this(sequence, timestampSeconds, face, expressions, hands, headRotation, leftEyeGaze, rightEyeGaze, null) { }

        public SensingFrame(long sequence, double timestampSeconds, IEnumerable<SensingPoint> face,
            IEnumerable<KeyValuePair<string, float>> expressions, IEnumerable<SensedHand> hands,
            SensingRotation? headRotation, SensingGaze? leftEyeGaze, SensingGaze? rightEyeGaze, SensedBody body)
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
            if (headRotation.HasValue && !headRotation.Value.IsValid)
                throw new ArgumentException("Invalid head rotation.");
            if (faceCopy.Count == 0 && (headRotation.HasValue || leftEyeGaze.HasValue || rightEyeGaze.HasValue))
                throw new ArgumentException("Face channels require a detected face.");
            Body = body;
            HeadRotation = headRotation; LeftEyeGaze = leftEyeGaze; RightEyeGaze = rightEyeGaze;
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
