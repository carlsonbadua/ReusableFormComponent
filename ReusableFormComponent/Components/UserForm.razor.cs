using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using ReusableFormComponent.Models;
using System.ComponentModel.DataAnnotations;

namespace ReusableFormComponent.Components;

public partial class UserForm : IDisposable
{
    public string CancelButtonText { get; private set; } = "Cancel";

    private EditContext? _editContext;
    private bool _isSubmitDisabled => 
        !_editContext?.IsModified() ?? true || !_editContext.Validate();

    [Parameter] public string SubmitButtonText { get; set; } = "Submit";
    [Parameter] public User UserModel { get; set; } = new User();
    [Parameter] public EventCallback<User> OnSave { get; set; }
    [Parameter] public EventCallback OnClear { get; set; }

    protected override void OnParametersSet()
    {
        if (_editContext != null)
        {
            _editContext.OnFieldChanged -= HandleFieldChanged;
        }

        _editContext = new EditContext(UserModel);
        _editContext.OnFieldChanged += HandleFieldChanged;
    }

    private async Task Submit()
    {
        if (OnSave.HasDelegate)
        {
            await OnSave.InvokeAsync(UserModel);
        }

        await Clear();
    }

    private async Task Clear()
    {
        if (OnClear.HasDelegate)
        {
            await OnClear.InvokeAsync();
        }
        else
        {
            UserModel.Name = string.Empty;
            UserModel.Address = string.Empty;
            UserModel.Age = 0;
            UserModel.Email = string.Empty;
        }
        _editContext = new EditContext(UserModel);
    }

    private bool IsFormInvalid()
    {
        if (_editContext == null || !_editContext.IsModified())
        {
            return true;
        }
        return _editContext.GetValidationMessages().Any();
    }

    private void HandleFieldChanged(object? sender, FieldChangedEventArgs e)
    {
        StateHasChanged();
    }

    public void Dispose()
    {
        if (_editContext != null)
        {
            _editContext.OnFieldChanged -= HandleFieldChanged;
        }
    }
}

