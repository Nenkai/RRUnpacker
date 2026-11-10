//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/RRUnpacker
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using RRUnpacker.Entities;

using System.Collections.Generic;

namespace RRUnpacker.TOC;

public interface ITableOfContents
{
    public void Read();

    public List<RRContainerDescriptor> GetContainers(string fileName);

    public List<RRFileDescriptor> GetFiles(string fileName);
}
