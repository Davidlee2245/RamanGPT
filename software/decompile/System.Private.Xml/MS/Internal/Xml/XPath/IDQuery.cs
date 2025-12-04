using System;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000029 RID: 41
	internal sealed class IDQuery : CacheOutputQuery
	{
		// Token: 0x060000EC RID: 236 RVA: 0x000713AD File Offset: 0x0006FFAD
		public IDQuery(Query arg) : base(arg)
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000713B6 File Offset: 0x0006FFB6
		private IDQuery(IDQuery other) : base(other)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000721CC File Offset: 0x00070DCC
		public override object Evaluate(XPathNodeIterator context)
		{
			object obj = base.Evaluate(context);
			XPathNavigator contextNode = context.Current.Clone();
			switch (base.GetXPathType(obj))
			{
			case XPathResultType.Number:
				this.ProcessIds(contextNode, StringFunctions.toString((double)obj));
				break;
			case XPathResultType.String:
				this.ProcessIds(contextNode, (string)obj);
				break;
			case XPathResultType.Boolean:
				this.ProcessIds(contextNode, StringFunctions.toString((bool)obj));
				break;
			case XPathResultType.NodeSet:
			{
				XPathNavigator xpathNavigator;
				while ((xpathNavigator = this.input.Advance()) != null)
				{
					this.ProcessIds(contextNode, xpathNavigator.Value);
				}
				break;
			}
			case (XPathResultType)4:
				this.ProcessIds(contextNode, ((XPathNavigator)obj).Value);
				break;
			}
			return this;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0007227C File Offset: 0x00070E7C
		private void ProcessIds(XPathNavigator contextNode, string val)
		{
			string[] array = XmlConvert.SplitString(val);
			for (int i = 0; i < array.Length; i++)
			{
				if (contextNode.MoveToId(array[i]))
				{
					Query.Insert(this.outputBuffer, contextNode);
				}
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000722B8 File Offset: 0x00070EB8
		public override XPathNavigator MatchNode(XPathNavigator context)
		{
			this.Evaluate(new XPathSingletonIterator(context, true));
			XPathNavigator xpathNavigator;
			while ((xpathNavigator = this.Advance()) != null)
			{
				if (xpathNavigator.IsSamePosition(context))
				{
					return context;
				}
			}
			return null;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000722EB File Offset: 0x00070EEB
		public override XPathNodeIterator Clone()
		{
			return new IDQuery(this);
		}
	}
}
