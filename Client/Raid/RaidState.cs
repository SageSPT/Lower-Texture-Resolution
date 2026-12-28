using Il2CppSystem.Threading.Tasks;

namespace LowerTextureResolution.Client;

internal static class RaidState
{
    private static Task _loading;
    private static Task _leaving;

    public static bool Active { get; private set; }

    public static void StartLoading()
    {
        Active = true;
        _loading = null;
        _leaving = null;
    }

    public static void SetLoading(Task task)
    {
        _loading = task;
    }

    public static void SetLeaving(Task task)
    {
        _leaving = task;
    }

    public static void Update()
    {
        if (_loading != null && _loading.IsCompleted)
        {
            if (_loading.IsCanceled || _loading.IsFaulted)
            {
                Active = false;
            }
            _loading = null;
        }

        if (_leaving != null && _leaving.IsCompleted)
        {
            Active = false;
            _leaving = null;
        }
    }
}
