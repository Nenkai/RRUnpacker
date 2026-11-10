//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/RRUnpacker
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using Syroot.BinaryData;

namespace RR.Files.Database.Types
{
	public class RRDBString : IRRDBCell
	{
		public string Value { get; set; }
		public int StringOffset { get; set; }

		public RRDBString(string val)
		{
			Value = val;
		}

		public void Serialize(BinaryStream bs)
			=> bs.WriteInt32(StringOffset);

		public override string ToString()
			=> Value;
    }
}
