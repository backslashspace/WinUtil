using System;
using BSS.Logging;
using System.Threading.Tasks;
using System.Text;

public sealed partial class ApplicationsWindow
{
    private const String WINDOWS_APPS_SOURCE = "Windows Apps";

    private static async Task RemoveWindowsApps() => await Task.Run(() =>
    {
        try
        {
            Log.FastLog("Removing + Windows Apps", LogSeverity.Info, WINDOWS_APPS_SOURCE);

            String base64Script = Convert.ToBase64String(Encoding.Unicode.GetBytes(
"""
$apps = $("aimgr",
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
"MSTeams");

Get-AppxProvisionedPackage -Online | Where-Object DisplayName -in $apps | Remove-AppxProvisionedPackage -Online;
Get-AppxPackage -AllUsers | Where-Object Name -in $apps | Remove-AppxPackage -AllUsers;
"""));

            Utility.Execute.Process(new(@"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe", "-EncodedCommand " + base64Script, true, true, true));

            Log.FastLog("Done", LogSeverity.Info, WINDOWS_APPS_SOURCE);
        }
        catch (Exception exception)
        {
            Log.FastLog("Failed to remove Windows Apps: " + exception.Message, LogSeverity.Error, WINDOWS_APPS_SOURCE);
            Utility.RestartExplorerForUser();
        }
    });
}