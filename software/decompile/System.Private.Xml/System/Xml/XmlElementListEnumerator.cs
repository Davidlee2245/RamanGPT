using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x02000259 RID: 601
	internal class XmlElementListEnumerator : IEnumerator
	{
		// Token: 0x06001A3F RID: 6719 RVA: 0x000ECD36 File Offset: 0x000EB936
		public XmlElementListEnumerator(XmlElementList list)
		{
			this._list = list;
			this._curElem = null;
			this._changeCount = list.ChangeCount;
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x000ECD58 File Offset: 0x000EB958
		public bool MoveNext()
		{
			if (this._list.ChangeCount != this._changeCount)
			{
				throw new InvalidOperationException(SR.Xdom_Enum_ElementList);
			}
			this._curElem = this._list.GetNextNode(this._curElem);
			return this._curElem != null;
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x000ECD98 File Offset: 0x000EB998
		public void Reset()
		{
			this._curElem = null;
			this._changeCount = this._list.ChangeCount;
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x000ECDB2 File Offset: 0x000EB9B2
		public object Current
		{
			get
			{
				return this._curElem;
			}
		}

		// Token: 0x04000DA0 RID: 3488
		private readonly XmlElementList _list;

		// Token: 0x04000DA1 RID: 3489
		private XmlNode _curElem;

		// Token: 0x04000DA2 RID: 3490
		private int _changeCount;
	}
}
