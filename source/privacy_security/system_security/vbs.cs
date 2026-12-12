using System;
using BSS.Logging;
using Microsoft.Win32;
using System.Threading.Tasks;

/* 
 * https://learn.microsoft.com/en-us/windows/security/identity-protection/credential-guard/configure?tabs=intune#disable-credential-guard-with-uefi-lock
 * mountvol X: /s
 * copy %WINDIR%\System32\SecConfig.efi X:\EFI\Microsoft\Boot\SecConfig.efi /Y
 * bcdedit /create {0cb3b571-2f2e-4343-a879-d86a476d7215} /d "DebugTool" /application osloader
 * bcdedit /set {0cb3b571-2f2e-4343-a879-d86a476d7215} path "\EFI\Microsoft\Boot\SecConfig.efi"
 * bcdedit /set {bootmgr} bootsequence {0cb3b571-2f2e-4343-a879-d86a476d7215}
 * bcdedit /set {0cb3b571-2f2e-4343-a879-d86a476d7215} loadoptions DISABLE-LSA-ISO,DISABLE-VBS
 * bcdedit /set {0cb3b571-2f2e-4343-a879-d86a476d7215} device partition=X:
 * mountvol X: /d
 * 
 * dmpstore -d VbsPolicy
 * 
 * https://github.com/pbatard/UEFI-Shell
 */

public sealed partial class SystemSecurityWindow
{
    private const String VBS_SOURCE = "VBS";

    private static Task VBS()
    {
        System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
               "Do you wish to enable VBS and its features:\n" +
               "- Kernel Mode Hardware Enforced Stack Protection\n" +
               "- Credential Guard\n" +
               "- Hypervisor Enforced Code Integrity\n" +
               "- Secure Launch\n" +
               "- Machine Identity Isolation\n" +
               "- Virtualization Based Protection of Code Integrity\n\n" +
               "Press Yes to enable, and No to disable the features.",
               "Virtualization based security",
               System.Windows.Forms.MessageBoxButtons.YesNoCancel,
               System.Windows.Forms.MessageBoxIcon.Question);

        if (result == System.Windows.Forms.DialogResult.Cancel) return Task.CompletedTask;
        else if (result == System.Windows.Forms.DialogResult.Yes) EnableVBS();
        else DisableVBS();

        Log.FastLog("Done", LogSeverity.Info, VBS_SOURCE);

        return Task.CompletedTask;
    }

    private static void EnableVBS()
    {
        Boolean useUEFILock = false;

        System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
               "Enable with UEFI lock?\n",
               "Virtualization based security",
               System.Windows.Forms.MessageBoxButtons.YesNoCancel,
               System.Windows.Forms.MessageBoxIcon.Question);

        if (result == System.Windows.Forms.DialogResult.Cancel) return;
        else if (result == System.Windows.Forms.DialogResult.Yes) useUEFILock = true;

        RegistryKey controlDeviceGuard = Registry.LocalMachine.OpenSubKey("System\\CurrentControlSet\\Control", true);
        controlDeviceGuard?.DeleteSubKeyTree("DeviceGuard", false);

        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Lsa", "LsaCfgFlags", useUEFILock ? 1 : 2, RegistryValueKind.DWord);

        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "RequirePlatformSecurityFeatures", 3, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "ConfigureKernelShadowStacksLaunch", 1, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "ConfigureSystemGuardLaunch", 1, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "MachineIdentityIsolation", 2, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "LsaCfgFlags", useUEFILock ? 1 : 2, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "HVCIMATRequired", 1, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "HypervisorEnforcedCodeIntegrity", useUEFILock ? 1 : 2, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "EnableVirtualizationBasedSecurity", 1, RegistryValueKind.DWord);

        Registry.SetValue(@"HKEY_LOCAL_MACHINE\System\CurrentControlSet\Control\DeviceGuard", "Locked", useUEFILock ? 1 : 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\System\CurrentControlSet\Control\DeviceGuard", "EnableVirtualizationBasedSecurity", 1, RegistryValueKind.DWord);

        Registry.SetValue(@"HKEY_LOCAL_MACHINE\System\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Locked", useUEFILock ? 1 : 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\System\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "HVCIMATRequired", 1, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\System\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled", 1, RegistryValueKind.DWord);

        Registry.SetValue(@"HKEY_LOCAL_MACHINE\System\CurrentControlSet\Control\DeviceGuard\Scenarios\KernelShadowStacks", "Enabled", 1, RegistryValueKind.DWord);

        Log.FastLog($"Enabled virtualization based security features {(useUEFILock ? "with" : "without")} UEFI lock, a restart is needed to apply the changes. You may want check the status with msinfo32 | consider using 'bcdedit /set hypervisorlaunchtype on'", LogSeverity.Info, VBS_SOURCE);
    }

    private static void DisableVBS()
    {
        RegistryKey systemDeviceGuard = Registry.LocalMachine.OpenSubKey("System\\CurrentControlSet\\Control", true);
        systemDeviceGuard?.DeleteSubKeyTree("DeviceGuard", false);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Lsa", "LsaCfgFlags", 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\DeviceGuard", "Locked", 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\DeviceGuard", "EnableVirtualizationBasedSecurity", 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Locked", 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled", 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\System\CurrentControlSet\Control\DeviceGuard\Scenarios\KernelShadowStacks", "Enabled", 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\System\CurrentControlSet\Control\DeviceGuard\Scenarios\KernelShadowStacks", "AuditModeEnabled", 0, RegistryValueKind.DWord);

        RegistryKey deviceGuardPolicy = Registry.LocalMachine.OpenSubKey("Software\\Policies\\Microsoft\\Windows", true);
        deviceGuardPolicy?.DeleteSubKeyTree("DeviceGuard", false);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "LsaCfgFlags", 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "HypervisorEnforcedCodeIntegrity", 0, RegistryValueKind.DWord);
        Registry.SetValue(@"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\DeviceGuard", "EnableVirtualizationBasedSecurity", 0, RegistryValueKind.DWord);

        Log.FastLog($"Removed VBS config values from the registry, a restart is needed to apply the changes. You may want check the status with msinfo32 | consider using 'bcdedit /set hypervisorlaunchtype off'", LogSeverity.Info, VBS_SOURCE);

        System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
               "You may or may not need to remove the UEFI lock (EFI variable)\n" +
               "In EFI Shell> dmpstore -d VbsPolicy",
               "Virtualization based security",
               System.Windows.Forms.MessageBoxButtons.OK,
               System.Windows.Forms.MessageBoxIcon.Information);
    }
}