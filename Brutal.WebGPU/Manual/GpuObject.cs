namespace Brutal.WebGpuApi;

/// <summary>
/// Owns one reference to a WebGPU handle. A handle returned "with ownership" is wrapped
/// without an extra AddRef. Adopting a handle the caller still uses passes <c>addRef: true</c>.
/// </summary>
public abstract class GpuObject : IDisposable
{
    protected nint Raw;
    bool _owned;

    protected void Adopt(nint handle, bool addRef)
    {
        if (handle == 0)
            throw new WebGpuException($"Failed to create {GetType().Name}.");
        Raw = handle;
        if (addRef)
            AddRef();
        _owned = true;
    }

    public void Dispose()
    {
        if (!_owned || Raw == 0)
            return;
        _owned = false;
        Release();
        Raw = 0;
        GC.SuppressFinalize(this);
    }

    protected abstract void AddRef();
    protected abstract void Release();
}
