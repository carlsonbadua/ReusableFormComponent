using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using ReusableFormComponent.Models;

namespace ReusableFormComponent.Components;

public partial class UserForm
{
    private EditForm? myForm;


    [Parameter] public string SubmitButtonText { get; set; } = "Submit";
    [Parameter] public string CancelButtonText { get; set; } = "Cancel";
    [Parameter] public User UserModel { get; set; } = new User();
    [Parameter] public EventCallback<User> OnSave { get; set; }
    [Parameter] public EventCallback OnClear { get; set; }

    private async Task HandleValidSubmit()
    {
        if (OnSave.HasDelegate)
        {
            await OnSave.InvokeAsync(UserModel);
        }
        await ClearForm();
    }

    private async Task ClearForm()
    {
        if (OnClear.HasDelegate)
        {
            await OnClear.InvokeAsync();
        }
        else
        {
            UserModel = new User();
        }
    }

    private bool IsButtonDisabled()
    {
        var context = myForm?.EditContext;

        if (context == null)
            return true;

        if (!context.IsModified())
            return true;

        return !context.Validate();
    }
}