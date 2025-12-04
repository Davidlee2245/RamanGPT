using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x02000273 RID: 627
	internal class XmlNodeListEnumerator : IEnumerator
	{
		// Token: 0x06001BDF RID: 7135 RVA: 0x000F29A1 File Offset: 0x000F15A1
		public XmlNodeListEnumerator(XPathNodeList list)
		{
			this._list = list;
			this._index = -1;
			this._valid = false;
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x000F29BE File Offset: 0x000F15BE
		public void Reset()
		{
			this._index = -1;
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x000F29C8 File Offset: 0x000F15C8
		public bool MoveNext()
		{
			this._index++;
			int num = this._list.ReadUntil(this._index + 1);
			if (num - 1 < this._index)
			{
				return false;
			}
			this._valid = (this._list[this._index] != null);
			return this._valid;
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001BE2 RID: 7138 RVA: 0x000F2A24 File Offset: 0x000F1624
		public object Current
		{
			get
			{
				if (this._valid)
				{
					return this._list[this._index];
				}
				return null;
			}
		}

		// Token: 0x04000DF0 RID: 3568
		private readonly XPathNodeList _list;

		// Token: 0x04000DF1 RID: 3569
		private int _index;

		// Token: 0x04000DF2 RID: 3570
		private bool _valid;
	}
}
