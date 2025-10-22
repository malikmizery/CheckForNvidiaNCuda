using System.Management;
using System.Runtime.InteropServices;

namespace CheckForGraphicCard;

static class GpuChecker
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "<Pending>")]
    public static bool HasNvidiaGpu()
    {
        using var searcher = new ManagementObjectSearcher("select * from Win32_VideoController");
        foreach (var obj in searcher.Get())
        {
            string name = obj["Name"]?.ToString() ?? "";
            if (name.Contains("nvidia", StringComparison.CurrentCultureIgnoreCase))
                return true;
        }

        return false;
    }


    [DllImport("nvcuda.dll", EntryPoint = "cuInit")]
    private static extern int cuInit(uint Flags);

    [DllImport("nvcuda.dll", EntryPoint = "cuDeviceGetCount")]
    private static extern int cuDeviceGetCount(ref int count);

    public static bool IsCudaAvailable()
    {
        try
        {
            int result = cuInit(0);
            if (result != 0) return false; // CUDA init failed

            int count = 0;
            result = cuDeviceGetCount(ref count);
            return (result == 0 && count > 0);
        }
        catch (DllNotFoundException)
        {
            // nvcuda.dll not found → no CUDA driver/runtime installed
            return false;
        }
    }
}