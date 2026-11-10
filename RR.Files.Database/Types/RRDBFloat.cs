//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/RRUnpacker
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using Syroot.BinaryData;

namespace RR.Files.Database.Types
{
	public class RRDBFloat : IRRDBCell
	{
		public float Value { get; set; }
		public RRDBFloat(float val)
		{
			Value = val;
		}

		public void Serialize(BinaryStream bs)
			=> bs.WriteSingle(Value);

		public override string ToString()
			=> Value.ToString();
    }
}
