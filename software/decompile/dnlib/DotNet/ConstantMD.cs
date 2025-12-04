using System;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet
{
	// Token: 0x02000065 RID: 101
	internal sealed class ConstantMD : Constant, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0000C106 File Offset: 0x0000A306
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000C110 File Offset: 0x0000A310
		public ConstantMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			RawConstantRow rawConstantRow;
			readerModule.TablesStream.TryReadConstantRow(this.origRid, out rawConstantRow);
			this.type = (ElementType)rawConstantRow.Type;
			DataReader dataReader = readerModule.BlobStream.CreateReader(rawConstantRow.Value);
			this.value = ConstantMD.GetValue(this.type, ref dataReader);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0000C178 File Offset: 0x0000A378
		private static object GetValue(ElementType etype, ref DataReader reader)
		{
			switch (etype)
			{
			case ElementType.Boolean:
				if (reader.Length < 1U)
				{
					return false;
				}
				return reader.ReadBoolean();
			case ElementType.Char:
				if (reader.Length < 2U)
				{
					return '\0';
				}
				return reader.ReadChar();
			case ElementType.I1:
				if (reader.Length < 1U)
				{
					return 0;
				}
				return reader.ReadSByte();
			case ElementType.U1:
				if (reader.Length < 1U)
				{
					return 0;
				}
				return reader.ReadByte();
			case ElementType.I2:
				if (reader.Length < 2U)
				{
					return 0;
				}
				return reader.ReadInt16();
			case ElementType.U2:
				if (reader.Length < 2U)
				{
					return 0;
				}
				return reader.ReadUInt16();
			case ElementType.I4:
				if (reader.Length < 4U)
				{
					return 0;
				}
				return reader.ReadInt32();
			case ElementType.U4:
				if (reader.Length < 4U)
				{
					return 0U;
				}
				return reader.ReadUInt32();
			case ElementType.I8:
				if (reader.Length < 8U)
				{
					return 0L;
				}
				return reader.ReadInt64();
			case ElementType.U8:
				if (reader.Length < 8U)
				{
					return 0UL;
				}
				return reader.ReadUInt64();
			case ElementType.R4:
				if (reader.Length < 4U)
				{
					return 0f;
				}
				return reader.ReadSingle();
			case ElementType.R8:
				if (reader.Length < 8U)
				{
					return 0.0;
				}
				return reader.ReadDouble();
			case ElementType.String:
				return reader.ReadUtf16String((int)(reader.BytesLeft / 2U));
			case ElementType.Class:
				return null;
			}
			return null;
		}

		// Token: 0x040001BF RID: 447
		private readonly uint origRid;
	}
}
