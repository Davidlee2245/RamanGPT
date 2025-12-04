using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200023C RID: 572
	public class TextTabProperties
	{
		// Token: 0x06001B17 RID: 6935 RVA: 0x000D861D File Offset: 0x000D6C1D
		public TextTabProperties(TextTabAlignment alignment, double location, int tabLeader, int aligningChar)
		{
			this._alignment = alignment;
			this._location = location;
			this._tabLeader = tabLeader;
			this._aligningChar = aligningChar;
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x000D8642 File Offset: 0x000D6C42
		public TextTabAlignment Alignment
		{
			get
			{
				return this._alignment;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x000D864A File Offset: 0x000D6C4A
		public double Location
		{
			get
			{
				return this._location;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x000D8652 File Offset: 0x000D6C52
		public int TabLeader
		{
			get
			{
				return this._tabLeader;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x000D865A File Offset: 0x000D6C5A
		public int AligningCharacter
		{
			get
			{
				return this._aligningChar;
			}
		}

		// Token: 0x04001100 RID: 4352
		private TextTabAlignment _alignment;

		// Token: 0x04001101 RID: 4353
		private double _location;

		// Token: 0x04001102 RID: 4354
		private int _tabLeader;

		// Token: 0x04001103 RID: 4355
		private int _aligningChar;
	}
}
