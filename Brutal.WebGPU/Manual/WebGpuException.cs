namespace Brutal.WebGpuApi;

public sealed class WebGpuException : Exception
{
    public WebGpuException(string message)
        : base(message) { }

    public static void ThrowIfError(WGPUStatus status, string action)
    {
        if (status != WGPUStatus.Success)
            throw new WebGpuException($"{action} failed ({status}).");
    }
}
