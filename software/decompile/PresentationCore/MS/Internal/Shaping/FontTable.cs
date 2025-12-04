using System;
using System.IO;

namespace MS.Internal.Shaping
{
	// Token: 0x02000150 RID: 336
	internal class FontTable
	{
		// Token: 0x0600117C RID: 4476 RVA: 0x000B3167 File Offset: 0x000B1767
		public FontTable(byte[] data)
		{
			this.m_data = data;
			if (data != null)
			{
				this.m_length = (uint)data.Length;
				return;
			}
			this.m_length = 0U;
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x000B318A File Offset: 0x000B178A
		public bool IsPresent
		{
			get
			{
				return this.m_data != null;
			}
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x000B3195 File Offset: 0x000B1795
		public ushort GetUShort(int offset)
		{
			Invariant.Assert(this.m_data != null);
			if ((long)(offset + 1) >= (long)((ulong)this.m_length))
			{
				throw new FileFormatException();
			}
			return (ushort)(((int)this.m_data[offset] << 8) + (int)this.m_data[offset + 1]);
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x000B31CE File Offset: 0x000B17CE
		public short GetShort(int offset)
		{
			Invariant.Assert(this.m_data != null);
			if ((long)(offset + 1) >= (long)((ulong)this.m_length))
			{
				throw new FileFormatException();
			}
			return (short)(((int)this.m_data[offset] << 8) + (int)this.m_data[offset + 1]);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x000B3208 File Offset: 0x000B1808
		public uint GetUInt(int offset)
		{
			Invariant.Assert(this.m_data != null);
			if ((long)(offset + 3) >= (long)((ulong)this.m_length))
			{
				throw new FileFormatException();
			}
			return (uint)(((int)this.m_data[offset] << 24) + ((int)this.m_data[offset + 1] << 16) + ((int)this.m_data[offset + 2] << 8) + (int)this.m_data[offset + 3]);
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x000B3195 File Offset: 0x000B1795
		public ushort GetOffset(int offset)
		{
			Invariant.Assert(this.m_data != null);
			if ((long)(offset + 1) >= (long)((ulong)this.m_length))
			{
				throw new FileFormatException();
			}
			return (ushort)(((int)this.m_data[offset] << 8) + (int)this.m_data[offset + 1]);
		}

		// Token: 0x04000BD1 RID: 3025
		public const int InvalidOffset = 2147483647;

		// Token: 0x04000BD2 RID: 3026
		public const int NullOffset = 0;

		// Token: 0x04000BD3 RID: 3027
		private byte[] m_data;

		// Token: 0x04000BD4 RID: 3028
		private uint m_length;
	}
}
