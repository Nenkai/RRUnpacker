//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/RRUnpacker
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using RR.Files.Database.Types;

namespace RR.Files.Database
{
    public class RRDBRowData
    {
        public List<IRRDBCell> Cells { get; set; } = new List<IRRDBCell>();
    }
}
