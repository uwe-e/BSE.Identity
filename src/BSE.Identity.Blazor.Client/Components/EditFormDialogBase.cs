using BSE.Identity.Blazor.Client.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.FluentUI.AspNetCore.Components;

namespace BSE.Identity.Blazor.Client.Components
{
    public class EditFormDialogBase : ComponentBase
    {
        [CascadingParameter]
        public IDialogInstance? Dialog { get; set; }

        protected string FormId { get; } = $"dialog-form-{Guid.NewGuid():N}";

        public ErrorMessenger? ErrorMessenger;

        protected virtual async Task HandleValidSubmit(EditContext editContext)
        {
            await Task.CompletedTask;
        }
        protected virtual async Task OnCancel()
        {
            if (Dialog is not null)
            {
                await Dialog.CancelAsync();
            }
        }
    }
}
