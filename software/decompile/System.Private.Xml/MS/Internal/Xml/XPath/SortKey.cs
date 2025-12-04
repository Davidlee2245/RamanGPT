using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000044 RID: 68
	internal sealed class SortKey
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x0007496A File Offset: 0x0007356A
		public SortKey(int numKeys, int originalPosition, XPathNavigator node)
		{
			this._numKeys = numKeys;
			this._keys = new object[numKeys];
			this._originalPosition = originalPosition;
			this._node = node;
		}

		// Token: 0x17000068 RID: 104
		public object this[int index]
		{
			get
			{
				return this._keys[index];
			}
			set
			{
				this._keys[index] = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x000749A8 File Offset: 0x000735A8
		public int NumKeys
		{
			get
			{
				return this._numKeys;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x000749B0 File Offset: 0x000735B0
		public int OriginalPosition
		{
			get
			{
				return this._originalPosition;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001BA RID: 442 RVA: 0x000749B8 File Offset: 0x000735B8
		public XPathNavigator Node
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x040000C8 RID: 200
		private readonly int _numKeys;

		// Token: 0x040000C9 RID: 201
		private readonly object[] _keys;

		// Token: 0x040000CA RID: 202
		private readonly int _originalPosition;

		// Token: 0x040000CB RID: 203
		private readonly XPathNavigator _node;
	}
}
