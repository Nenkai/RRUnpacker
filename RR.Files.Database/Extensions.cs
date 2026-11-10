//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/RRUnpacker
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using Syroot.BinaryData;

namespace RR.Files.Database
{
    public static class Extensions
    {
        public static void AlignWithValue(this BinaryStream bs, byte value, uint alignment)
        {
            while (bs.Position % alignment != 0)
                bs.WriteByte(value);
        }
    }
}
