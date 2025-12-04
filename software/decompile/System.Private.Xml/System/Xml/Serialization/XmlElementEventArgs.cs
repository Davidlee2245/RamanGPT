using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000655 RID: 1621
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlElementEventArgs : EventArgs
	{
		// Token: 0x060043C4 RID: 17348 RVA: 0x001D86C1 File Offset: 0x001D72C1
		internal XmlElementEventArgs(XmlElement elem, int lineNumber, int linePosition, object o, string qnames)
		{
			this._elem = elem;
			this._o = o;
			this._qnames = qnames;
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x060043C5 RID: 17349 RVA: 0x001D86EE File Offset: 0x001D72EE
		[Nullable(2)]
		public object ObjectBeingDeserialized
		{
			[NullableContext(2)]
			get
			{
				return this._o;
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x060043C6 RID: 17350 RVA: 0x001D86F6 File Offset: 0x001D72F6
		public XmlElement Element
		{
			get
			{
				return this._elem;
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x060043C7 RID: 17351 RVA: 0x001D86FE File Offset: 0x001D72FE
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x060043C8 RID: 17352 RVA: 0x001D8706 File Offset: 0x001D7306
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x060043C9 RID: 17353 RVA: 0x001D870E File Offset: 0x001D730E
		public string ExpectedElements
		{
			get
			{
				if (this._qnames != null)
				{
					return this._qnames;
				}
				return string.Empty;
			}
		}

		// Token: 0x040023AA RID: 9130
		private readonly object _o;

		// Token: 0x040023AB RID: 9131
		private readonly XmlElement _elem;

		// Token: 0x040023AC RID: 9132
		private readonly string _qnames;

		// Token: 0x040023AD RID: 9133
		private readonly int _lineNumber;

		// Token: 0x040023AE RID: 9134
		private readonly int _linePosition;
	}
}
