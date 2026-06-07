namespace ParsEdit.Services;

/// <summary>
/// Result of the "unsaved changes" confirmation prompt.
/// </summary>
public enum UnsavedChangesResult
{
    Save,
    DontSave,
    Cancel
}
