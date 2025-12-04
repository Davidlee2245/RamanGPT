using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000021 RID: 33
	internal sealed class FilterQuery : BaseAxisQuery
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00071971 File Offset: 0x00070571
		public FilterQuery(Query qyParent, Query cond, bool noPosition) : base(qyParent)
		{
			this._cond = cond;
			this._noPosition = noPosition;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00071988 File Offset: 0x00070588
		private FilterQuery(FilterQuery other) : base(other)
		{
			this._cond = Query.Clone(other._cond);
			this._noPosition = other._noPosition;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000719AE File Offset: 0x000705AE
		public override void Reset()
		{
			this._cond.Reset();
			base.Reset();
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000719C1 File Offset: 0x000705C1
		public Query Condition
		{
			get
			{
				return this._cond;
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000719CC File Offset: 0x000705CC
		public override void SetXsltContext(XsltContext input)
		{
			base.SetXsltContext(input);
			this._cond.SetXsltContext(input);
			if (this._cond.StaticType != XPathResultType.Number && this._cond.StaticType != XPathResultType.Any && this._noPosition)
			{
				ReversePositionQuery reversePositionQuery = this.qyInput as ReversePositionQuery;
				if (reversePositionQuery != null)
				{
					this.qyInput = reversePositionQuery.input;
				}
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00071A2C File Offset: 0x0007062C
		public override XPathNavigator Advance()
		{
			while ((this.currentNode = this.qyInput.Advance()) != null)
			{
				if (this.EvaluatePredicate())
				{
					this.position++;
					return this.currentNode;
				}
			}
			return null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00071A70 File Offset: 0x00070670
		internal bool EvaluatePredicate()
		{
			object obj = this._cond.Evaluate(this.qyInput);
			if (obj is XPathNodeIterator)
			{
				return this._cond.Advance() != null;
			}
			if (obj is string)
			{
				return ((string)obj).Length != 0;
			}
			if (obj is double)
			{
				return (double)obj == (double)this.qyInput.CurrentPosition;
			}
			return !(obj is bool) || (bool)obj;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00071AEC File Offset: 0x000706EC
		public override XPathNavigator MatchNode(XPathNavigator current)
		{
			if (current == null)
			{
				return null;
			}
			XPathNavigator xpathNavigator = this.qyInput.MatchNode(current);
			if (xpathNavigator != null)
			{
				switch (this._cond.StaticType)
				{
				case XPathResultType.Number:
				{
					OperandQuery operandQuery = this._cond as OperandQuery;
					if (operandQuery != null)
					{
						double num = (double)operandQuery.val;
						ChildrenQuery childrenQuery = this.qyInput as ChildrenQuery;
						if (childrenQuery != null)
						{
							XPathNavigator xpathNavigator2 = current.Clone();
							xpathNavigator2.MoveToParent();
							int num2 = 0;
							xpathNavigator2.MoveToFirstChild();
							for (;;)
							{
								if (childrenQuery.matches(xpathNavigator2))
								{
									num2++;
									if (current.IsSamePosition(xpathNavigator2))
									{
										break;
									}
								}
								if (!xpathNavigator2.MoveToNext())
								{
									goto Block_9;
								}
							}
							if (num != (double)num2)
							{
								return null;
							}
							return xpathNavigator;
							Block_9:
							return null;
						}
						AttributeQuery attributeQuery = this.qyInput as AttributeQuery;
						if (attributeQuery != null)
						{
							XPathNavigator xpathNavigator3 = current.Clone();
							xpathNavigator3.MoveToParent();
							int num3 = 0;
							xpathNavigator3.MoveToFirstAttribute();
							for (;;)
							{
								if (attributeQuery.matches(xpathNavigator3))
								{
									num3++;
									if (current.IsSamePosition(xpathNavigator3))
									{
										break;
									}
								}
								if (!xpathNavigator3.MoveToNextAttribute())
								{
									goto Block_14;
								}
							}
							if (num != (double)num3)
							{
								return null;
							}
							return xpathNavigator;
							Block_14:
							return null;
						}
					}
					break;
				}
				case XPathResultType.String:
					if (this._noPosition)
					{
						if (((string)this._cond.Evaluate(new XPathSingletonIterator(current, true))).Length == 0)
						{
							return null;
						}
						return xpathNavigator;
					}
					break;
				case XPathResultType.Boolean:
					if (this._noPosition)
					{
						if (!(bool)this._cond.Evaluate(new XPathSingletonIterator(current, true)))
						{
							return null;
						}
						return xpathNavigator;
					}
					break;
				case XPathResultType.NodeSet:
					this._cond.Evaluate(new XPathSingletonIterator(current, true));
					if (this._cond.Advance() == null)
					{
						return null;
					}
					return xpathNavigator;
				case (XPathResultType)4:
					return xpathNavigator;
				default:
					return null;
				}
				this.Evaluate(new XPathSingletonIterator(xpathNavigator, true));
				XPathNavigator xpathNavigator4;
				while ((xpathNavigator4 = this.Advance()) != null)
				{
					if (xpathNavigator4.IsSamePosition(current))
					{
						return xpathNavigator;
					}
				}
			}
			return null;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00071CB4 File Offset: 0x000708B4
		public override QueryProps Properties
		{
			get
			{
				return QueryProps.Position | (this.qyInput.Properties & (QueryProps)24);
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00071CC6 File Offset: 0x000708C6
		public override XPathNodeIterator Clone()
		{
			return new FilterQuery(this);
		}

		// Token: 0x0400004F RID: 79
		private readonly Query _cond;

		// Token: 0x04000050 RID: 80
		private readonly bool _noPosition;
	}
}
