using System;
using System.Diagnostics;

namespace System.Xml.Xsl
{
	// Token: 0x020003EE RID: 1006
	[DebuggerDisplay("({Line},{Pos})")]
	internal struct Location
	{
		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x0600296E RID: 10606 RVA: 0x001416DF File Offset: 0x001402DF
		public int Line
		{
			get
			{
				return (int)(this._value >> 32);
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x0600296F RID: 10607 RVA: 0x001416EB File Offset: 0x001402EB
		public int Pos
		{
			get
			{
				return (int)this._value;
			}
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x001416F4 File Offset: 0x001402F4
		public Location(int line, int pos)
		{
			this._value = (ulong)((long)line << 32 | (long)((ulong)pos));
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x00141704 File Offset: 0x00140304
		public bool LessOrEqual(Location that)
		{
			return this._value <= that._value;
		}

		// Token: 0x040016AB RID: 5803
		private readonly ulong _value;
	}
}
