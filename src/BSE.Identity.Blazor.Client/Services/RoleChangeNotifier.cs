namespace BSE.Identity.Blazor.Client.Services;

public class RoleChangeNotifier
{
    public event Func<Task>? RolesChanged;

    public async Task NotifyAsync()
    {
        if (RolesChanged is { } handlers)
        {
            foreach (Func<Task> handler in handlers.GetInvocationList())
            {
                await handler();
            }
        }
    }
}