using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200018C RID: 396
	internal struct ScriptTable
	{
		// Token: 0x0600137A RID: 4986 RVA: 0x000BA5A4 File Offset: 0x000B8BA4
		public LangSysTable FindLangSys(FontTable Table, uint Tag)
		{
			if (this.IsNull)
			{
				return new LangSysTable(int.MaxValue);
			}
			if (Tag != 1684434036U)
			{
				for (ushort num = 0; num < this.GetLangSysCount(Table); num += 1)
				{
					if (this.GetLangSysTag(Table, num) == Tag)
					{
						return this.GetLangSysTable(Table, num);
					}
				}
				return new LangSysTable(int.MaxValue);
			}
			if (this.IsDefaultLangSysExists(Table))
			{
				return new LangSysTable(this.offset + (int)Table.GetOffset(this.offset));
			}
			return new LangSysTable(int.MaxValue);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x000BA62A File Offset: 0x000B8C2A
		public bool IsDefaultLangSysExists(FontTable Table)
		{
			return Table.GetOffset(this.offset) > 0;
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x000BA63B File Offset: 0x000B8C3B
		public LangSysTable GetDefaultLangSysTable(FontTable Table)
		{
			if (this.IsDefaultLangSysExists(Table))
			{
				return new LangSysTable(this.offset + (int)Table.GetOffset(this.offset));
			}
			return new LangSysTable(int.MaxValue);
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x000BA669 File Offset: 0x000B8C69
		public ushort GetLangSysCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x000BA679 File Offset: 0x000B8C79
		public uint GetLangSysTag(FontTable Table, ushort Index)
		{
			return Table.GetUInt(this.offset + 4 + (int)(Index * 6));
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x000BA68D File Offset: 0x000B8C8D
		public LangSysTable GetLangSysTable(FontTable Table, ushort Index)
		{
			return new LangSysTable(this.offset + (int)Table.GetOffset(this.offset + 4 + (int)(Index * 6) + 4));
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x000BA6AF File Offset: 0x000B8CAF
		public ScriptTable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x000BA6B8 File Offset: 0x000B8CB8
		public bool IsNull
		{
			get
			{
				return this.offset == int.MaxValue;
			}
		}

		// Token: 0x04000D34 RID: 3380
		private const int offsetDefaultLangSys = 0;

		// Token: 0x04000D35 RID: 3381
		private const int offsetLangSysCount = 2;

		// Token: 0x04000D36 RID: 3382
		private const int offsetLangSysRecordArray = 4;

		// Token: 0x04000D37 RID: 3383
		private const int sizeLangSysRecord = 6;

		// Token: 0x04000D38 RID: 3384
		private const int offsetLangSysRecordTag = 0;

		// Token: 0x04000D39 RID: 3385
		private const int offsetLangSysRecordOffset = 4;

		// Token: 0x04000D3A RID: 3386
		private int offset;
	}
}
