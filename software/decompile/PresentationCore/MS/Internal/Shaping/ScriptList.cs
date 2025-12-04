using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200018B RID: 395
	internal struct ScriptList
	{
		// Token: 0x06001375 RID: 4981 RVA: 0x000BA518 File Offset: 0x000B8B18
		public ScriptTable FindScript(FontTable Table, uint Tag)
		{
			for (ushort num = 0; num < this.GetScriptCount(Table); num += 1)
			{
				if (this.GetScriptTag(Table, num) == Tag)
				{
					return this.GetScriptTable(Table, num);
				}
			}
			return new ScriptTable(int.MaxValue);
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x000BA556 File Offset: 0x000B8B56
		public ushort GetScriptCount(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x000BA564 File Offset: 0x000B8B64
		public uint GetScriptTag(FontTable Table, ushort Index)
		{
			return Table.GetUInt(this.offset + 2 + (int)(Index * 6));
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x000BA578 File Offset: 0x000B8B78
		public ScriptTable GetScriptTable(FontTable Table, ushort Index)
		{
			return new ScriptTable(this.offset + (int)Table.GetOffset(this.offset + 2 + (int)(Index * 6) + 4));
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x000BA59A File Offset: 0x000B8B9A
		public ScriptList(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000D2E RID: 3374
		private const int offsetScriptCount = 0;

		// Token: 0x04000D2F RID: 3375
		private const int offsetScriptRecordArray = 2;

		// Token: 0x04000D30 RID: 3376
		private const int sizeScriptRecord = 6;

		// Token: 0x04000D31 RID: 3377
		private const int offsetScriptRecordTag = 0;

		// Token: 0x04000D32 RID: 3378
		private const int offsetScriptRecordOffset = 4;

		// Token: 0x04000D33 RID: 3379
		private int offset;
	}
}
