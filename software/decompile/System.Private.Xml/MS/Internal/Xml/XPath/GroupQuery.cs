using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000028 RID: 40
	internal sealed class GroupQuery : BaseAxisQuery
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00072168 File Offset: 0x00070D68
		public GroupQuery(Query qy) : base(qy)
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00072171 File Offset: 0x00070D71
		private GroupQuery(GroupQuery other) : base(other)
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0007217A File Offset: 0x00070D7A
		public override XPathNavigator Advance()
		{
			this.currentNode = this.qyInput.Advance();
			if (this.currentNode != null)
			{
				this.position++;
			}
			return this.currentNode;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000721A9 File Offset: 0x00070DA9
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			return this.qyInput.Evaluate(nodeIterator);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000721B7 File Offset: 0x00070DB7
		public override XPathNodeIterator Clone()
		{
			return new GroupQuery(this);
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000EA RID: 234 RVA: 0x000721BF File Offset: 0x00070DBF
		public override XPathResultType StaticType
		{
			get
			{
				return this.qyInput.StaticType;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override QueryProps Properties
		{
			get
			{
				return QueryProps.Position;
			}
		}
	}
}
