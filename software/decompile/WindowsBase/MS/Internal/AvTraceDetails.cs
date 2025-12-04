using System;

namespace MS.Internal
{
	// Token: 0x0200003E RID: 62
	internal class AvTraceDetails
	{
		// Token: 0x0600035B RID: 859 RVA: 0x0002FEC0 File Offset: 0x0002E4C0
		public AvTraceDetails(int id, string[] labels)
		{
			this._id = id;
			this._labels = labels;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0002FED6 File Offset: 0x0002E4D6
		public int Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0002FEDE File Offset: 0x0002E4DE
		public virtual string Message
		{
			get
			{
				return this._labels[0];
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0002FEE8 File Offset: 0x0002E4E8
		public string[] Labels
		{
			get
			{
				return this._labels;
			}
		}

		// Token: 0x04000865 RID: 2149
		private int _id;

		// Token: 0x04000866 RID: 2150
		private string[] _labels;
	}
}
