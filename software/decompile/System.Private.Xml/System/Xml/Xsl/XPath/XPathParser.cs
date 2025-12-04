using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004C4 RID: 1220
	internal class XPathParser<Node>
	{
		// Token: 0x06003102 RID: 12546 RVA: 0x0016B360 File Offset: 0x00169F60
		public Node Parse(XPathScanner scanner, IXPathBuilder<Node> builder, LexKind endLex)
		{
			Node result = default(Node);
			this._scanner = scanner;
			this._builder = builder;
			this._posInfo.Clear();
			try
			{
				builder.StartBuild();
				result = this.ParseExpr();
				scanner.CheckToken(endLex);
			}
			catch (XPathCompileException ex)
			{
				if (ex.queryString == null)
				{
					ex.queryString = scanner.Source;
					this.PopPosInfo(out ex.startChar, out ex.endChar);
				}
				throw;
			}
			finally
			{
				result = builder.EndBuild(result);
			}
			return result;
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x0016B3F4 File Offset: 0x00169FF4
		internal static bool IsStep(LexKind lexKind)
		{
			return lexKind == LexKind.Dot || lexKind == LexKind.DotDot || lexKind == LexKind.At || lexKind == LexKind.Axis || lexKind == LexKind.Star || lexKind == LexKind.Name;
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x0016B418 File Offset: 0x0016A018
		private Node ParseLocationPath()
		{
			if (this._scanner.Kind == LexKind.Slash)
			{
				this._scanner.NextLex();
				Node node = this._builder.Axis(XPathAxis.Root, XPathNodeType.All, null, null);
				if (XPathParser<Node>.IsStep(this._scanner.Kind))
				{
					node = this._builder.JoinStep(node, this.ParseRelativeLocationPath());
				}
				return node;
			}
			if (this._scanner.Kind == LexKind.SlashSlash)
			{
				this._scanner.NextLex();
				return this._builder.JoinStep(this._builder.Axis(XPathAxis.Root, XPathNodeType.All, null, null), this._builder.JoinStep(this._builder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), this.ParseRelativeLocationPath()));
			}
			return this.ParseRelativeLocationPath();
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x0016B4D8 File Offset: 0x0016A0D8
		private Node ParseRelativeLocationPath()
		{
			int num = this._parseRelativePath + 1;
			this._parseRelativePath = num;
			if (num > 1024 && LocalAppContextSwitches.LimitXPathComplexity)
			{
				throw this._scanner.CreateException(SR.Xslt_InputTooComplex, Array.Empty<string>());
			}
			Node node = this.ParseStep();
			if (this._scanner.Kind == LexKind.Slash)
			{
				this._scanner.NextLex();
				node = this._builder.JoinStep(node, this.ParseRelativeLocationPath());
			}
			else if (this._scanner.Kind == LexKind.SlashSlash)
			{
				this._scanner.NextLex();
				node = this._builder.JoinStep(node, this._builder.JoinStep(this._builder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), this.ParseRelativeLocationPath()));
			}
			this._parseRelativePath--;
			return node;
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x0016B5A8 File Offset: 0x0016A1A8
		private Node ParseStep()
		{
			Node node;
			if (LexKind.Dot == this._scanner.Kind)
			{
				this._scanner.NextLex();
				node = this._builder.Axis(XPathAxis.Self, XPathNodeType.All, null, null);
				if (LexKind.LBracket == this._scanner.Kind)
				{
					throw this._scanner.CreateException(SR.XPath_PredicateAfterDot, Array.Empty<string>());
				}
			}
			else if (LexKind.DotDot == this._scanner.Kind)
			{
				this._scanner.NextLex();
				node = this._builder.Axis(XPathAxis.Parent, XPathNodeType.All, null, null);
				if (LexKind.LBracket == this._scanner.Kind)
				{
					throw this._scanner.CreateException(SR.XPath_PredicateAfterDotDot, Array.Empty<string>());
				}
			}
			else
			{
				LexKind kind = this._scanner.Kind;
				XPathAxis axis;
				if (kind <= LexKind.Name)
				{
					if (kind == LexKind.Axis)
					{
						axis = this._scanner.Axis;
						this._scanner.NextLex();
						this._scanner.NextLex();
						goto IL_12D;
					}
					if (kind != LexKind.Name)
					{
						goto IL_108;
					}
				}
				else if (kind != LexKind.Star)
				{
					if (kind != LexKind.At)
					{
						goto IL_108;
					}
					axis = XPathAxis.Attribute;
					this._scanner.NextLex();
					goto IL_12D;
				}
				axis = XPathAxis.Child;
				goto IL_12D;
				IL_108:
				throw this._scanner.CreateException(SR.XPath_UnexpectedToken, new string[]
				{
					this._scanner.RawValue
				});
				IL_12D:
				node = this.ParseNodeTest(axis);
				while (LexKind.LBracket == this._scanner.Kind)
				{
					node = this._builder.Predicate(node, this.ParsePredicate(), XPathParser<Node>.IsReverseAxis(axis));
				}
			}
			return node;
		}

		// Token: 0x06003107 RID: 12551 RVA: 0x0016B715 File Offset: 0x0016A315
		private static bool IsReverseAxis(XPathAxis axis)
		{
			return axis == XPathAxis.Ancestor || axis == XPathAxis.Preceding || axis == XPathAxis.AncestorOrSelf || axis == XPathAxis.PrecedingSibling;
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x0016B72C File Offset: 0x0016A32C
		private Node ParseNodeTest(XPathAxis axis)
		{
			int lexStart = this._scanner.LexStart;
			XPathNodeType nodeType;
			string prefix;
			string name;
			XPathParser<Node>.InternalParseNodeTest(this._scanner, axis, out nodeType, out prefix, out name);
			this.PushPosInfo(lexStart, this._scanner.PrevLexEnd);
			Node result = this._builder.Axis(axis, nodeType, prefix, name);
			this.PopPosInfo();
			return result;
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x0016B784 File Offset: 0x0016A384
		private static bool IsNodeType(XPathScanner scanner)
		{
			return scanner.Prefix.Length == 0 && (scanner.Name == "node" || scanner.Name == "text" || scanner.Name == "processing-instruction" || scanner.Name == "comment");
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x0016B7E8 File Offset: 0x0016A3E8
		private static XPathNodeType PrincipalNodeType(XPathAxis axis)
		{
			if (axis == XPathAxis.Attribute)
			{
				return XPathNodeType.Attribute;
			}
			if (axis != XPathAxis.Namespace)
			{
				return XPathNodeType.Element;
			}
			return XPathNodeType.Namespace;
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x0016B7F8 File Offset: 0x0016A3F8
		internal static void InternalParseNodeTest(XPathScanner scanner, XPathAxis axis, out XPathNodeType nodeType, out string nodePrefix, out string nodeName)
		{
			LexKind kind = scanner.Kind;
			if (kind != LexKind.Name)
			{
				if (kind != LexKind.Star)
				{
					throw scanner.CreateException(SR.XPath_NodeTestExpected, new string[]
					{
						scanner.RawValue
					});
				}
				nodePrefix = null;
				nodeName = null;
				nodeType = XPathParser<Node>.PrincipalNodeType(axis);
				scanner.NextLex();
				return;
			}
			else
			{
				if (scanner.CanBeFunction && XPathParser<Node>.IsNodeType(scanner))
				{
					nodePrefix = null;
					nodeName = null;
					string name = scanner.Name;
					if (!(name == "comment"))
					{
						if (!(name == "text"))
						{
							if (!(name == "node"))
							{
								nodeType = XPathNodeType.ProcessingInstruction;
							}
							else
							{
								nodeType = XPathNodeType.All;
							}
						}
						else
						{
							nodeType = XPathNodeType.Text;
						}
					}
					else
					{
						nodeType = XPathNodeType.Comment;
					}
					scanner.NextLex();
					scanner.PassToken(LexKind.LParens);
					if (nodeType == XPathNodeType.ProcessingInstruction && scanner.Kind != LexKind.RParens)
					{
						scanner.CheckToken(LexKind.String);
						nodePrefix = string.Empty;
						nodeName = scanner.StringValue;
						scanner.NextLex();
					}
					scanner.PassToken(LexKind.RParens);
					return;
				}
				nodePrefix = scanner.Prefix;
				nodeName = scanner.Name;
				nodeType = XPathParser<Node>.PrincipalNodeType(axis);
				scanner.NextLex();
				if (nodeName == "*")
				{
					nodeName = null;
					return;
				}
				return;
			}
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x0016B928 File Offset: 0x0016A528
		private Node ParsePredicate()
		{
			this._scanner.PassToken(LexKind.LBracket);
			Node result = this.ParseExpr();
			this._scanner.PassToken(LexKind.RBracket);
			return result;
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x0016B957 File Offset: 0x0016A557
		private Node ParseExpr()
		{
			return this.ParseSubExpr(0);
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x0016B960 File Offset: 0x0016A560
		private Node ParseSubExpr(int callerPrec)
		{
			int num = this._parseSubExprDepth + 1;
			this._parseSubExprDepth = num;
			if (num > 1024 && LocalAppContextSwitches.LimitXPathComplexity)
			{
				throw this._scanner.CreateException(SR.Xslt_InputTooComplex, Array.Empty<string>());
			}
			Node node;
			if (this._scanner.Kind == LexKind.Minus)
			{
				XPathOperator xpathOperator = XPathOperator.UnaryMinus;
				int callerPrec2 = XPathParser<Node>.s_XPathOperatorPrecedence[(int)xpathOperator];
				this._scanner.NextLex();
				node = this._builder.Operator(xpathOperator, this.ParseSubExpr(callerPrec2), default(Node));
			}
			else
			{
				node = this.ParseUnionExpr();
			}
			for (;;)
			{
				XPathOperator xpathOperator = (XPathOperator)((this._scanner.Kind <= LexKind.Union) ? this._scanner.Kind : LexKind.Unknown);
				int num2 = XPathParser<Node>.s_XPathOperatorPrecedence[(int)xpathOperator];
				if (num2 <= callerPrec)
				{
					break;
				}
				this._scanner.NextLex();
				node = this._builder.Operator(xpathOperator, node, this.ParseSubExpr(num2));
			}
			this._parseSubExprDepth--;
			return node;
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x0016BA4C File Offset: 0x0016A64C
		private Node ParseUnionExpr()
		{
			int lexStart = this._scanner.LexStart;
			Node node = this.ParsePathExpr();
			if (this._scanner.Kind == LexKind.Union)
			{
				this.PushPosInfo(lexStart, this._scanner.PrevLexEnd);
				node = this._builder.Operator(XPathOperator.Union, default(Node), node);
				this.PopPosInfo();
				while (this._scanner.Kind == LexKind.Union)
				{
					this._scanner.NextLex();
					lexStart = this._scanner.LexStart;
					Node right = this.ParsePathExpr();
					this.PushPosInfo(lexStart, this._scanner.PrevLexEnd);
					node = this._builder.Operator(XPathOperator.Union, node, right);
					this.PopPosInfo();
				}
			}
			return node;
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x0016BB08 File Offset: 0x0016A708
		private Node ParsePathExpr()
		{
			if (this.IsPrimaryExpr())
			{
				int lexStart = this._scanner.LexStart;
				Node node = this.ParseFilterExpr();
				int prevLexEnd = this._scanner.PrevLexEnd;
				if (this._scanner.Kind == LexKind.Slash)
				{
					this._scanner.NextLex();
					this.PushPosInfo(lexStart, prevLexEnd);
					node = this._builder.JoinStep(node, this.ParseRelativeLocationPath());
					this.PopPosInfo();
				}
				else if (this._scanner.Kind == LexKind.SlashSlash)
				{
					this._scanner.NextLex();
					this.PushPosInfo(lexStart, prevLexEnd);
					node = this._builder.JoinStep(node, this._builder.JoinStep(this._builder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), this.ParseRelativeLocationPath()));
					this.PopPosInfo();
				}
				return node;
			}
			return this.ParseLocationPath();
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x0016BBDC File Offset: 0x0016A7DC
		private Node ParseFilterExpr()
		{
			int lexStart = this._scanner.LexStart;
			Node node = this.ParsePrimaryExpr();
			int prevLexEnd = this._scanner.PrevLexEnd;
			while (this._scanner.Kind == LexKind.LBracket)
			{
				this.PushPosInfo(lexStart, prevLexEnd);
				node = this._builder.Predicate(node, this.ParsePredicate(), false);
				this.PopPosInfo();
			}
			return node;
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x0016BC3C File Offset: 0x0016A83C
		private bool IsPrimaryExpr()
		{
			return this._scanner.Kind == LexKind.String || this._scanner.Kind == LexKind.Number || this._scanner.Kind == LexKind.Dollar || this._scanner.Kind == LexKind.LParens || (this._scanner.Kind == LexKind.Name && this._scanner.CanBeFunction && !XPathParser<Node>.IsNodeType(this._scanner));
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x0016BCB4 File Offset: 0x0016A8B4
		private Node ParsePrimaryExpr()
		{
			LexKind kind = this._scanner.Kind;
			Node result;
			if (kind <= LexKind.String)
			{
				if (kind == LexKind.Number)
				{
					result = this._builder.Number(XPathConvert.StringToDouble(this._scanner.RawValue));
					this._scanner.NextLex();
					return result;
				}
				if (kind == LexKind.String)
				{
					result = this._builder.String(this._scanner.StringValue);
					this._scanner.NextLex();
					return result;
				}
			}
			else
			{
				if (kind == LexKind.Dollar)
				{
					int lexStart = this._scanner.LexStart;
					this._scanner.NextLex();
					this._scanner.CheckToken(LexKind.Name);
					this.PushPosInfo(lexStart, this._scanner.LexStart + this._scanner.LexSize);
					result = this._builder.Variable(this._scanner.Prefix, this._scanner.Name);
					this.PopPosInfo();
					this._scanner.NextLex();
					return result;
				}
				if (kind == LexKind.LParens)
				{
					this._scanner.NextLex();
					result = this.ParseExpr();
					this._scanner.PassToken(LexKind.RParens);
					return result;
				}
			}
			result = this.ParseFunctionCall();
			return result;
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x0016BDE8 File Offset: 0x0016A9E8
		private Node ParseFunctionCall()
		{
			List<Node> list = new List<Node>();
			string name = this._scanner.Name;
			string prefix = this._scanner.Prefix;
			int lexStart = this._scanner.LexStart;
			this._scanner.PassToken(LexKind.Name);
			this._scanner.PassToken(LexKind.LParens);
			if (this._scanner.Kind != LexKind.RParens)
			{
				for (;;)
				{
					list.Add(this.ParseExpr());
					if (this._scanner.Kind != LexKind.Comma)
					{
						break;
					}
					this._scanner.NextLex();
				}
				this._scanner.CheckToken(LexKind.RParens);
			}
			this._scanner.NextLex();
			this.PushPosInfo(lexStart, this._scanner.PrevLexEnd);
			Node result = this._builder.Function(prefix, name, list);
			this.PopPosInfo();
			return result;
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x0016BEB4 File Offset: 0x0016AAB4
		private void PushPosInfo(int startChar, int endChar)
		{
			this._posInfo.Push(startChar);
			this._posInfo.Push(endChar);
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x0016BECE File Offset: 0x0016AACE
		private void PopPosInfo()
		{
			this._posInfo.Pop();
			this._posInfo.Pop();
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x0016BEE8 File Offset: 0x0016AAE8
		private void PopPosInfo(out int startChar, out int endChar)
		{
			endChar = this._posInfo.Pop();
			startChar = this._posInfo.Pop();
		}

		// Token: 0x04001B82 RID: 7042
		private XPathScanner _scanner;

		// Token: 0x04001B83 RID: 7043
		private IXPathBuilder<Node> _builder;

		// Token: 0x04001B84 RID: 7044
		private readonly Stack<int> _posInfo = new Stack<int>();

		// Token: 0x04001B85 RID: 7045
		private int _parseRelativePath;

		// Token: 0x04001B86 RID: 7046
		private int _parseSubExprDepth;

		// Token: 0x04001B87 RID: 7047
		private static readonly int[] s_XPathOperatorPrecedence = new int[]
		{
			0,
			1,
			2,
			3,
			3,
			4,
			4,
			4,
			4,
			5,
			5,
			6,
			6,
			6,
			7,
			8
		};
	}
}
