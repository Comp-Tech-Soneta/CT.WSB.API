using Soneta.Business;

namespace CT.WSB.API
{
    public class Logger
    {
        public static Log Log { get; set; } = new Log("Comp-Tech WSB API", true);

        public static void Error(string msg) { Log.WriteLine($"[ERROR] {msg}"); }
        public static void Info(string msg) { Log.WriteLine($"[INFO] {msg}"); }
        public static void Warning(string msg) { Log.WriteLine($"[WARNING] {msg}"); }
    }
}
