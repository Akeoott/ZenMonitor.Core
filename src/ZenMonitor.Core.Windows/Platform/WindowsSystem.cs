// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;

using Microsoft.Win32;

using ZenMonitor.Core.Windows.Models;

namespace ZenMonitor.Core.Windows.Platform;

/// <summary>
/// Windows implementation of <see cref="IWindowsSystem"/> using native Win32 API calls
/// (P/Invoke) and WMI for hardware metrics.
/// </summary>
[ExcludeFromCodeCoverage]
[SupportedOSPlatform("windows")]
public partial class WindowsSystem(IWindowsCpuReader rawCpu) : IWindowsSystem
{
    /// <inheritdoc />
    public IWindowsCpuReader Cpu { get; } = rawCpu;

    #region WindowsCpuReader
    /// <summary>
    /// Implementation of <see cref="IWindowsCpuReader"/> that gets CPU metrics
    /// </summary>
    public class WindowsCpuReader : IWindowsCpuReader
    {
        /// <inheritdoc />
        public string GetProcessorName()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
                return (string?)key?.GetValue("ProcessorNameString") ?? "Unknown CPU";
            }
            catch
            {
                return "Unknown CPU";
            }
        }

        /// <inheritdoc />
        public int GetProcessorCount()
        {
            GetSystemInfo(out var info);
            return (int)info.dwNumberOfProcessors;
        }

        /// <inheritdoc />
        public int GetCpuFrequencyMHz()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
                var value = key?.GetValue("~MHz");
                return value is int mhz ? mhz : 0;
            }
            catch
            {
                return 0;
            }
        }

        /// <inheritdoc />
        public CpuTimeTicks GetSystemTimes()
        {
            var result = WindowsSystem.GetSystemTimes(out var idle, out var kernel, out var user);
            return result == 0
                ? new CpuTimeTicks(0, 0, 0)
                : new CpuTimeTicks(idle, kernel, user);
        }

        /// <inheritdoc />
        public CpuTimeTicks[] GetPerCoreTimes()
        {
            var coreCount = GetProcessorCount();
            var structSize = Marshal.SizeOf<SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION>();
            var bufferSize = structSize * coreCount;

            var buffer = Marshal.AllocHGlobal(bufferSize);
            try
            {
                var ret = NtQuerySystemInformation(
                    SystemProcessorPerformanceInformation,
                    buffer,
                    bufferSize,
                    out _);

                if (ret != 0)
                    return [.. Enumerable.Repeat(new CpuTimeTicks(0, 0, 0), coreCount)];

                var results = new CpuTimeTicks[coreCount];
                for (var i = 0; i < coreCount; i++)
                {
                    var ptr = buffer + (i * structSize);
                    var perf = Marshal.PtrToStructure<SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION>(ptr);
                    results[i] = new CpuTimeTicks(perf.IdleTime, perf.KernelTime, perf.UserTime);
                }

                return results;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        /// <inheritdoc />
        public int GetTemperature()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    @"root\WMI",
                    "SELECT * FROM MSAcpi_ThermalZoneTemperature");

                foreach (var obj in searcher.Get().Cast<ManagementObject>())
                {
                    var tempKelvin = (uint)(obj["CurrentTemperature"] ?? 0);
                    if (tempKelvin > 0)
                        return (int)((tempKelvin - 2732) / 10.0);
                }
            }
            catch
            {
                // WMI may not be available or thermal zone may not exist
            }

            return 0;
        }

        /// <inheritdoc />
        public double GetPowerDraw()
        {
            // TODO: Add Power draw fetching
            return 0.0;
        }
    }
    #endregion
}
