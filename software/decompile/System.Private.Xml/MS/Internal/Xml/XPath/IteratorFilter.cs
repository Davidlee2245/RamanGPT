using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200002A RID: 42
	internal class IteratorFilter : XPathNodeIterator
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x000722F3 File Offset: 0x00070EF3
		internal IteratorFilter(XPathNodeIterator innerIterator, string name)
		{
			this._innerIterator = innerIterator;
			this._name = name;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00072309 File Offset: 0x00070F09
		private IteratorFilter(IteratorFilter it)
		{
			this._innerIterator = it._innerIterator.Clone();
			this._name = it._name;
			this._position = it._position;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0007233A File Offset: 0x00070F3A
		public override XPathNodeIterator Clone()
		{
			return new IteratorFilter(this);
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00072342 File Offset: 0x00070F42
		public override XPathNavigator Current
		{
			get
			{
				return this._innerIterator.Current;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0007234F File Offset: 0x00070F4F
		public override int CurrentPosition
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00072357 File Offset: 0x00070F57
		public override bool MoveNext()
		{
			while (this._innerIterator.MoveNext())
			{
				if (this._innerIterator.Current.LocalName == this._name)
				{
					this._position++;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000079 RID: 121
		private readonly XPathNodeIterator _innerIterator;

		// Token: 0x0400007A RID: 122
		private readonly string _name;

		// Token: 0x0400007B RID: 123
		private int _position;
	}
}
