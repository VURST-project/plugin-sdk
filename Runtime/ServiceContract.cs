using System;

namespace Vurst.PluginSdk
{
    public sealed class ServiceDescriptor
    {
        public string Id { get; }
        public Version Version { get; }
        public Version SdkVersion { get; }
        public string Capability { get; }
        public ServiceDescriptor(string id, Version version, Version sdkVersion, string capability)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(capability))
                throw new ArgumentException("Service ID and capability required.");
            Id = id; Capability = capability;
            Version = version ?? throw new ArgumentNullException(nameof(version));
            SdkVersion = sdkVersion ?? throw new ArgumentNullException(nameof(sdkVersion));
        }
    }

    /// <summary>Host-controlled lifecycle. Never implicitly activate a physical capture device.</summary>
    public interface IVurstService : IDisposable
    {
        ServiceDescriptor Descriptor { get; }
        bool IsRunning { get; }
        bool TryStart();
        void Stop();
    }

    public interface IAudioLevelService : IVurstService
    {
        bool TryReadLevel(out float normalizedLevel);
    }
}
