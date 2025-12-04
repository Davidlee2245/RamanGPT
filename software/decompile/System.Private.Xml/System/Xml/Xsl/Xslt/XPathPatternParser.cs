using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200042D RID: 1069
	internal class XPathPatternParser
	{
		// Token: 0x06002BC0 RID: 11200 RVA: 0x00151154 File Offset: 0x0014FD54
		public QilNode Parse(XPathScanner scanner, XPathPatternParser.IPatternBuilder ptrnBuilder)
		{
			QilNode result = null;
			ptrnBuilder.StartBuild();
			try
			{
				this._scanner = scanner;
				this._ptrnBuilder = ptrnBuilder;
				result = this.ParsePattern();
				this._scanner.CheckToken(LexKind.Eof);
			}
			finally
			{
				result = ptrnBuilder.EndBuild(result);
			}
			return result;
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x001511A8 File Offset: 0x0014FDA8
		private QilNode ParsePattern()
		{
			QilNode qilNode = this.ParseLocationPathPattern();
			while (this._scanner.Kind == LexKind.Union)
			{
				this._scanner.NextLex();
				qilNode = this._ptrnBuilder.Operator(XPathOperator.Union, qilNode, this.ParseLocationPathPattern());
			}
			return qilNode;
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x001511F0 File Offset: 0x0014FDF0
		private QilNode ParseLocationPathPattern()
		{
			LexKind kind = this._scanner.Kind;
			if (kind != LexKind.SlashSlash)
			{
				if (kind != LexKind.Name)
				{
					if (kind == LexKind.Slash)
					{
						this._scanner.NextLex();
						QilNode qilNode = this._ptrnBuilder.Axis(XPathAxis.Root, XPathNodeType.All, null, null);
						if (XPathParser<QilNode>.IsStep(this._scanner.Kind))
						{
							qilNode = this._ptrnBuilder.JoinStep(qilNode, this.ParseRelativePathPattern());
						}
						return qilNode;
					}
				}
				else if (this._scanner.CanBeFunction && this._scanner.Prefix.Length == 0 && (this._scanner.Name == "id" || this._scanner.Name == "key"))
				{
					QilNode qilNode = this.ParseIdKeyPattern();
					LexKind kind2 = this._scanner.Kind;
					if (kind2 != LexKind.SlashSlash)
					{
						if (kind2 == LexKind.Slash)
						{
							this._scanner.NextLex();
							qilNode = this._ptrnBuilder.JoinStep(qilNode, this.ParseRelativePathPattern());
						}
					}
					else
					{
						this._scanner.NextLex();
						qilNode = this._ptrnBuilder.JoinStep(qilNode, this._ptrnBuilder.JoinStep(this._ptrnBuilder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), this.ParseRelativePathPattern()));
					}
					return qilNode;
				}
				return this.ParseRelativePathPattern();
			}
			this._scanner.NextLex();
			return this._ptrnBuilder.JoinStep(this._ptrnBuilder.Axis(XPathAxis.Root, XPathNodeType.All, null, null), this._ptrnBuilder.JoinStep(this._ptrnBuilder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), this.ParseRelativePathPattern()));
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x00151380 File Offset: 0x0014FF80
		private QilNode ParseIdKeyPattern()
		{
			List<QilNode> list = new List<QilNode>(2);
			if (this._scanner.Name == "id")
			{
				this._scanner.NextLex();
				this._scanner.PassToken(LexKind.LParens);
				this._scanner.CheckToken(LexKind.String);
				list.Add(this._ptrnBuilder.String(this._scanner.StringValue));
				this._scanner.NextLex();
				this._scanner.PassToken(LexKind.RParens);
				return this._ptrnBuilder.Function("", "id", list);
			}
			this._scanner.NextLex();
			this._scanner.PassToken(LexKind.LParens);
			this._scanner.CheckToken(LexKind.String);
			list.Add(this._ptrnBuilder.String(this._scanner.StringValue));
			this._scanner.NextLex();
			this._scanner.PassToken(LexKind.Comma);
			this._scanner.CheckToken(LexKind.String);
			list.Add(this._ptrnBuilder.String(this._scanner.StringValue));
			this._scanner.NextLex();
			this._scanner.PassToken(LexKind.RParens);
			return this._ptrnBuilder.Function("", "key", list);
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x001514CC File Offset: 0x001500CC
		private QilNode ParseRelativePathPattern()
		{
			int num = this._parseRelativePath + 1;
			this._parseRelativePath = num;
			if (num > 1024 && LocalAppContextSwitches.LimitXPathComplexity)
			{
				throw this._scanner.CreateException(SR.Xslt_InputTooComplex, Array.Empty<string>());
			}
			QilNode qilNode = this.ParseStepPattern();
			if (this._scanner.Kind == LexKind.Slash)
			{
				this._scanner.NextLex();
				qilNode = this._ptrnBuilder.JoinStep(qilNode, this.ParseRelativePathPattern());
			}
			else if (this._scanner.Kind == LexKind.SlashSlash)
			{
				this._scanner.NextLex();
				qilNode = this._ptrnBuilder.JoinStep(qilNode, this._ptrnBuilder.JoinStep(this._ptrnBuilder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), this.ParseRelativePathPattern()));
			}
			this._parseRelativePath--;
			return qilNode;
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x0015159C File Offset: 0x0015019C
		private QilNode ParseStepPattern()
		{
			LexKind kind = this._scanner.Kind;
			XPathAxis xpathAxis;
			if (kind <= LexKind.Name)
			{
				if (kind != LexKind.DotDot)
				{
					if (kind != LexKind.Axis)
					{
						if (kind != LexKind.Name)
						{
							goto IL_A6;
						}
						goto IL_A2;
					}
					else
					{
						xpathAxis = this._scanner.Axis;
						if (xpathAxis != XPathAxis.Child && xpathAxis != XPathAxis.Attribute)
						{
							throw this._scanner.CreateException(SR.XPath_InvalidAxisInPattern, Array.Empty<string>());
						}
						this._scanner.NextLex();
						this._scanner.NextLex();
						goto IL_CB;
					}
				}
			}
			else
			{
				if (kind == LexKind.Star)
				{
					goto IL_A2;
				}
				if (kind != LexKind.Dot)
				{
					if (kind != LexKind.At)
					{
						goto IL_A6;
					}
					xpathAxis = XPathAxis.Attribute;
					this._scanner.NextLex();
					goto IL_CB;
				}
			}
			throw this._scanner.CreateException(SR.XPath_InvalidAxisInPattern, Array.Empty<string>());
			IL_A2:
			xpathAxis = XPathAxis.Child;
			goto IL_CB;
			IL_A6:
			throw this._scanner.CreateException(SR.XPath_UnexpectedToken, new string[]
			{
				this._scanner.RawValue
			});
			IL_CB:
			XPathNodeType nodeType;
			string prefix;
			string name;
			XPathParser<QilNode>.InternalParseNodeTest(this._scanner, xpathAxis, out nodeType, out prefix, out name);
			QilNode qilNode = this._ptrnBuilder.Axis(xpathAxis, nodeType, prefix, name);
			XPathPatternBuilder xpathPatternBuilder = this._ptrnBuilder as XPathPatternBuilder;
			if (xpathPatternBuilder != null)
			{
				List<QilNode> list = new List<QilNode>();
				while (this._scanner.Kind == LexKind.LBracket)
				{
					list.Add(this.ParsePredicate(qilNode));
				}
				if (list.Count > 0)
				{
					qilNode = xpathPatternBuilder.BuildPredicates(qilNode, list);
				}
			}
			else
			{
				while (this._scanner.Kind == LexKind.LBracket)
				{
					qilNode = this._ptrnBuilder.Predicate(qilNode, this.ParsePredicate(qilNode), false);
				}
			}
			return qilNode;
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x0015170C File Offset: 0x0015030C
		private QilNode ParsePredicate(QilNode context)
		{
			this._scanner.NextLex();
			QilNode result = this._predicateParser.Parse(this._scanner, this._ptrnBuilder.GetPredicateBuilder(context), LexKind.RBracket);
			this._scanner.NextLex();
			return result;
		}

		// Token: 0x040018A1 RID: 6305
		private XPathScanner _scanner;

		// Token: 0x040018A2 RID: 6306
		private XPathPatternParser.IPatternBuilder _ptrnBuilder;

		// Token: 0x040018A3 RID: 6307
		private readonly XPathParser<QilNode> _predicateParser = new XPathParser<QilNode>();

		// Token: 0x040018A4 RID: 6308
		private int _parseRelativePath;

		// Token: 0x0200042E RID: 1070
		public interface IPatternBuilder : IXPathBuilder<QilNode>
		{
			// Token: 0x06002BC8 RID: 11208
			IXPathBuilder<QilNode> GetPredicateBuilder(QilNode context);
		}
	}
}
