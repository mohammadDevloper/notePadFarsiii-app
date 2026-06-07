using System.Windows;
using ParsEdit.Services;

namespace ParsEdit.Views;

public partial class SaveConfirmWindow : Window
{
    public UnsavedChangesResult Result { get; private set; } = UnsavedChangesResult.Cancel;

    public SaveConfirmWindow(string message)
    {
        InitializeComponent();
        MessageText.Text = message;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        Result = UnsavedChangesResult.Save;
        DialogResult = true;
        Close();
    }

    private void DontSave_Click(object sender, RoutedEventArgs e)
    {
        Result = UnsavedChangesResult.DontSave;
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Result = UnsavedChangesResult.Cancel;
        DialogResult = false;
        Close();
    }
}
