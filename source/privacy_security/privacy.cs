using System;
using System.IO;
using BSS.Logging;
using Microsoft.Win32;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

public sealed partial class SecurityAndPrivacyWindow
{
    private const String PRIVACY_SOURCE = "Privacy";

    /* -------------------------------------------------------------------------- */

    [DllImport("shell32", CharSet = CharSet.Unicode, SetLastError = true)]
    // https://learn.microsoft.com/en-us/windows/win32/api/shellapi/nf-shellapi-commandlinetoargvw
    private static extern unsafe Char** CommandLineToArgvW(String lpCmdLine, out Int32 pNumArgs);

    [DllImport("kernel32", SetLastError = true)]
    // https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-localfree
    private static extern unsafe void* LocalFree(void* hMem);

    /* -------------------------------------------------------------------------- */

    private async static Task Privacy()
    {
        OptionSelector.Option[] options =
        [
            new(true, false, "Don't track process starts for suggestions",                                      null!),
            new(true, false, "Don't allow websites to access language lists",                                   null!),
            new(true, false, "Remove advertisement ID",                                                         null!),
            new(true, false, "Disable online voice recognition",                                                null!),
            new(true, false, "Don't collect/send telemetry",                                                    null!),
            new(true, false, "Deactivate event transcripts",                                                    null!),
            new(true, false, "Deactivate tailored experience",                                                  null!),
            new(true, false, "Deactivate feedback",                                                             null!),
            new(true, false, "Deactivate recent search history",                                                null!),
            new(true, false, "Deactivate search highlights",                                                    null!),
            new(true, false, "Deactivate safe search",                                                          null!),
            new(true, false, "Deactivate browsing history in Search",                                           null!),
            new(true, false, "Remove Copilot and Recall (all AI)",                                              null!),
            new(true, false, "*Disable/Manual potential services",                                              "M:HomeGroupListener, D:AJRouter, D:AssignedAccessManagerSvc, M:CDPSvc, D:diagnosticshub.standardcollector.service, M:EdgeUpdate, M:PcaSvc, D:RemoteRegistry, M:StateRepository"),
            new(true, false, "Turn off lock screen notifications",                                              null!),
            new(true, false, "Turn off reminders and calls on the lock screen",                                 null!),
            new(true, false, "Deactivate remote control",                                                       null!),
            new(true, false, "Deactivate app access to account information",                                    null!),
            new(true, false, "Deactivate upload of user activities",                                            null!),
            new(true, false, "Deactivate handwriting error reports",                                            null!),
            new(true, false, "Deactivate advertising via Bluetooth",                                            null!),
            new(true, false, "Deactivate cross device message and clipboard sync",                              null!),
            new(true, false, "Deactivate Cortana",                                                              null!),
            new(true, false, "Deactivate reports to SpyNet",                                                    null!),
            new(true, false, "*Don't remember and show recently opened files",                                  "WIN + R will not keep track of entered commands"),
            new(true, false, "Deactivate Lock scree tips and tricks",                                           null!),
            new(true, false, "Deactivate DiagTrack service",                                                    null!),
            new(true, false, "Deactivate Windows Error Reporting",                                              null!),
            new(true, false, "Deactivate Mobile Device Management (MDM) registration",                          null!),
            new(true, false, "*Deactivate CDP services",                                                        "MS Global Device Identifier: https://github.com/SmtimesIWndr/gdid-reversal"),
            new(true, false, "*Try overwriting CDP IdentityCRL for all users",                                  "MS Global Device Identifier: https://github.com/SmtimesIWndr/gdid-reversal"),
            new(true, false, "Deactivate Superfetch and its service",                                           null!),
            new(true, false, "Deactivate App Diagnostics",                                                      null!),
        ];

        OptionSelector optionSelector = new("Privacy", options, new(true, 1, "privacy.cfg"));
        optionSelector.ShowDialog();

        if (!optionSelector.Result.CommitSelection) return;

        // # # # # # # # # # # # # # # # # # # # # # # # # #

        await Task.Run(() =>
        {
            try
            {
                if (optionSelector.Result.UserSelection[0])
                {
                    Log.FastLog("[USER] Don't track process starts for suggestions", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Start_TrackProgs", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Don't track process starts for suggestions failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[1])
                {
                    Log.FastLog("[USER] Don't allow websites to access language lists", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\International\User Profile", "HttpAcceptLanguageOptOut", 1, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Don't allow websites to access language lists failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[2])
                {
                    Log.FastLog("[USER] Removing advertisement ID", LogSeverity.Info, PRIVACY_SOURCE);

                    RegistryKey advertisingInfo = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion", true);
                    advertisingInfo.DeleteSubKeyTree("AdvertisingInfo", false);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Removing advertisement ID failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[3])
                {
                    Log.FastLog("[USER] Disabling online voice recognition", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Speech_OneCore\Settings\OnlineSpeechPrivacy", "HasAccepted", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Disabling online voice recognition failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[4])
                {
                    Log.FastLog("[MACHINE] Don't collect/send telemetry - full disable only possible on Windows Enterprise, Education and Server", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CPSS\Store\AllowTelemetry", "Value", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CPSS\Store", "AllowTelemetry", 0, RegistryValueKind.DWord);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CPSS\DevicePolicy\AdvertisingInfo", "DefaultValue", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CPSS\DevicePolicy\AllowTelemetry", "DefaultValue", 0, RegistryValueKind.DWord);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CPSS\UserPolicy\AdvertisingInfo", "DefaultValue", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CPSS\Store", "AllowTelemetry", 0, RegistryValueKind.DWord);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Microsoft\Windows\CurrentVersion\Policies\DataCollection", "MaxTelemetryAllowed", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Microsoft\Windows\CurrentVersion\Policies\DataCollection", "AllowTelemetry", 0, RegistryValueKind.DWord);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\AppCompat", "AITEnable", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Don't collect/send telemetry failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[5])
                {
                    Log.FastLog("[MACHINE] Deactivating event transcripts", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Microsoft\Windows\CurrentVersion\Diagnostics\DiagTrack\EventTranscriptKey", "EnableEventTranscript", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Deactivating event transcripts failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[6])
                {
                    Log.FastLog("[USER] Deactivating tailored experience", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Deactivating tailored experience failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[7])
                {
                    Log.FastLog("[USER] Deactivating feedback", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Siuf\Rules", "NumberOfSIUFInPeriod", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Deactivating feedback failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[8])
                {
                    Log.FastLog("[USER] Deactivating recent search history", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\SearchSettings", "IsAADCloudSearchEnabled", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\SearchSettings", "IsMSACloudSearchEnabled", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\SearchSettings", "IsDeviceSearchHistoryEnabled", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Deactivating recent search history failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[9])
                {
                    Log.FastLog("[USER][MACHINE] Deactivating search highlights", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\SearchSettings", "IsDynamicSearchBoxEnabled", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\Windows Search", "EnableDynamicContentInWSB", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Deactivating search highlights failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[10])
                {
                    Log.FastLog("[USER] Deactivating safe search", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\SearchSettings", "SafeSearchMode", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Deactivating safe search failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[11])
                {
                    Log.FastLog("[USER] Deactivating browsing history in Search", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Start_RecoPersonalizedSites", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Deactivating browsing history in Search failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[12])
                {
                    Log.FastLog("Removing Copilot and Recall (all AI)", LogSeverity.Info, PRIVACY_SOURCE);

                    Log.FastLog("Removing aimgr", LogSeverity.Info, PRIVACY_SOURCE);
                    Utility.Execute.Process(new(@"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe", "-c \"Get-AppxProvisionedPackage -Online | Where-Object DisplayName -eq 'aimgr' | Remove-AppxProvisionedPackage -Online\"", true, true, true));
                    Utility.Execute.Process(new(@"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe", "-c \"Get-AppxPackage -AllUsers | Where-Object Name -eq 'aimgr' | Remove-AppxPackage -AllUsers\"", true, true, true));
                    
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\Shell\\BrandedKey", "BrandedKeyChoiceType", "Search", RegistryValueKind.String);
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Policies\\Microsoft\\Windows\\WindowsCopilot", "TurnOffWindowsCopilot", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\Software\\Policies\\Microsoft\\Windows\\WindowsCopilot", "TurnOffWindowsCopilot", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", "ShowCopilotButton", 0, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\Shell\\Copilot\\BingChat", "IsUserEligible", 0, RegistryValueKind.DWord);

                    Log.FastLog("Removing Recall", LogSeverity.Info, PRIVACY_SOURCE);
                    Utility.Execute.Process(new(@"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe", "-c \"Disable-WindowsOptionalFeature -Online -FeatureName 'Recall'\"", true, true, true));
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Policies\\Microsoft\\Windows\\WindowsAI", "DisableAIDataAnalysis", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Policies\\Microsoft\\Windows\\WindowsAI\\DisableAIDataAnalysis", "value", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI", "DisableAIDataAnalysis", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI\\DisableAIDataAnalysis", "value", 1, RegistryValueKind.DWord);

                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Paint", "DisableCocreator", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Paint", "DisableGenerativeFill", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Paint", "DisableImageCreator", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI", "DisableAIDataAnalysis", 1, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI", "AllowRecallEnablement", 0, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI", "AllowRecallExport", 0, RegistryValueKind.DWord);

                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\EdgeUpdate", "Install{C50565E9-CCCF-44B4-BA15-5AC5C6569197}", 0, RegistryValueKind.DWord);
                    if (Directory.Exists("C:\\Program Files (x86)\\Microsoft\\Copilot\\"))
                    {
                        Object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Microsoft Copilot", "UninstallString", null);
                        if (value != null && value.GetType() == typeof(String))
                        {
                            Log.FastLog("Removing Microsoft Copilot", LogSeverity.Info, PRIVACY_SOURCE);

                            unsafe // yeye ahh way to get the app and args as two strings
                            {
                                Char** argumentArrayPointer = CommandLineToArgvW((String)value, out Int32 argumentCount);

                                // pray there is at least one element
                                String filePath = Marshal.PtrToStringUni((IntPtr)argumentArrayPointer[0]);

                                String arguments = "";

                                for (Int32 i = 1; i < argumentCount; ++i)
                                {
                                    arguments += " " + Marshal.PtrToStringUni((IntPtr)argumentArrayPointer[i]);
                                }

                                Utility.Execute.Process(new(filePath, arguments, true, true, true));

                                LocalFree(argumentArrayPointer);
                            }
                        }
                    }

                    String[] empty = [""];
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\AppPrivacy", "LetAppsAccessSystemAIModels", 2, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\AppPrivacy", "LetAppsAccessSystemAIModels_ForceDenyTheseApps", empty, RegistryValueKind.MultiString);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\AppPrivacy", "LetAppsAccessSystemAIModels_ForceAllowTheseApps", empty, RegistryValueKind.MultiString);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\AppPrivacy", "LetAppsAccessSystemAIModels_UserInControlOfTheseApps", empty, RegistryValueKind.MultiString);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore\\systemAIModels", "Value", "Deny", RegistryValueKind.String);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("Removing Copilot and Recall (all AI) failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[13])
                {
                    Log.FastLog("Changing services", LogSeverity.Info, PRIVACY_SOURCE);

                    if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "config HomeGroupListener start=demand", true, true, true)).Success)
                    {
                        Log.FastLog("HomeGroupListener->demand failed", LogSeverity.Error, PRIVACY_SOURCE);
                    }

                    if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "config AJRouter start=disabled", true, true, true)).Success)
                    {
                        Log.FastLog("AJRouter->demand disabled", LogSeverity.Error, PRIVACY_SOURCE);
                    }

                    if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "config AssignedAccessManagerSvc start=disabled", true, true, true)).Success)
                    {
                        Log.FastLog("AssignedAccessManagerSvc->disabled failed", LogSeverity.Error, PRIVACY_SOURCE);
                    }

                    if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "config CDPSvc start=demand", true, true, true)).Success)
                    {
                        Log.FastLog("CDPSvc->demand failed", LogSeverity.Error, PRIVACY_SOURCE);
                    }

                    if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "config diagnosticshub.standardcollector.service start=disabled", true, true, true)).Success)
                    {
                        Log.FastLog("diagnosticshub.standardcollector.service->disabled failed", LogSeverity.Error, PRIVACY_SOURCE);
                    }

                    if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "config EdgeUpdate start=demand", true, true, true)).Success)
                    {
                        Log.FastLog("EdgeUpdate->demand failed", LogSeverity.Error, PRIVACY_SOURCE);
                    }

                    if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "config RemoteRegistry start=disabled", true, true, true)).Success)
                    {
                        Log.FastLog("RemoteRegistry->disabled failed", LogSeverity.Error, PRIVACY_SOURCE);
                    }

                    if (!Utility.Execute.Process(new("c:\\windows\\system32\\sc.exe", "config StateRepository start=demand", true, true, true)).Success)
                    {
                        Log.FastLog("StateRepository->demand failed", LogSeverity.Error, PRIVACY_SOURCE);
                    }
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("Failed to change some services: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[14])
                {
                    Log.FastLog("[USER] Turning off lock screen notifications", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\PushNotifications", "LockScreenToastEnabled", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Turning off lock screen notifications failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[15])
                {
                    Log.FastLog("[USER] Turning off reminders and calls on the lock screen", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings", "NOC_GLOBAL_SETTING_ALLOW_CRITICAL_TOASTS_ABOVE_LOCK", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Turning off reminders and calls on the lock screen failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[16])
                {
                    Log.FastLog("[MACHINE] Deactivating remote control", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Remote Assistance", "fAllowToGetHelp", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Remote Assistance", "fAllowFullControl", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Deactivating remote control failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[17])
                {
                    Log.FastLog("[MACHINE] Deactivating app access to account information", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\userAccountInformation", "Value", "Deny", RegistryValueKind.String);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Remote Assistance", "fAllowFullControl", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Deactivating app access to account information failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[18])
                {
                    Log.FastLog("[MACHINE] Deactivating the upload of user activities", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\System", "UploadUserActivities", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\System", "PublishUserActivities", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Deactivating the upload of user activities failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[19])
                {
                    Log.FastLog("[MACHINE] Deactivating handwriting error reports", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\HandwritingErrorReports", "PreventHandwritingErrorReports", 1, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\TabletPC", "PreventHandwritingDataSharing", 1, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Deactivating handwriting error reports failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[20])
                {
                    Log.FastLog("[MACHINE] Deactivating advertising via Bluetooth", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\PolicyManager\current\device\Bluetooth", "AllowAdvertising", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Deactivating advertising via Bluetooth failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[21])
                {
                    Log.FastLog("[MACHINE][USER] Deactivating cross device message and clipboard sync", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Messaging", "AllowMessageSync", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Messaging", "AllowCrossDeviceClipboard", 0, RegistryValueKind.DWord);

                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\CrossDeviceResume\\Configuration", "IsResumeAllowed", 0, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\CrossDeviceResume\\Configuration", "IsOneDriveResumeAllowed", 0, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\CrossDeviceResume\\Configuration\\DynamicAppListing\\onedrive", "IsEnabled", 0, RegistryValueKind.DWord);
                    
                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", "IsEnabled", 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE][USER] Deactivating cross device message and clipboard sync failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[22])
                {
                    Log.FastLog("[MACHINE][USER] Deactivating Cortana", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Windows Search", "AllowCortana", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Windows Search", "AllowCortanaAboveLock", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\InputPersonalization", "AllowInputPersonalization", 0, RegistryValueKind.DWord);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Windows Search", "CortanaConsent", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Personalization\Settings", "AcceptedPrivacyPolicy", 0, RegistryValueKind.DWord);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\InputPersonalization", "RestrictImplicitTextCollection", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\InputPersonalization", "RestrictImplicitInkCollection", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\InputPersonalization\TrainedDataStore", "HarvestContacts", 0, RegistryValueKind.DWord);


                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE][USER] Deactivating narrator hotkey failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[23])
                {
                    Log.FastLog("[MACHINE] Deactivating reports to SpyNet", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows Defender\Spynet", "SubmitSamplesConsent", 2, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows Defender\Spynet", "SpyNetReporting", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\MRT", "DontReportInfectionInformation", 1, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Deactivating reports to SpyNet failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[24])
                {
                    Log.FastLog("[MACHINE][USER] Don't remember and show recently opened files", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer", "ShowFrequent", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer", "ShowRecent", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer", "ShowRecommendations", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer", "ShowCloudFilesInQuickAccess", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Start", "ShowRecentList", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Start_TrackDoc", 0, RegistryValueKind.DWord);
                    
                    // modern version of above?
                    // or explorer vs settings UI changes

                    Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", "Start_TrackDocs", 0, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Windows Search", "DisableFindMyFilesExperimentOverride", 0, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Windows Search", "FindMyFilesExperimentOverride", 0, RegistryValueKind.DWord);

                    RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\RecentDocs", true);
                    key?.DeleteSubKeyTree("RecentDocs", false);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE][USER] Don't remember recently opened files failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[25])
                {
                    Log.FastLog("[USER] Disabling lock screen tips and tricks", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338387Enabled", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "RotatingLockScreenOverlayEnabled", 0, RegistryValueKind.DWord);

                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[USER] Disabling lock screen tips and tricks failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[26])
                {
                    Log.FastLog("[MACHINE] Disabling DiagTrack Service", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Services\DiagTrack", "Start", 4, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Disabling DiagTrack Service failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[27])
                {
                    Log.FastLog("[MACHINE] Disabling Windows Error Reporting", LogSeverity.Info, PRIVACY_SOURCE);

                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\ControlSet001\Services\WerSvc", "Start", 4, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Windows Error Reporting", "AutoApproveOSDumps", 0, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Windows Error Reporting", "Disabled", 1, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Windows Error Reporting", "DontSendAdditionalData", 1, RegistryValueKind.DWord);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Windows Error Reporting\Consent", "DefaultOverrideBehavior", "0", RegistryValueKind.String);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Disabling Windows Error Reporting failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[28])
                {
                    Log.FastLog("[MACHINE] Disabling Mobile Device Management (MDM) registration", LogSeverity.Info, PRIVACY_SOURCE);
                    Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\CurrentVersion\MDM", "DisableRegistration", 1, RegistryValueKind.DWord);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Disabling Mobile Device Management (MDM) registration failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[29])
                {
                    Log.FastLog("[MACHINE] Deactivating CDP services", LogSeverity.Info, PRIVACY_SOURCE);

                    using RegistryKey serviceKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services", false);

                    foreach (String service in serviceKey.GetSubKeyNames())
                    {
                        if (!service.StartsWith("CDPSvc") && !service.StartsWith("CDPUserSvc")) continue;

                        Registry.SetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + service, "Start", 4, RegistryValueKind.DWord);
                        Log.FastLog("[MACHINE] " + service, LogSeverity.Info, PRIVACY_SOURCE);
                    }
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Deactivating CDP services failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[30])
                {
                    Log.FastLog("[MACHINE][USER] Trying overwriting CDP IdentityCRL for all users", LogSeverity.Info, PRIVACY_SOURCE);

                    using RegistryKey usersKey = Registry.Users.OpenSubKey("", false);

                    foreach (String user in usersKey.GetSubKeyNames())
                    {
                        try
                        {
                            using RegistryKey identityCRL = Registry.Users.OpenSubKey(user + "\\Software\\Microsoft\\IdentityCRL\\ExtendedProperties", false);
                        }
                        catch
                        {
                            continue;
                        }

                        Registry.SetValue("HKEY_USERS\\" + user + "\\Software\\Microsoft\\IdentityCRL\\ExtendedProperties", "LID", "0000000000000000", RegistryValueKind.String);
                        Log.FastLog("[MACHINE][USER] Set LID to 0000000000000000 for: " + user, LogSeverity.Info, PRIVACY_SOURCE);
                    }
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE][USER] Trying overwriting CDP IdentityCRL for all users failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[31])
                {
                    Log.FastLog("[MACHINE] Disabling Superfetch and its service", LogSeverity.Info, PRIVACY_SOURCE);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\System\\CurrentControlSet\\Control\\Session Manager\\Memory Management\\PrefetchParameters", "EnablePrefetcher", 0, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\System\\CurrentControlSet\\Control\\Session Manager\\Memory Management\\PrefetchParameters", "EnableSuperfetch", 0, RegistryValueKind.DWord);

                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\SysMain", "Start", 4, RegistryValueKind.DWord);

                    try
                    {
                        if (!Utility.Execute.Process(new("c:\\windows\\system32\\net.exe", "stop SysMain", true, true, true)).Success)
                        {
                            Log.FastLog("SysMain->stop failed", LogSeverity.Error, PRIVACY_SOURCE);
                        }
                        else Log.FastLog("Stopped SysMain", LogSeverity.Info, PRIVACY_SOURCE);
                    }
                    catch
                    {
                        Log.FastLog("Failed to execute net.exe to stop SysMain", LogSeverity.Error, PRIVACY_SOURCE);
                    }

                    try
                    {
                        Directory.Delete("C:\\Windows\\Prefetch", true);
                    }
                    catch (DirectoryNotFoundException exception)
                    {
                        Log.FastLog("[MACHINE] Failed to clean up C:\\Windows\\Prefetch: " + exception.Message, LogSeverity.Info, PRIVACY_SOURCE);
                    }
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE] Disabling Superfetch and its service failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            try
            {
                if (optionSelector.Result.UserSelection[32])
                {
                    Int64 now = DateTime.Now.ToFileTimeUtc();

                    Log.FastLog("[MACHINE] Deactivate App Diagnostics", LogSeverity.Info, PRIVACY_SOURCE);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\AppPrivacy", "LetAppsGetDiagnosticInfo", 2, RegistryValueKind.DWord);
                    Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore\\appDiagnostics", "Value", "Deny", RegistryValueKind.String);
                }
            }
            catch (Exception exception)
            {
                Log.FastLog("[MACHINE][User] Deactivate App Diagnostics failed with: " + exception.Message, LogSeverity.Error, PRIVACY_SOURCE);
            }

            Utility.RestartExplorerForUser();
        });

        // # # # # # # # # # # # # # # # # # # # # # # # # #

        Log.FastLog("Done, restart to apply all changes", LogSeverity.Info, PRIVACY_SOURCE);
    }
}