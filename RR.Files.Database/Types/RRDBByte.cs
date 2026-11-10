//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/RRUnpacker
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using Syroot.BinaryData;

namespace RR.Files.Database.Types
{
	public class RRDBByte : IRRDBCell
	{
		public byte Value { get; set; }
		public RRDBByte(byte val)
		{
			Value = val;
		}

		public void Serialize(BinaryStream bs)
			=> bs.WriteByte(Value);

		public override string ToString()
			=> Value.ToString();
	}
}
