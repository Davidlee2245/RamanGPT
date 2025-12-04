using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004E4 RID: 1252
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct FollowingSiblingMergeIterator
	{
		// Token: 0x060031B9 RID: 12729 RVA: 0x0016E528 File Offset: 0x0016D128
		public void Create(XmlNavigatorFilter filter)
		{
			this._wrapped.Create(filter);
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x0016E536 File Offset: 0x0016D136
		public IteratorResult MoveNext(XPathNavigator navigator)
		{
			return this._wrapped.MoveNext(navigator, false);
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x060031BB RID: 12731 RVA: 0x0016E545 File Offset: 0x0016D145
		public XPathNavigator Current
		{
			get
			{
				return this._wrapped.Current;
			}
		}

		// Token: 0x04001C38 RID: 7224
		private ContentMergeIterator _wrapped;
	}
}
