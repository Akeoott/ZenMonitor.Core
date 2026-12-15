// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text;

using Microsoft.Win32;

using ZenMonitor.Core.Models;

namespace ZenMonitor.Core.Services;

internal static class VendorDetection
{
    internal static (Vendor Cpu, Vendor Gpu) Vendors = RunDetection();

    private static (Vendor, Vendor) RunDetection()
    {
        try
        {
            if (OperatingSystem.IsLinux())
            {
                return (DetectCpuLinux(), DetectGpuLinux());
            }
            else if (OperatingSystem.IsWindows())
            {
                return (DetectCpuWindows(), DetectGpuWindows());
            }
            else
            {
                return (Vendor.Unknown, Vendor.Unknown);
            }
        }
        catch
        {
            return (Vendor.Unknown, Vendor.Unknown);
        }
    }

    [SupportedOSPlatform("linux")]
    private static Vendor DetectCpuLinux()
    {
        const string hwmonBaseDir = "/sys/class/hwmon";
        if (!Directory.Exists(hwmonBaseDir))
            return Vendor.Unknown;

        foreach (var hwmonDir in Directory.GetDirectories(hwmonBaseDir))
        {
            var nameFile = Path.Combine(hwmonDir, "name");
            if (!File.Exists(nameFile))
                continue;

            switch (File.ReadAllText(nameFile).Trim())
            {
                case "coretemp":
                    return Vendor.Intel;
                case "k10temp":
                    return Vendor.Amd;
            }
        }

        return Vendor.Unknown;
    }

    [SupportedOSPlatform("windows")]
    private static Vendor DetectCpuWindows()
    {
        if (!X86Base.IsSupported)
            return Vendor.Unknown;

        var (_, ebx, ecx, edx) = X86Base.CpuId(0, 0);
        Span<int> registers = [ebx, edx, ecx];
        var vendorString = Encoding.ASCII.GetString(MemoryMarshal.AsBytes(registers));

        return vendorString switch
        {
            "GenuineIntel" => Vendor.Intel,
            "AuthenticAMD" => Vendor.Amd,
            _ => Vendor.Unknown
        };
    }


    [SupportedOSPlatform("linux")]
    private static Vendor DetectGpuLinux()
    {
        const string drmBaseDir = "/sys/class/drm";
        if (Directory.Exists(drmBaseDir))
        {
            var hasAmd = false;
            foreach (var card in Directory.GetDirectories(drmBaseDir, "card*"))
            {
                var vendorFile = Path.Combine(card, "device", "vendor");
                if (!File.Exists(vendorFile))
                    continue;

                var vendorId = File.ReadAllText(vendorFile).Trim();
                switch (vendorId)
                {
                    case "0x10de":
                        return Vendor.Nvidia;
                    case "0x1002":
                        hasAmd = true;
                        break;
                }
            }

            if (hasAmd)
                return Vendor.Amd;
        }

        if (Directory.Exists("/proc/driver/nvidia") || File.Exists("/usr/bin/nvidia-smi"))
            return Vendor.Nvidia;

        return Vendor.Unknown;
    }

    [SupportedOSPlatform("windows")]
    private static Vendor DetectGpuWindows()
    {
        const string gpuClass = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
        using var gpuKey = Registry.LocalMachine.OpenSubKey(gpuClass);
        if (gpuKey == null)
            return Vendor.Unknown;

        foreach (var subKeyName in gpuKey.GetSubKeyNames())
        {
            using var subKey = gpuKey.OpenSubKey(subKeyName);
            var provider = subKey?.GetValue("ProviderName") as string;
            if (string.IsNullOrEmpty(provider))
                continue;

            if (provider.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))
                return Vendor.Nvidia;

            if (provider.Contains("AMD", StringComparison.OrdinalIgnoreCase) || provider.Contains("Advanced Micro Devices", StringComparison.OrdinalIgnoreCase))
                return Vendor.Amd;
        }

        return Vendor.Unknown;
    }
}
