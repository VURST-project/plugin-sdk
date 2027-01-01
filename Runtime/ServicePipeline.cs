using System;
using System.Collections.Generic;

namespace Vurst.PluginSdk
{
    public enum PipelinePhase { PreHook, Action, PostHook }

    public sealed class PipelineFailure : Exception
    {
        public string StageId { get; }
        public PipelinePhase Phase { get; }
        public PipelineFailure(string stageId, PipelinePhase phase, Exception cause)
            : base($"Stage '{stageId}' failed during {phase}.", cause)
        { StageId = stageId; Phase = phase; }
    }

    /// <summary>A typed transformation with ordered hook lists; disabled stages do not run.</summary>
    public sealed class PipelineStage<T>
    {
        public string Id { get; }
        public bool Enabled { get; }
        readonly Func<T,T> _action;
        readonly Func<T,T>[] _pre, _post;

        public PipelineStage(string id, Func<T,T> action,
            IEnumerable<Func<T,T>> pre = null, IEnumerable<Func<T,T>> post = null, bool enabled = true)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Stage ID required.", nameof(id));
            Id = id; Enabled = enabled;
            _action = action ?? throw new ArgumentNullException(nameof(action));
            _pre = Copy(pre); _post = Copy(post);
        }

        static Func<T,T>[] Copy(IEnumerable<Func<T,T>> hooks)
        {
            var items = hooks == null ? Array.Empty<Func<T,T>>() : new List<Func<T,T>>(hooks).ToArray();
            foreach (var hook in items) if (hook == null) throw new ArgumentException("Null hook.");
            return items;
        }

        internal T Execute(T value)
        {
            if (!Enabled) return value;
            foreach (var hook in _pre) value = Apply(hook, value, PipelinePhase.PreHook);
            value = Apply(_action, value, PipelinePhase.Action);
            foreach (var hook in _post) value = Apply(hook, value, PipelinePhase.PostHook);
            return value;
        }

        T Apply(Func<T,T> action, T input, PipelinePhase phase)
        {
            try { return action(input); }
            catch (Exception error) { throw new PipelineFailure(Id, phase, error); }
        }
    }

    /// <summary>One service's immutable stage configuration. The service owns its invocation clock.</summary>
    public sealed class ServicePipeline<T>
    {
        readonly PipelineStage<T>[] _stages;
        public ServicePipeline(IEnumerable<PipelineStage<T>> stages)
        {
            _stages = new List<PipelineStage<T>>(stages ?? throw new ArgumentNullException(nameof(stages))).ToArray();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var stage in _stages)
                if (stage == null || !ids.Add(stage.Id)) throw new ArgumentException("Null or duplicate stage.");
        }
        public T Execute(T value)
        {
            foreach (var stage in _stages) value = stage.Execute(value);
            return value;
        }
    }
}
