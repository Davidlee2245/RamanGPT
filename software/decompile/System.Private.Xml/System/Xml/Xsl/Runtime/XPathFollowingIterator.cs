using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004EE RID: 1262
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct XPathFollowingIterator
	{
		// Token: 0x060031D8 RID: 12760 RVA: 0x0016EAFF File Offset: 0x0016D6FF
		public void Create(XPathNavigator input, XmlNavigatorFilter filter)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, input);
			this._filter = filter;
			this._needFirst = true;
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x0016EB21 File Offset: 0x0016D721
		public bool MoveNext()
		{
			if (!this._needFirst)
			{
				return this._filter.MoveToFollowing(this._navCurrent, null);
			}
			if (!XPathFollowingIterator.MoveFirst(this._filter, this._navCurrent))
			{
				return false;
			}
			this._needFirst = false;
			return true;
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x060031DA RID: 12762 RVA: 0x0016EB5B File Offset: 0x0016D75B
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x0016EB64 File Offset: 0x0016D764
		internal static bool MoveFirst(XmlNavigatorFilter filter, XPathNavigator nav)
		{
			if (nav.NodeType == XPathNodeType.Attribute || nav.NodeType == XPathNodeType.Namespace)
			{
				if (!nav.MoveToParent())
				{
					return false;
				}
				if (!filter.MoveToFollowing(nav, null))
				{
					return false;
				}
			}
			else
			{
				if (!nav.MoveToNonDescendant())
				{
					return false;
				}
				if (filter.IsFiltered(nav) && !filter.MoveToFollowing(nav, null))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001C5C RID: 7260
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C5D RID: 7261
		private XPathNavigator _navCurrent;

		// Token: 0x04001C5E RID: 7262
		private bool _needFirst;
	}
}
