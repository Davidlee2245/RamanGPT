using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004F3 RID: 1267
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct XPathPrecedingDocOrderIterator
	{
		// Token: 0x060031E7 RID: 12775 RVA: 0x0016EE36 File Offset: 0x0016DA36
		public void Create(XPathNavigator input, XmlNavigatorFilter filter)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, input);
			this._filter = filter;
			this.PushAncestors();
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x0016EE58 File Offset: 0x0016DA58
		public bool MoveNext()
		{
			if (!this._navStack.IsEmpty)
			{
				while (!this._filter.MoveToFollowing(this._navCurrent, this._navStack.Peek()))
				{
					this._navCurrent.MoveTo(this._navStack.Pop());
					if (this._navStack.IsEmpty)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x0016EEB7 File Offset: 0x0016DAB7
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x0016EEBF File Offset: 0x0016DABF
		private void PushAncestors()
		{
			this._navStack.Reset();
			do
			{
				this._navStack.Push(this._navCurrent.Clone());
			}
			while (this._navCurrent.MoveToParent());
			this._navStack.Pop();
		}

		// Token: 0x04001C6D RID: 7277
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C6E RID: 7278
		private XPathNavigator _navCurrent;

		// Token: 0x04001C6F RID: 7279
		private XmlNavigatorStack _navStack;
	}
}
