using System;
using System.Threading;
using System.Threading.Tasks;

namespace MonitorKontrol.Services
{
    /// <summary>
    /// "Start with Windows" for the copy from the Microsoft Store, where the registry entry has no effect.
    /// If the user turned it off in Windows' own settings, only they can turn it on again, and there.
    /// </summary>
    internal sealed class StoreAutoStart : IAutoStart
    {
        private const string TaskId = "MonitorKontrol"; // also in AppxManifest.xml
        private const int CheckIntervalMs = 10;
        private const int MaxChecks = 500;

        public bool IsEnabled
        {
            get
            {
                string state = OnStartupTask((type, task) => type.GetProperty("State").GetValue(task).ToString());
                return state == "Enabled" || state == "EnabledByPolicy";
            }
            set
            {
                OnStartupTask((type, task) => value
                    ? WaitFor(type.GetMethod("RequestEnableAsync").Invoke(task, null), type.GetMethod("RequestEnableAsync").ReturnType)
                    : type.GetMethod("Disable").Invoke(task, null));
            }
        }

        // Away from the UI thread, which must not wait for Windows' own calls back to it.
        private static T OnStartupTask<T>(Func<Type, object, T> action)
        {
            return Task.Run(() =>
            {
                var type = StorePackage.Find("ApplicationModel.StartupTask");
                var find = type.GetMethod("GetAsync");
                return action(type, WaitFor(find.Invoke(null, new object[] { TaskId }), find.ReturnType));
            }).Result;
        }

        private static object WaitFor(object operation, Type operationType)
        {
            var status = StorePackage.Find("Foundation.IAsyncInfo").GetProperty("Status");
            for (int i = 0; i < MaxChecks && status.GetValue(operation).ToString() == "Started"; i++) Thread.Sleep(CheckIntervalMs);
            return operationType.GetMethod("GetResults").Invoke(operation, null);
        }
    }
}
