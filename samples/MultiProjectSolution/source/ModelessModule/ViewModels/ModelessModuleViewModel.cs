using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using ModelessModule.Messages;
using Nice3point.Revit.Toolkit.External;
using Nice3point.Revit.Toolkit.Options;

namespace ModelessModule.ViewModels;

/// <summary>
///     Represents the data and commands for the add-in window.
/// </summary>
/// <param name="elementService">The service that extracts metadata from selected elements.</param>
/// <param name="messenger">The messenger for window visibility requests.</param>
/// <param name="logger">The logger for window operations.</param>
public sealed partial class ModelessModuleViewModel(ElementMetadataExtractionService elementService, IMessenger messenger, ILogger<ModelessModuleViewModel> logger) : ObservableObject
{
    [ObservableProperty]
    public partial ElementMetadata? ElementMetadata { get; set; }

    [ObservableProperty]
    public partial string Status { get; private set; } = string.Empty;

    [RelayCommand]
    private void ShowSummary()
    {
        ShowSummaryEvent.Raise();

        logger.LogInformation("The element is selected.");
    }

    [RelayCommand]
    private async Task DeleteElementAsync()
    {
        var deletedId = await DeleteElementAsyncEvent.RaiseAsync();

        logger.LogInformation("The element is deleted.");
        TaskDialog.Show("Deleted element", $"ID: {deletedId}");
    }

    [RelayCommand]
    private async Task SelectDelayedElementAsync()
    {
        Status = "Wait 2 seconds...";
        await Task.Delay(TimeSpan.FromSeconds(2));

        await SelectDelayedElementAsyncEvent.RaiseAsync();

        logger.LogInformation("The element is selected.");
        Status = string.Empty;
    }

    [ExternalEvent]
    private void ShowSummary(UIApplication application)
    {
        var selectionConfiguration = new SelectionConfiguration();
        var reference = application.ActiveUIDocument.Selection.PickObject(ObjectType.Element, selectionConfiguration.Filter);
        var element = reference.ElementId.ToElement(application.ActiveUIDocument.Document)!;

        ElementMetadata = elementService.ExtractMetadata(element);
    }

    [ExternalEvent]
    private ElementId DeleteElement(UIApplication application)
    {
        var document = application.ActiveUIDocument.Document;

        var selectionConfiguration = new SelectionConfiguration();
        var reference = application.ActiveUIDocument.Selection.PickObject(ObjectType.Element, selectionConfiguration.Filter);

        var transaction = new Transaction(document);
        transaction.Start("Delete element");
        document.Delete(reference.ElementId);
        transaction.Commit();

        return reference.ElementId;
    }


    [ExternalEvent]
    private void SelectDelayedElement(UIApplication application)
    {
        var selectionConfiguration = new SelectionConfiguration();
        messenger.Send<HideRequestMessage>();

        var reference = application.ActiveUIDocument.Selection.PickObject(ObjectType.Element, selectionConfiguration.Filter);
        var element = reference.ElementId.ToElement(application.ActiveUIDocument.Document)!;
        messenger.Send<ShowRequestMessage>();

        ElementMetadata = elementService.ExtractMetadata(element);
    }
}
