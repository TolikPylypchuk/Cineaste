using System.Collections.Specialized;
using System.ComponentModel;
using System.Text.RegularExpressions;

using Microsoft.Extensions.Localization;

namespace Cineaste.Client.Components.Error;

public sealed partial class ErrorPresenter : ComponentBase, IDisposable
{
    private bool isTriggerUpdated = false;
    private bool isInitialized = false;
    private bool isSuspended = false;
    private Regex? errorCodeRegex;

    [Parameter]
    public object? Trigger { get; set; }

    [CascadingParameter(Name = CascadingParameters.ValidationExecutor)]
    public IValidationExecutor? ValidationExecutor { get; set; }

    [Parameter]
    public string? ErrorCode { get; set; }

    [Parameter]
    public string Class { get; set; } = String.Empty;

    [Parameter]
    public string Style { get; set; } = String.Empty;

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> Attributes { get; set; } = [];

    [Inject]
    public required IStringLocalizer<Resources> Loc { get; init; }

    private IEnumerable<string> CurrentErrors { get; set; } = [];

    public override async Task SetParametersAsync(ParameterView parameters)
    {
        if (parameters.TryGetValue(nameof(this.Trigger), out object? trigger) && !Equals(trigger, this.Trigger))
        {
            this.isTriggerUpdated = true;
            this.UnsetTriggerChangedEvents();
        }

        if (parameters.TryGetValue(nameof(this.ErrorCode), out string? errorCode) && errorCode != this.ErrorCode)
        {
            this.errorCodeRegex = String.IsNullOrWhiteSpace(errorCode)
                ? null
                : new Regex($"^{errorCode.Replace(".", "\\.").Replace("*", "(.*)")}$", RegexOptions.Compiled);

            this.UpdateCurrentErrors();
        }

        await base.SetParametersAsync(parameters);
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        if (!this.isInitialized && this.ValidationExecutor is not null)
        {
            this.ValidationExecutor.ValidationExecuted += this.OnValidationExecuted;
            this.ValidationExecutor.ValidationCleared += this.OnValidationCleared;
            this.ValidationExecutor.ValidationSuspended += this.OnValidationSuspended;
            this.ValidationExecutor.ValidationResumed += this.OnValidationResumed;
        }

        if (this.isTriggerUpdated)
        {
            this.UpdateCurrentErrors();
            this.SetTriggerChangedEvents();
            this.isTriggerUpdated = false;
        }

        this.isInitialized = true;
    }

    public void Dispose() =>
        this.UnsetTriggerChangedEvents();

    private void OnValidationExecuted(object? sender, EventArgs e)
    {
        this.UpdateCurrentErrors();
        this.StateHasChanged();
    }

    private void OnValidationCleared(object? sender, EventArgs e)
    {
        this.CurrentErrors = [];
        this.StateHasChanged();
    }

    private void OnValidationSuspended(object? sender, EventArgs e)
    {
        this.isSuspended = true;
        this.StateHasChanged();
    }

    private void OnValidationResumed(object? sender, EventArgs e)
    {
        this.isSuspended = false;
        this.StateHasChanged();
    }

    private void UpdateCurrentErrors()
    {
        if (this.isInitialized && !this.isSuspended && this.errorCodeRegex is not null)
        {
            var errorCodes = this.ValidationExecutor?.ValidationErrors ?? ImmutableHashSet<string>.Empty;
            this.CurrentErrors = errorCodes.Distinct()
                .Where(errorCode => this.errorCodeRegex.IsMatch(errorCode))
                .ToImmutableList();
        }
    }

    private void SetTriggerChangedEvents()
    {
        if (this.Trigger is INotifyPropertyChanged propertyChangedTrigger)
        {
            propertyChangedTrigger.PropertyChanged += this.OnTriggerPropertyChanged;
        }

        if (this.Trigger is INotifyCollectionChanged collectionChangedTrigger)
        {
            collectionChangedTrigger.CollectionChanged += this.OnTriggerCollectionChanged;
        }
    }

    private void UnsetTriggerChangedEvents()
    {
        if (this.Trigger is INotifyPropertyChanged propertyChangedTrigger)
        {
            propertyChangedTrigger.PropertyChanged -= this.OnTriggerPropertyChanged;
        }

        if (this.Trigger is INotifyCollectionChanged collectionChangedTrigger)
        {
            collectionChangedTrigger.CollectionChanged -= this.OnTriggerCollectionChanged;
        }
    }

    private void OnTriggerPropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        this.UpdateCurrentErrors();

    private void OnTriggerCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        this.UpdateCurrentErrors();
}
