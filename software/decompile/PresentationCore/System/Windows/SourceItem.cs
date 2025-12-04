using System;

namespace System.Windows
{
	// Token: 0x0200044C RID: 1100
	internal struct SourceItem
	{
		// Token: 0x06002EDF RID: 11999 RVA: 0x00128FA9 File Offset: 0x001275A9
		internal SourceItem(int startIndex, object source)
		{
			this._startIndex = startIndex;
			this._source = source;
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x00128FB9 File Offset: 0x001275B9
		internal int StartIndex
		{
			get
			{
				return this._startIndex;
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06002EE1 RID: 12001 RVA: 0x00128FC1 File Offset: 0x001275C1
		internal object Source
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x00128FC9 File Offset: 0x001275C9
		public override bool Equals(object o)
		{
			return this.Equals((SourceItem)o);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x00128FD7 File Offset: 0x001275D7
		public bool Equals(SourceItem sourceItem)
		{
			return sourceItem._startIndex == this._startIndex && sourceItem._source == this._source;
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x00128FF7 File Offset: 0x001275F7
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x00129009 File Offset: 0x00127609
		public static bool operator ==(SourceItem sourceItem1, SourceItem sourceItem2)
		{
			return sourceItem1.Equals(sourceItem2);
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x00129013 File Offset: 0x00127613
		public static bool operator !=(SourceItem sourceItem1, SourceItem sourceItem2)
		{
			return !sourceItem1.Equals(sourceItem2);
		}

		// Token: 0x04001EE8 RID: 7912
		private int _startIndex;

		// Token: 0x04001EE9 RID: 7913
		private object _source;
	}
}
