using System;
using System.Diagnostics;
using dnlib.DotNet.Writer;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200025A RID: 602
	[DebuggerDisplay("{offset} {size} {name}")]
	public sealed class ColumnInfo
	{
		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x00059595 File Offset: 0x00057795
		public int Index
		{
			get
			{
				return (int)this.index;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x0005959D File Offset: 0x0005779D
		// (set) Token: 0x06001D54 RID: 7508 RVA: 0x000595A5 File Offset: 0x000577A5
		public int Offset
		{
			get
			{
				return (int)this.offset;
			}
			internal set
			{
				this.offset = (byte)value;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x000595AF File Offset: 0x000577AF
		// (set) Token: 0x06001D56 RID: 7510 RVA: 0x000595B7 File Offset: 0x000577B7
		public int Size
		{
			get
			{
				return (int)this.size;
			}
			internal set
			{
				this.size = (byte)value;
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x000595C1 File Offset: 0x000577C1
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x000595C9 File Offset: 0x000577C9
		public ColumnSize ColumnSize
		{
			get
			{
				return this.columnSize;
			}
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x000595D1 File Offset: 0x000577D1
		public ColumnInfo(byte index, string name, ColumnSize columnSize)
		{
			this.index = index;
			this.name = name;
			this.columnSize = columnSize;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x000595EE File Offset: 0x000577EE
		public ColumnInfo(byte index, string name, ColumnSize columnSize, byte offset, byte size)
		{
			this.index = index;
			this.name = name;
			this.columnSize = columnSize;
			this.offset = offset;
			this.size = size;
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0005961C File Offset: 0x0005781C
		public uint Read(ref DataReader reader)
		{
			switch (this.size)
			{
			case 1:
				return (uint)reader.ReadByte();
			case 2:
				return (uint)reader.ReadUInt16();
			case 4:
				return reader.ReadUInt32();
			}
			throw new InvalidOperationException("Invalid column size");
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x00059671 File Offset: 0x00057871
		internal uint Unsafe_Read24(ref DataReader reader)
		{
			if (this.size != 2)
			{
				return reader.Unsafe_ReadUInt32();
			}
			return (uint)reader.Unsafe_ReadUInt16();
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x0005968C File Offset: 0x0005788C
		public void Write(DataWriter writer, uint value)
		{
			switch (this.size)
			{
			case 1:
				writer.WriteByte((byte)value);
				return;
			case 2:
				writer.WriteUInt16((ushort)value);
				return;
			case 4:
				writer.WriteUInt32(value);
				return;
			}
			throw new InvalidOperationException("Invalid column size");
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x000596DE File Offset: 0x000578DE
		internal void Write24(DataWriter writer, uint value)
		{
			if (this.size == 2)
			{
				writer.WriteUInt16((ushort)value);
				return;
			}
			writer.WriteUInt32(value);
		}

		// Token: 0x04000B26 RID: 2854
		private readonly byte index;

		// Token: 0x04000B27 RID: 2855
		private byte offset;

		// Token: 0x04000B28 RID: 2856
		private readonly ColumnSize columnSize;

		// Token: 0x04000B29 RID: 2857
		private byte size;

		// Token: 0x04000B2A RID: 2858
		private readonly string name;
	}
}
