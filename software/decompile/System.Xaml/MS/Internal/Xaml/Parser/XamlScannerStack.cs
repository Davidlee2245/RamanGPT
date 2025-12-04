using System;
using System.Collections.Generic;
using System.Xaml;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000D5 RID: 213
	internal class XamlScannerStack
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x0003A18F File Offset: 0x00038F8F
		public XamlScannerStack()
		{
			this._stack = new Stack<XamlScannerFrame>();
			this._stack.Push(new XamlScannerFrame(null, null));
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0003A1B4 File Offset: 0x00038FB4
		public void Push(XamlType type, string ns)
		{
			bool currentXmlSpacePreserve = this.CurrentXmlSpacePreserve;
			this._stack.Push(new XamlScannerFrame(type, ns));
			this.CurrentXmlSpacePreserve = currentXmlSpacePreserve;
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0003A1E1 File Offset: 0x00038FE1
		public void Pop()
		{
			this._stack.Pop();
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0003A1EF File Offset: 0x00038FEF
		public int Depth
		{
			get
			{
				return this._stack.Count - 1;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x0003A1FE File Offset: 0x00038FFE
		public XamlType CurrentType
		{
			get
			{
				if (this._stack.Count != 0)
				{
					return this._stack.Peek().XamlType;
				}
				return null;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0003A21F File Offset: 0x0003901F
		public string CurrentTypeNamespace
		{
			get
			{
				if (this._stack.Count != 0)
				{
					return this._stack.Peek().TypeNamespace;
				}
				return null;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x0003A240 File Offset: 0x00039040
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x0003A261 File Offset: 0x00039061
		public XamlMember CurrentProperty
		{
			get
			{
				if (this._stack.Count != 0)
				{
					return this._stack.Peek().XamlProperty;
				}
				return null;
			}
			set
			{
				this._stack.Peek().XamlProperty = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x0003A274 File Offset: 0x00039074
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x0003A295 File Offset: 0x00039095
		public bool CurrentXmlSpacePreserve
		{
			get
			{
				return this._stack.Count != 0 && this._stack.Peek().XmlSpacePreserve;
			}
			set
			{
				this._stack.Peek().XmlSpacePreserve = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x0003A2A8 File Offset: 0x000390A8
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x0003A2C9 File Offset: 0x000390C9
		public bool CurrentlyInContent
		{
			get
			{
				return this._stack.Count != 0 && this._stack.Peek().InContent;
			}
			set
			{
				this._stack.Peek().InContent = value;
			}
		}

		// Token: 0x0400048E RID: 1166
		private Stack<XamlScannerFrame> _stack;
	}
}
