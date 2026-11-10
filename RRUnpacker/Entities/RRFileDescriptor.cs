//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/RRUnpacker
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace RRUnpacker.Entities;

public class RRFileDescriptor
{
    public long Offset { get; set; }

    public string Name { get; set; }
    public uint OffsetWithinContainer { get; set; }
    public uint FileSizeWithinContainer { get; set; }

    public override string ToString()
    {
        return $"{Name} | ContainerOffset: {OffsetWithinContainer:X8} | Size: {FileSizeWithinContainer:X8}";
    }
}
