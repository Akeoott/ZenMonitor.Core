// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Runtime.InteropServices;

namespace ZenMonitor.Core.Windows.Platform;

// ReSharper disable InconsistentNaming
[SupportedOSPlatform("windows")]
public partial class WindowsSystem
{
    #region WindowsCpuReader
    [LibraryImport("kernel32.dll", EntryPoint = "GetSystemInfo")]
    private static partial void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

    [LibraryImport("kernel32.dll", EntryPoint = "GetSystemTimes")]
    private static partial int GetSystemTimes(
        out long lpIdleTime,
        out long lpKernelTime,
        out long lpUserTime);

    [LibraryImport("ntdll.dll", EntryPoint = "NtQuerySystemInformation")]
    private static partial int NtQuerySystemInformation(
        int SystemInformationClass,
        IntPtr SystemInformation,
        int SystemInformationLength,
        out int ReturnLength);
    #endregion
}
