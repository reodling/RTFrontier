using System;

namespace RTFrontier.Core
{
    /// <summary>
    /// Small logging shim so gameplay code does not depend on a concrete logger
    /// type. Main.cs points the sink at UMM's ModLogger or Owlcat's LogChannel.
    /// </summary>
    public static class RTFrontierLog
    {
        private const string Prefix = "[RTFrontier] ";
        private static Action<string> s_Sink = _ => { };

        public static void SetSink(Action<string> sink)
        {
            s_Sink = sink ?? (_ => { });
        }

        public static void Info(string message)
        {
            s_Sink(Prefix + message);
        }

        public static void Warn(string message)
        {
            s_Sink(Prefix + "WARN: " + message);
        }

        public static void Error(string message)
        {
            s_Sink(Prefix + "ERROR: " + message);
        }
    }
}
