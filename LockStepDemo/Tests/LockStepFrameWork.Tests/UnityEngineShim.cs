// Minimal UnityEngine shim.
//
// Several of the framework source files linked into this test project begin with
// `using UnityEngine;`. That namespace only exists inside the Unity engine, which
// is not available in a headless CI/test environment. The classes under test do
// not use any real Unity types at runtime (the only reference is UnityEngine.Debug,
// guarded behind `#if UNITY_EDITOR`), so this shim simply provides the namespace
// and a no-op Debug so the production sources compile unmodified.

namespace UnityEngine
{
    public static class Debug
    {
        public static void Log(object message) { }
        public static void LogWarning(object message) { }
        public static void LogError(object message) { }
    }
}
