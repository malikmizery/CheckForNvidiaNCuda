using CheckForGraphicCard;

bool hasNvidia = GpuChecker.HasNvidiaGpu();
bool hasCuda = GpuChecker.IsCudaAvailable();

if (hasNvidia && hasCuda)
{
    Console.WriteLine("NVIDIA GPU with CUDA support detected!");
}
else if (hasNvidia)
{
    Console.WriteLine("NVIDIA GPU found, but CUDA not available.");
}
else
{
    Console.WriteLine("No NVIDIA GPU detected.");
}