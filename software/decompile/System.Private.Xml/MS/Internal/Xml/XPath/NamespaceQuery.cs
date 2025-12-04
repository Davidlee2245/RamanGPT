using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000031 RID: 49
	internal sealed class NamespaceQuery : BaseAxisQuery
	{
		// Token: 0x0600013C RID: 316 RVA: 0x000700D0 File Offset: 0x0006ECD0
		public NamespaceQuery(Query qyParent, string Name, string Prefix, XPathNodeType Type) : base(qyParent, Name, Prefix, Type)
		{
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00072FD3 File Offset: 0x00071BD3
		private NamespaceQuery(NamespaceQuery other) : base(other)
		{
			this._onNamespace = other._onNamespace;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00072FE8 File Offset: 0x00071BE8
		public override void Reset()
		{
			this._onNamespace = false;
			base.Reset();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00072FF8 File Offset: 0x00071BF8
		public override XPathNavigator Advance()
		{
			for (;;)
			{
				if (!this._onNamespace)
				{
					this.currentNode = this.qyInput.Advance();
					if (this.currentNode == null)
					{
						break;
					}
					this.position = 0;
					this.currentNode = this.currentNode.Clone();
					this._onNamespace = this.currentNode.MoveToFirstNamespace();
				}
				else
				{
					this._onNamespace = this.currentNode.MoveToNextNamespace();
				}
				if (this._onNamespace && this.matches(this.currentNode))
				{
					goto Block_3;
				}
			}
			return null;
			Block_3:
			this.position++;
			return this.currentNode;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0007308E File Offset: 0x00071C8E
		public override bool matches(XPathNavigator e)
		{
			return e.Value.Length != 0 && (!base.NameTest || base.Name.Equals(e.LocalName));
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000730BA File Offset: 0x00071CBA
		public override XPathNodeIterator Clone()
		{
			return new NamespaceQuery(this);
		}

		// Token: 0x0400008B RID: 139
		private bool _onNamespace;
	}
}
