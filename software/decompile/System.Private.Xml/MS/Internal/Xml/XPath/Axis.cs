using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200000B RID: 11
	internal class Axis : AstNode
	{
		// Token: 0x06000014 RID: 20 RVA: 0x000701E3 File Offset: 0x0006EDE3
		public Axis(Axis.AxisType axisType, AstNode input, string prefix, string name, XPathNodeType nodetype)
		{
			this._axisType = axisType;
			this._input = input;
			this._prefix = prefix;
			this._name = name;
			this._nodeType = nodetype;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0007021B File Offset: 0x0006EE1B
		public Axis(Axis.AxisType axisType, AstNode input) : this(axisType, input, string.Empty, string.Empty, XPathNodeType.All)
		{
			this.abbrAxis = true;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00070238 File Offset: 0x0006EE38
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0007023E File Offset: 0x0006EE3E
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00070246 File Offset: 0x0006EE46
		public AstNode Input
		{
			get
			{
				return this._input;
			}
			set
			{
				this._input = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0007024F File Offset: 0x0006EE4F
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00070257 File Offset: 0x0006EE57
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001C RID: 28 RVA: 0x0007025F File Offset: 0x0006EE5F
		public XPathNodeType NodeType
		{
			get
			{
				return this._nodeType;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00070267 File Offset: 0x0006EE67
		public Axis.AxisType TypeOfAxis
		{
			get
			{
				return this._axisType;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0007026F File Offset: 0x0006EE6F
		public bool AbbrAxis
		{
			get
			{
				return this.abbrAxis;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00070277 File Offset: 0x0006EE77
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0007027F File Offset: 0x0006EE7F
		public string Urn
		{
			get
			{
				return this._urn;
			}
			set
			{
				this._urn = value;
			}
		}

		// Token: 0x0400000F RID: 15
		private readonly Axis.AxisType _axisType;

		// Token: 0x04000010 RID: 16
		private AstNode _input;

		// Token: 0x04000011 RID: 17
		private readonly string _prefix;

		// Token: 0x04000012 RID: 18
		private readonly string _name;

		// Token: 0x04000013 RID: 19
		private readonly XPathNodeType _nodeType;

		// Token: 0x04000014 RID: 20
		protected bool abbrAxis;

		// Token: 0x04000015 RID: 21
		private string _urn = string.Empty;

		// Token: 0x0200000C RID: 12
		public enum AxisType
		{
			// Token: 0x04000017 RID: 23
			Ancestor,
			// Token: 0x04000018 RID: 24
			AncestorOrSelf,
			// Token: 0x04000019 RID: 25
			Attribute,
			// Token: 0x0400001A RID: 26
			Child,
			// Token: 0x0400001B RID: 27
			Descendant,
			// Token: 0x0400001C RID: 28
			DescendantOrSelf,
			// Token: 0x0400001D RID: 29
			Following,
			// Token: 0x0400001E RID: 30
			FollowingSibling,
			// Token: 0x0400001F RID: 31
			Namespace,
			// Token: 0x04000020 RID: 32
			Parent,
			// Token: 0x04000021 RID: 33
			Preceding,
			// Token: 0x04000022 RID: 34
			PrecedingSibling,
			// Token: 0x04000023 RID: 35
			Self,
			// Token: 0x04000024 RID: 36
			None
		}
	}
}
