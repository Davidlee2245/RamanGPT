using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000508 RID: 1288
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct IdIterator
	{
		// Token: 0x06003286 RID: 12934 RVA: 0x00170DF5 File Offset: 0x0016F9F5
		public void Create(XPathNavigator context, string value)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._idrefs = XmlConvert.SplitString(value);
			this._idx = -1;
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x00170E1C File Offset: 0x0016FA1C
		public bool MoveNext()
		{
			for (;;)
			{
				this._idx++;
				if (this._idx >= this._idrefs.Length)
				{
					break;
				}
				if (this._navCurrent.MoveToId(this._idrefs[this._idx]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003288 RID: 12936 RVA: 0x00170E59 File Offset: 0x0016FA59
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001CBA RID: 7354
		private XPathNavigator _navCurrent;

		// Token: 0x04001CBB RID: 7355
		private string[] _idrefs;

		// Token: 0x04001CBC RID: 7356
		private int _idx;
	}
}
