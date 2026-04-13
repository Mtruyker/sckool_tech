using System;
using System.Threading.Tasks;

namespace Scool_Tech.ViewModels.Dialogs;

public abstract class DialogViewModelBase : ViewModelBase
{
    public event Action<bool>? CloseRequested;

    protected void Close(bool result)
    {
        CloseRequested?.Invoke(result);
    }

    public virtual Task InitializeAsync() => Task.CompletedTask;
}
