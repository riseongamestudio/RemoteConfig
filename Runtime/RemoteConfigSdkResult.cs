using System;
using Cysharp.Threading.Tasks;

namespace RiseOn.RemoteConfig {
    internal abstract class RemoteConfigSdkResult {
        private protected RemoteConfigSdkResult() { }
    }

    internal sealed class RemoteConfigSdkSucceeded : RemoteConfigSdkResult {
        internal RemoteConfigSdkSucceeded() { }
    }

    internal sealed class RemoteConfigSdkUnsupported : RemoteConfigSdkResult {
        internal RemoteConfigSdkUnsupported() { }
    }

    internal sealed class RemoteConfigSdkFailed : RemoteConfigSdkResult {
        private readonly Func<UniTask<RemoteConfigSdkResult>> retry;
        private readonly Func<UniTask>                         proceed;
        private          bool                                  resolved;

        internal Exception Error { get; }
        internal bool CanContinue => proceed != null && !resolved;

        internal bool Throttled { get; }

        internal RemoteConfigSdkFailed(Exception error, bool throttled, Func<UniTask<RemoteConfigSdkResult>> retry, Func<UniTask> proceed) {
            Error        = error;
            Throttled    = throttled;
            this.retry   = retry;
            this.proceed = proceed;
        }

        internal UniTask<RemoteConfigSdkResult> RetryAsync() {
            Resolve();
            return retry();
        }

        internal UniTask ContinueAsync() {
            Resolve();
            return proceed();
        }

        private void Resolve() {
            if (resolved) throw new InvalidOperationException($"{nameof(RemoteConfigSdkFailed)}: this failure was already retried or continued");
            resolved = true;
        }
    }
}