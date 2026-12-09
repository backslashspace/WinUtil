using System;
using System.IO;
using BSS.Logging;
using System.Windows;
using System.Windows.Controls;

public sealed partial class ApplicationsWindow : Window
{
    public ApplicationsWindow()
    {
        InitializeComponent();

        if (RunContextInfo.Windows.IsServer == false) AzureSyncButton.IsEnabled = false;
    }

    private void EdgeButton_Click(Object sender, RoutedEventArgs e)
    {
        System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
                "Uninstall Edge and all associated files?",
                "Edge Remove Script",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question);

        if (result != System.Windows.Forms.DialogResult.Yes) return;

        try
        {
            if (!Utility.Execute.Process(new(@"C:\Windows\System32\cmd.exe", $"/c \"{RunContextInfo.ExecutablePath + "\\assets\\Edge_Removal_24.bat"}\"", true)).Success)
            {
                Log.FastLog("Failed to launch Edge remove script - file not found?", LogSeverity.Error, "EdgeRemove");
                return;
            }

            Log.FastLog("Launched Edge remove script", LogSeverity.Info, "EdgeRemove");
        }
        catch (Exception exception)
        {
            Log.FastLog("Failed to launch Edge remove script: " + exception.Message, LogSeverity.Error, "EdgeRemove");
        }
    }

    private void AzureSyncButton_Click(Object sender, RoutedEventArgs e)
    {
        try
        {
            if (!Utility.Execute.Process(new(@"C:\Windows\System32\cmd.exe", $"/k \"dism.exe /online /Remove-Capability /CapabilityName:AzureArcSetup~~~~\"", true)).Success)
            {
                Log.FastLog("Failed to launche cmd.exe - file not found?", LogSeverity.Error, "AzureArcSetup");
                return;
            }

            Log.FastLog("Executed: dism.exe /online /Remove-Capability /CapabilityName:AzureArcSetup~~~~", LogSeverity.Info, "AzureArcSetup");
        }
        catch (Exception exception)
        {
            Log.FastLog("Failed to execute dism: " + exception.Message, LogSeverity.Error, "AzureArcSetup");
        }
    }

    private async void RemoveWindowsApps_Click(Object sender, RoutedEventArgs e)
    {
        System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
                "Remove the following apps:\n\n" +
                """
"aimgr",
"Clipchamp.Clipchamp",
"Microsoft.BingNews",
"Microsoft.OutlookForWindows",
"Microsoft.Xbox.TCUI",
"Microsoft.XboxGamingOverlay",
"Microsoft.XboxIdentityProvider",
"Microsoft.XboxSpeechToTextOverlay",
"Microsoft.Windows.DevHome",
"Microsoft.BingSearch",
"Microsoft.GamingApp",
"Microsoft.GetHelp",
"Microsoft.MicrosoftEdge.Stable",
"Microsoft.MicrosoftSolitaireCollection",
"Microsoft.MicrosoftStickyNotes",
"Microsoft.PowerAutomateDesktop",
"Microsoft.Todos",
"Microsoft.MicrosoftOfficeHub",
"Microsoft.WindowsFeedbackHub",
"Microsoft.YourPhone",
"MicrosoftCorporationII.MicrosoftFamily",
"MicrosoftCorporationII.QuickAssist",
"MicrosoftWindows.Client.WebExperience",
"MicrosoftWindows.CrossDevice",
"MSTeams"
""",
                "Windows Apps",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question);

        if (result != System.Windows.Forms.DialogResult.Yes) return;

        ((Button)sender).IsEnabled = false;
        await RemoveWindowsApps().ConfigureAwait(true);
        ((Button)sender).IsEnabled = true;
    }

    private async void NotepadButton_Click(Object sender, RoutedEventArgs e)
    {
        if (File.Exists(@"C:\Program Files\Notepad++\notepad++.exe"))
        {
            System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
                "Found Notepad++ installation.\n\nOverwrite?",
                "Notepad++",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question);

            if (result != System.Windows.Forms.DialogResult.Yes) return;
        }

        ((Button)sender).IsEnabled = false;
        await InstallNotepadPlusPlus().ConfigureAwait(true);
        ((Button)sender).IsEnabled = true;
    }

    private async void CodecsButton_Click(Object sender, RoutedEventArgs e)
    {
        ((Button)sender).IsEnabled = false;
        await Codecs().ConfigureAwait(true);
        ((Button)sender).IsEnabled = true;
    }

    private async void ImageGlassButton_Click(Object sender, RoutedEventArgs e)
    {
        if (File.Exists(@"C:\Program Files\ImageGlass\ImageGlass.exe"))
        {
            System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
                "Found ImageGlass installation.\n\nOverwrite?",
                "ImageGlass",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question);

            if (result != System.Windows.Forms.DialogResult.Yes) return;
        }

        ((Button)sender).IsEnabled = false;
        await ImageGlass().ConfigureAwait(true);
        ((Button)sender).IsEnabled = true;
    }

    private void XBoxButton_Click(Object sender, RoutedEventArgs e)
    {
        const String XBOX_SOURCE = "XBox-Services";

        try
        {
            if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "delete XboxGipSvc", true, true, true)).Success)
            {
                Log.FastLog("XboxGipSvc->remove failed", LogSeverity.Error, XBOX_SOURCE);
            }
            else Log.FastLog("Removed XboxGipSvc", LogSeverity.Info, XBOX_SOURCE);

            if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "delete XblAuthManager", true, true, true)).Success)
            {
                Log.FastLog("XblAuthManager->remove failed", LogSeverity.Error, XBOX_SOURCE);
            }
            else Log.FastLog("Removed XblAuthManager", LogSeverity.Info, XBOX_SOURCE);

            if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "delete XboxNetApiSvc", true, true, true)).Success)
            {
                Log.FastLog("XboxNetApiSvc->remove failed", LogSeverity.Error, XBOX_SOURCE);
            }
            else Log.FastLog("Removed XboxNetApiSvc", LogSeverity.Info, XBOX_SOURCE);

            if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "delete XblGameSave", true, true, true)).Success)
            {
                Log.FastLog("XblGameSave->remove failed", LogSeverity.Error, XBOX_SOURCE);
            }
            else Log.FastLog("Removed XblGameSave", LogSeverity.Info, XBOX_SOURCE);

            Log.FastLog("Done", LogSeverity.Info, XBOX_SOURCE);
        }
        catch (Exception exception)
        {
            Log.FastLog("Unknown error: " + exception.Message, LogSeverity.Error, XBOX_SOURCE);
        }
    }
}