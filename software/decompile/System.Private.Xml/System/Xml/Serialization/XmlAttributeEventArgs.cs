using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000653 RID: 1619
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlAttributeEventArgs : EventArgs
	{
		// Token: 0x060043BA RID: 17338 RVA: 0x001D865E File Offset: 0x001D725E
		internal XmlAttributeEventArgs(XmlAttribute attr, int lineNumber, int linePosition, object o, string qnames)
		{
			this._attr = attr;
			this._o = o;
			this._qnames = qnames;
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x060043BB RID: 17339 RVA: 0x001D868B File Offset: 0x001D728B
		[Nullable(2)]
		public object ObjectBeingDeserialized
		{
			[NullableContext(2)]
			get
			{
				return this._o;
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x060043BC RID: 17340 RVA: 0x001D8693 File Offset: 0x001D7293
		public XmlAttribute Attr
		{
			get
			{
				return this._attr;
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x060043BD RID: 17341 RVA: 0x001D869B File Offset: 0x001D729B
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x060043BE RID: 17342 RVA: 0x001D86A3 File Offset: 0x001D72A3
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x060043BF RID: 17343 RVA: 0x001D86AB File Offset: 0x001D72AB
		public string ExpectedAttributes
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

		// Token: 0x040023A5 RID: 9125
		private readonly object _o;

		// Token: 0x040023A6 RID: 9126
		private readonly XmlAttribute _attr;

		// Token: 0x040023A7 RID: 9127
		private readonly string _qnames;

		// Token: 0x040023A8 RID: 9128
		private readonly int _lineNumber;

		// Token: 0x040023A9 RID: 9129
		private readonly int _linePosition;
	}
}
