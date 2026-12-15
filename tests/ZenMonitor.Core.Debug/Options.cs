// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Collections.Generic;

using CommandLine;

namespace ZenMonitor.Core.Debug;

internal sealed class Options
{
    [Option('d', "dump", Required = true,
        HelpText = "Dump telemetry snapshots for one or more categories.\nExample: --dump cpu gpu\nAvailable categories: all, cpu, drive, gpu, memory, network, process, system")]
    public required IEnumerable<string> DumpCategories { get; set; }

    [Option('v', "verbosity", Default = "debug",
        HelpText = "Configure log level\n(verbose, debug, info, warn, error, fatal)")]
    public string? LogLevel { get; set; } = "debug";
}
