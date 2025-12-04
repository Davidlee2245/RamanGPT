using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200000D RID: 13
	internal abstract class BaseAxisQuery : Query
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00070288 File Offset: 0x0006EE88
		protected BaseAxisQuery(Query qyInput)
		{
			this._name = string.Empty;
			this._prefix = string.Empty;
			this._nsUri = string.Empty;
			this.qyInput = qyInput;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000702B8 File Offset: 0x0006EEB8
		protected BaseAxisQuery(Query qyInput, string name, string prefix, XPathNodeType typeTest)
		{
			this.qyInput = qyInput;
			this._name = name;
			this._prefix = prefix;
			this._typeTest = typeTest;
			this._nameTest = (prefix.Length != 0 || name.Length != 0);
			this._nsUri = string.Empty;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00070310 File Offset: 0x0006EF10
		protected BaseAxisQuery(BaseAxisQuery other) : base(other)
		{
			this.qyInput = Query.Clone(other.qyInput);
			this._name = other._name;
			this._prefix = other._prefix;
			this._nsUri = other._nsUri;
			this._typeTest = other._typeTest;
			this._nameTest = other._nameTest;
			this.position = other.position;
			this.currentNode = other.currentNode;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00070389 File Offset: 0x0006EF89
		public override void Reset()
		{
			this.position = 0;
			this.currentNode = null;
			this.qyInput.Reset();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000703A4 File Offset: 0x0006EFA4
		public override void SetXsltContext(XsltContext context)
		{
			this._nsUri = context.LookupNamespace(this._prefix);
			this.qyInput.SetXsltContext(context);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000703C4 File Offset: 0x0006EFC4
		protected string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000703CC File Offset: 0x0006EFCC
		protected string Namespace
		{
			get
			{
				return this._nsUri;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000703D4 File Offset: 0x0006EFD4
		protected bool NameTest
		{
			get
			{
				return this._nameTest;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000703DC File Offset: 0x0006EFDC
		protected XPathNodeType TypeTest
		{
			get
			{
				return this._typeTest;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000703E4 File Offset: 0x0006EFE4
		public override int CurrentPosition
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000703EC File Offset: 0x0006EFEC
		public override XPathNavigator Current
		{
			get
			{
				return this.currentNode;
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000703F4 File Offset: 0x0006EFF4
		public virtual bool matches(XPathNavigator e)
		{
			if (this.TypeTest == e.NodeType || this.TypeTest == XPathNodeType.All || (this.TypeTest == XPathNodeType.Text && (e.NodeType == XPathNodeType.Whitespace || e.NodeType == XPathNodeType.SignificantWhitespace)))
			{
				if (!this.NameTest)
				{
					return true;
				}
				if ((this._name.Equals(e.LocalName) || this._name.Length == 0) && this._nsUri.Equals(e.NamespaceURI))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00070474 File Offset: 0x0006F074
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			base.ResetCount();
			this.Reset();
			this.qyInput.Evaluate(nodeIterator);
			return this;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00070490 File Offset: 0x0006F090
		public override double XsltDefaultPriority
		{
			get
			{
				if (this.qyInput.GetType() != typeof(ContextQuery))
				{
					return 0.5;
				}
				if (this._name.Length != 0)
				{
					return 0.0;
				}
				if (this._prefix.Length != 0)
				{
					return -0.25;
				}
				return -0.5;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002F RID: 47 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x04000025 RID: 37
		internal Query qyInput;

		// Token: 0x04000026 RID: 38
		private readonly bool _nameTest;

		// Token: 0x04000027 RID: 39
		private readonly string _name;

		// Token: 0x04000028 RID: 40
		private readonly string _prefix;

		// Token: 0x04000029 RID: 41
		private string _nsUri;

		// Token: 0x0400002A RID: 42
		private readonly XPathNodeType _typeTest;

		// Token: 0x0400002B RID: 43
		protected XPathNavigator currentNode;

		// Token: 0x0400002C RID: 44
		protected int position;
	}
}
