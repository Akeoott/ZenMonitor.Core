// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using CommandLine;

namespace ZenMonitor.Core.Debug;

internal sealed class Options
{
    [Option('d', "dump", Required = true,
        HelpText = "Dump one singular snapshot depending on selected option.\nExample: --dump cpu\nAvailable options: all, cpu, memory, gpu, system, drive, network, process")]
    public required string DumpCategory { get; set; }

    [Option('v', "verbosity", HelpText = "Configure log level\n(verbose, debug, info, warn, error, fatal)")]
    public string? LogLevel { get; set; } = "debug";
}
