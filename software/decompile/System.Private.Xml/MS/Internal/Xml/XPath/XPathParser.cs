using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000052 RID: 82
	internal class XPathParser
	{
		// Token: 0x06000221 RID: 545 RVA: 0x00075BB7 File Offset: 0x000747B7
		private XPathParser(XPathScanner scanner)
		{
			this._scanner = scanner;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00075BC8 File Offset: 0x000747C8
		public static AstNode ParseXPathExpression(string xpathExpression)
		{
			XPathScanner xpathScanner = new XPathScanner(xpathExpression);
			XPathParser xpathParser = new XPathParser(xpathScanner);
			AstNode result = xpathParser.ParseExpression(null);
			if (xpathScanner.Kind != XPathScanner.LexKind.Eof)
			{
				throw XPathException.Create(SR.Xp_InvalidToken, xpathScanner.SourceText);
			}
			return result;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00075C08 File Offset: 0x00074808
		public static AstNode ParseXPathPattern(string xpathPattern)
		{
			XPathScanner xpathScanner = new XPathScanner(xpathPattern);
			XPathParser xpathParser = new XPathParser(xpathScanner);
			AstNode result = xpathParser.ParsePattern();
			if (xpathScanner.Kind != XPathScanner.LexKind.Eof)
			{
				throw XPathException.Create(SR.Xp_InvalidToken, xpathScanner.SourceText);
			}
			return result;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00075C48 File Offset: 0x00074848
		private AstNode ParseExpression(AstNode qyInput)
		{
			int num = this._parseDepth + 1;
			this._parseDepth = num;
			if (num > 200)
			{
				throw XPathException.Create(SR.Xp_QueryTooComplex);
			}
			AstNode result = this.ParseOrExpr(qyInput);
			this._parseDepth--;
			return result;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00075C90 File Offset: 0x00074890
		private AstNode ParseOrExpr(AstNode qyInput)
		{
			AstNode astNode = this.ParseAndExpr(qyInput);
			while (this.TestOp("or"))
			{
				this.NextLex();
				astNode = new Operator(Operator.Op.OR, astNode, this.ParseAndExpr(qyInput));
			}
			return astNode;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00075CCC File Offset: 0x000748CC
		private AstNode ParseAndExpr(AstNode qyInput)
		{
			AstNode astNode = this.ParseEqualityExpr(qyInput);
			while (this.TestOp("and"))
			{
				this.NextLex();
				astNode = new Operator(Operator.Op.AND, astNode, this.ParseEqualityExpr(qyInput));
			}
			return astNode;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00075D08 File Offset: 0x00074908
		private AstNode ParseEqualityExpr(AstNode qyInput)
		{
			AstNode astNode = this.ParseRelationalExpr(qyInput);
			for (;;)
			{
				Operator.Op op = (this._scanner.Kind == XPathScanner.LexKind.Eq) ? Operator.Op.EQ : ((this._scanner.Kind == XPathScanner.LexKind.Ne) ? Operator.Op.NE : Operator.Op.INVALID);
				if (op == Operator.Op.INVALID)
				{
					break;
				}
				this.NextLex();
				astNode = new Operator(op, astNode, this.ParseRelationalExpr(qyInput));
			}
			return astNode;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00075D60 File Offset: 0x00074960
		private AstNode ParseRelationalExpr(AstNode qyInput)
		{
			AstNode astNode = this.ParseAdditiveExpr(qyInput);
			for (;;)
			{
				Operator.Op op = (this._scanner.Kind == XPathScanner.LexKind.Lt) ? Operator.Op.LT : ((this._scanner.Kind == XPathScanner.LexKind.Le) ? Operator.Op.LE : ((this._scanner.Kind == XPathScanner.LexKind.Gt) ? Operator.Op.GT : ((this._scanner.Kind == XPathScanner.LexKind.Ge) ? Operator.Op.GE : Operator.Op.INVALID)));
				if (op == Operator.Op.INVALID)
				{
					break;
				}
				this.NextLex();
				astNode = new Operator(op, astNode, this.ParseAdditiveExpr(qyInput));
			}
			return astNode;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00075DDC File Offset: 0x000749DC
		private AstNode ParseAdditiveExpr(AstNode qyInput)
		{
			AstNode astNode = this.ParseMultiplicativeExpr(qyInput);
			for (;;)
			{
				Operator.Op op = (this._scanner.Kind == XPathScanner.LexKind.Plus) ? Operator.Op.PLUS : ((this._scanner.Kind == XPathScanner.LexKind.Minus) ? Operator.Op.MINUS : Operator.Op.INVALID);
				if (op == Operator.Op.INVALID)
				{
					break;
				}
				this.NextLex();
				astNode = new Operator(op, astNode, this.ParseMultiplicativeExpr(qyInput));
			}
			return astNode;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00075E34 File Offset: 0x00074A34
		private AstNode ParseMultiplicativeExpr(AstNode qyInput)
		{
			AstNode astNode = this.ParseUnaryExpr(qyInput);
			for (;;)
			{
				Operator.Op op = (this._scanner.Kind == XPathScanner.LexKind.Star) ? Operator.Op.MUL : (this.TestOp("div") ? Operator.Op.DIV : (this.TestOp("mod") ? Operator.Op.MOD : Operator.Op.INVALID));
				if (op == Operator.Op.INVALID)
				{
					break;
				}
				this.NextLex();
				astNode = new Operator(op, astNode, this.ParseUnaryExpr(qyInput));
			}
			return astNode;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00075E9C File Offset: 0x00074A9C
		private AstNode ParseUnaryExpr(AstNode qyInput)
		{
			bool flag = false;
			while (this._scanner.Kind == XPathScanner.LexKind.Minus)
			{
				this.NextLex();
				flag = !flag;
			}
			if (flag)
			{
				return new Operator(Operator.Op.MUL, this.ParseUnionExpr(qyInput), new Operand(-1.0));
			}
			return this.ParseUnionExpr(qyInput);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00075EF0 File Offset: 0x00074AF0
		private AstNode ParseUnionExpr(AstNode qyInput)
		{
			AstNode astNode = this.ParsePathExpr(qyInput);
			while (this._scanner.Kind == XPathScanner.LexKind.Union)
			{
				this.NextLex();
				AstNode astNode2 = this.ParsePathExpr(qyInput);
				this.CheckNodeSet(astNode.ReturnType);
				this.CheckNodeSet(astNode2.ReturnType);
				astNode = new Operator(Operator.Op.UNION, astNode, astNode2);
			}
			return astNode;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00075F48 File Offset: 0x00074B48
		private static bool IsNodeType(XPathScanner scaner)
		{
			return scaner.Prefix.Length == 0 && (scaner.Name == "node" || scaner.Name == "text" || scaner.Name == "processing-instruction" || scaner.Name == "comment");
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00075FAC File Offset: 0x00074BAC
		private AstNode ParsePathExpr(AstNode qyInput)
		{
			AstNode astNode;
			if (XPathParser.IsPrimaryExpr(this._scanner))
			{
				astNode = this.ParseFilterExpr(qyInput);
				if (this._scanner.Kind == XPathScanner.LexKind.Slash)
				{
					this.NextLex();
					astNode = this.ParseRelativeLocationPath(astNode);
				}
				else if (this._scanner.Kind == XPathScanner.LexKind.SlashSlash)
				{
					this.NextLex();
					astNode = this.ParseRelativeLocationPath(new Axis(Axis.AxisType.DescendantOrSelf, astNode));
				}
			}
			else
			{
				astNode = this.ParseLocationPath(null);
			}
			return astNode;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0007601C File Offset: 0x00074C1C
		private AstNode ParseFilterExpr(AstNode qyInput)
		{
			AstNode astNode = this.ParsePrimaryExpr(qyInput);
			while (this._scanner.Kind == XPathScanner.LexKind.LBracket)
			{
				astNode = new Filter(astNode, this.ParsePredicate(astNode));
			}
			return astNode;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00076054 File Offset: 0x00074C54
		private AstNode ParsePredicate(AstNode qyInput)
		{
			this.CheckNodeSet(qyInput.ReturnType);
			this.PassToken(XPathScanner.LexKind.LBracket);
			AstNode result = this.ParseExpression(qyInput);
			this.PassToken(XPathScanner.LexKind.RBracket);
			return result;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00076088 File Offset: 0x00074C88
		private AstNode ParseLocationPath(AstNode qyInput)
		{
			if (this._scanner.Kind == XPathScanner.LexKind.Slash)
			{
				this.NextLex();
				AstNode astNode = new Root();
				if (XPathParser.IsStep(this._scanner.Kind))
				{
					astNode = this.ParseRelativeLocationPath(astNode);
				}
				return astNode;
			}
			if (this._scanner.Kind == XPathScanner.LexKind.SlashSlash)
			{
				this.NextLex();
				return this.ParseRelativeLocationPath(new Axis(Axis.AxisType.DescendantOrSelf, new Root()));
			}
			return this.ParseRelativeLocationPath(qyInput);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000760FC File Offset: 0x00074CFC
		private AstNode ParseRelativeLocationPath(AstNode qyInput)
		{
			AstNode astNode = qyInput;
			for (;;)
			{
				astNode = this.ParseStep(astNode);
				if (XPathScanner.LexKind.SlashSlash == this._scanner.Kind)
				{
					this.NextLex();
					astNode = new Axis(Axis.AxisType.DescendantOrSelf, astNode);
				}
				else
				{
					if (XPathScanner.LexKind.Slash != this._scanner.Kind)
					{
						break;
					}
					this.NextLex();
				}
			}
			return astNode;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0007614A File Offset: 0x00074D4A
		private static bool IsStep(XPathScanner.LexKind lexKind)
		{
			return lexKind == XPathScanner.LexKind.Dot || lexKind == XPathScanner.LexKind.DotDot || lexKind == XPathScanner.LexKind.At || lexKind == XPathScanner.LexKind.Axe || lexKind == XPathScanner.LexKind.Star || lexKind == XPathScanner.LexKind.Name;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0007616C File Offset: 0x00074D6C
		private AstNode ParseStep(AstNode qyInput)
		{
			AstNode astNode;
			if (XPathScanner.LexKind.Dot == this._scanner.Kind)
			{
				this.NextLex();
				astNode = new Axis(Axis.AxisType.Self, qyInput);
			}
			else if (XPathScanner.LexKind.DotDot == this._scanner.Kind)
			{
				this.NextLex();
				astNode = new Axis(Axis.AxisType.Parent, qyInput);
			}
			else
			{
				Axis.AxisType axisType = Axis.AxisType.Child;
				XPathScanner.LexKind kind = this._scanner.Kind;
				if (kind != XPathScanner.LexKind.At)
				{
					if (kind == XPathScanner.LexKind.Axe)
					{
						axisType = this.GetAxis();
						this.NextLex();
					}
				}
				else
				{
					axisType = Axis.AxisType.Attribute;
					this.NextLex();
				}
				XPathNodeType nodeType = (axisType == Axis.AxisType.Attribute) ? XPathNodeType.Attribute : XPathNodeType.Element;
				astNode = this.ParseNodeTest(qyInput, axisType, nodeType);
				while (XPathScanner.LexKind.LBracket == this._scanner.Kind)
				{
					astNode = new Filter(astNode, this.ParsePredicate(astNode));
				}
			}
			return astNode;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00076220 File Offset: 0x00074E20
		private AstNode ParseNodeTest(AstNode qyInput, Axis.AxisType axisType, XPathNodeType nodeType)
		{
			XPathScanner.LexKind kind = this._scanner.Kind;
			string prefix;
			string text;
			if (kind != XPathScanner.LexKind.Star)
			{
				if (kind != XPathScanner.LexKind.Name)
				{
					throw XPathException.Create(SR.Xp_NodeSetExpected, this._scanner.SourceText);
				}
				if (this._scanner.CanBeFunction && XPathParser.IsNodeType(this._scanner))
				{
					prefix = string.Empty;
					text = string.Empty;
					nodeType = ((this._scanner.Name == "comment") ? XPathNodeType.Comment : ((this._scanner.Name == "text") ? XPathNodeType.Text : ((this._scanner.Name == "node") ? XPathNodeType.All : ((this._scanner.Name == "processing-instruction") ? XPathNodeType.ProcessingInstruction : XPathNodeType.Root))));
					this.NextLex();
					this.PassToken(XPathScanner.LexKind.LParens);
					if (nodeType == XPathNodeType.ProcessingInstruction && this._scanner.Kind != XPathScanner.LexKind.RParens)
					{
						this.CheckToken(XPathScanner.LexKind.String);
						text = this._scanner.StringValue;
						this.NextLex();
					}
					this.PassToken(XPathScanner.LexKind.RParens);
				}
				else
				{
					prefix = this._scanner.Prefix;
					text = this._scanner.Name;
					this.NextLex();
					if (text == "*")
					{
						text = string.Empty;
					}
				}
			}
			else
			{
				prefix = string.Empty;
				text = string.Empty;
				this.NextLex();
			}
			return new Axis(axisType, qyInput, prefix, text, nodeType);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00076390 File Offset: 0x00074F90
		private static bool IsPrimaryExpr(XPathScanner scanner)
		{
			return scanner.Kind == XPathScanner.LexKind.String || scanner.Kind == XPathScanner.LexKind.Number || scanner.Kind == XPathScanner.LexKind.Dollar || scanner.Kind == XPathScanner.LexKind.LParens || (scanner.Kind == XPathScanner.LexKind.Name && scanner.CanBeFunction && !XPathParser.IsNodeType(scanner));
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000763E4 File Offset: 0x00074FE4
		private AstNode ParsePrimaryExpr(AstNode qyInput)
		{
			AstNode astNode = null;
			XPathScanner.LexKind kind = this._scanner.Kind;
			if (kind <= XPathScanner.LexKind.LParens)
			{
				if (kind != XPathScanner.LexKind.Dollar)
				{
					if (kind == XPathScanner.LexKind.LParens)
					{
						this.NextLex();
						astNode = this.ParseExpression(qyInput);
						if (astNode.Type != AstNode.AstType.ConstantOperand)
						{
							astNode = new Group(astNode);
						}
						this.PassToken(XPathScanner.LexKind.RParens);
					}
				}
				else
				{
					this.NextLex();
					this.CheckToken(XPathScanner.LexKind.Name);
					astNode = new Variable(this._scanner.Name, this._scanner.Prefix);
					this.NextLex();
				}
			}
			else if (kind != XPathScanner.LexKind.Number)
			{
				if (kind != XPathScanner.LexKind.Name)
				{
					if (kind == XPathScanner.LexKind.String)
					{
						astNode = new Operand(this._scanner.StringValue);
						this.NextLex();
					}
				}
				else if (this._scanner.CanBeFunction && !XPathParser.IsNodeType(this._scanner))
				{
					astNode = this.ParseMethod(null);
				}
			}
			else
			{
				astNode = new Operand(this._scanner.NumberValue);
				this.NextLex();
			}
			return astNode;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000764E0 File Offset: 0x000750E0
		private AstNode ParseMethod(AstNode qyInput)
		{
			List<AstNode> list = new List<AstNode>();
			string name = this._scanner.Name;
			string prefix = this._scanner.Prefix;
			this.PassToken(XPathScanner.LexKind.Name);
			this.PassToken(XPathScanner.LexKind.LParens);
			if (this._scanner.Kind != XPathScanner.LexKind.RParens)
			{
				for (;;)
				{
					list.Add(this.ParseExpression(qyInput));
					if (this._scanner.Kind == XPathScanner.LexKind.RParens)
					{
						break;
					}
					this.PassToken(XPathScanner.LexKind.Comma);
				}
			}
			this.PassToken(XPathScanner.LexKind.RParens);
			XPathParser.ParamInfo paramInfo;
			if (prefix.Length != 0 || !XPathParser.s_functionTable.TryGetValue(name, out paramInfo))
			{
				return new Function(prefix, name, list);
			}
			int num = list.Count;
			if (num < paramInfo.Minargs)
			{
				throw XPathException.Create(SR.Xp_InvalidNumArgs, name, this._scanner.SourceText);
			}
			if (paramInfo.FType == Function.FunctionType.FuncConcat)
			{
				for (int i = 0; i < num; i++)
				{
					AstNode astNode = list[i];
					if (astNode.ReturnType != XPathResultType.String)
					{
						astNode = new Function(Function.FunctionType.FuncString, astNode);
					}
					list[i] = astNode;
				}
			}
			else
			{
				if (paramInfo.Maxargs < num)
				{
					throw XPathException.Create(SR.Xp_InvalidNumArgs, name, this._scanner.SourceText);
				}
				if (paramInfo.ArgTypes.Length < num)
				{
					num = paramInfo.ArgTypes.Length;
				}
				for (int j = 0; j < num; j++)
				{
					AstNode astNode2 = list[j];
					if (paramInfo.ArgTypes[j] != XPathResultType.Any && paramInfo.ArgTypes[j] != astNode2.ReturnType)
					{
						switch (paramInfo.ArgTypes[j])
						{
						case XPathResultType.Number:
							astNode2 = new Function(Function.FunctionType.FuncNumber, astNode2);
							break;
						case XPathResultType.String:
							astNode2 = new Function(Function.FunctionType.FuncString, astNode2);
							break;
						case XPathResultType.Boolean:
							astNode2 = new Function(Function.FunctionType.FuncBoolean, astNode2);
							break;
						case XPathResultType.NodeSet:
							if (!(astNode2 is Variable) && (!(astNode2 is Function) || astNode2.ReturnType != XPathResultType.Any))
							{
								throw XPathException.Create(SR.Xp_InvalidArgumentType, name, this._scanner.SourceText);
							}
							break;
						}
						list[j] = astNode2;
					}
				}
			}
			return new Function(paramInfo.FType, list);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000766FC File Offset: 0x000752FC
		private AstNode ParsePattern()
		{
			AstNode astNode = this.ParseLocationPathPattern();
			while (this._scanner.Kind == XPathScanner.LexKind.Union)
			{
				this.NextLex();
				astNode = new Operator(Operator.Op.UNION, astNode, this.ParseLocationPathPattern());
			}
			return astNode;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00076738 File Offset: 0x00075338
		private AstNode ParseLocationPathPattern()
		{
			AstNode astNode = null;
			XPathScanner.LexKind kind = this._scanner.Kind;
			if (kind != XPathScanner.LexKind.Slash)
			{
				if (kind != XPathScanner.LexKind.SlashSlash)
				{
					if (kind == XPathScanner.LexKind.Name)
					{
						if (this._scanner.CanBeFunction)
						{
							astNode = this.ParseIdKeyPattern();
							if (astNode != null)
							{
								XPathScanner.LexKind kind2 = this._scanner.Kind;
								if (kind2 != XPathScanner.LexKind.Slash)
								{
									if (kind2 != XPathScanner.LexKind.SlashSlash)
									{
										return astNode;
									}
									this.NextLex();
									astNode = new Axis(Axis.AxisType.DescendantOrSelf, astNode);
								}
								else
								{
									this.NextLex();
								}
							}
						}
					}
				}
				else
				{
					this.NextLex();
					astNode = new Axis(Axis.AxisType.DescendantOrSelf, new Root());
				}
			}
			else
			{
				this.NextLex();
				astNode = new Root();
				if (this._scanner.Kind == XPathScanner.LexKind.Eof || this._scanner.Kind == XPathScanner.LexKind.Union)
				{
					return astNode;
				}
			}
			return this.ParseRelativePathPattern(astNode);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000767F8 File Offset: 0x000753F8
		private AstNode ParseIdKeyPattern()
		{
			List<AstNode> list = new List<AstNode>();
			if (this._scanner.Prefix.Length == 0)
			{
				if (this._scanner.Name == "id")
				{
					XPathParser.ParamInfo paramInfo = XPathParser.s_functionTable["id"];
					this.NextLex();
					this.PassToken(XPathScanner.LexKind.LParens);
					this.CheckToken(XPathScanner.LexKind.String);
					list.Add(new Operand(this._scanner.StringValue));
					this.NextLex();
					this.PassToken(XPathScanner.LexKind.RParens);
					return new Function(paramInfo.FType, list);
				}
				if (this._scanner.Name == "key")
				{
					this.NextLex();
					this.PassToken(XPathScanner.LexKind.LParens);
					this.CheckToken(XPathScanner.LexKind.String);
					list.Add(new Operand(this._scanner.StringValue));
					this.NextLex();
					this.PassToken(XPathScanner.LexKind.Comma);
					this.CheckToken(XPathScanner.LexKind.String);
					list.Add(new Operand(this._scanner.StringValue));
					this.NextLex();
					this.PassToken(XPathScanner.LexKind.RParens);
					return new Function("", "key", list);
				}
			}
			return null;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00076920 File Offset: 0x00075520
		private AstNode ParseRelativePathPattern(AstNode qyInput)
		{
			AstNode astNode = this.ParseStepPattern(qyInput);
			if (XPathScanner.LexKind.SlashSlash == this._scanner.Kind)
			{
				this.NextLex();
				astNode = this.ParseRelativePathPattern(new Axis(Axis.AxisType.DescendantOrSelf, astNode));
			}
			else if (XPathScanner.LexKind.Slash == this._scanner.Kind)
			{
				this.NextLex();
				astNode = this.ParseRelativePathPattern(astNode);
			}
			return astNode;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00076978 File Offset: 0x00075578
		private AstNode ParseStepPattern(AstNode qyInput)
		{
			Axis.AxisType axisType = Axis.AxisType.Child;
			XPathScanner.LexKind kind = this._scanner.Kind;
			if (kind != XPathScanner.LexKind.At)
			{
				if (kind == XPathScanner.LexKind.Axe)
				{
					axisType = this.GetAxis();
					if (axisType != Axis.AxisType.Child && axisType != Axis.AxisType.Attribute)
					{
						throw XPathException.Create(SR.Xp_InvalidToken, this._scanner.SourceText);
					}
					this.NextLex();
				}
			}
			else
			{
				axisType = Axis.AxisType.Attribute;
				this.NextLex();
			}
			XPathNodeType nodeType = (axisType == Axis.AxisType.Attribute) ? XPathNodeType.Attribute : XPathNodeType.Element;
			AstNode astNode = this.ParseNodeTest(qyInput, axisType, nodeType);
			while (XPathScanner.LexKind.LBracket == this._scanner.Kind)
			{
				astNode = new Filter(astNode, this.ParsePredicate(astNode));
			}
			return astNode;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00076A07 File Offset: 0x00075607
		private void CheckToken(XPathScanner.LexKind t)
		{
			if (this._scanner.Kind != t)
			{
				throw XPathException.Create(SR.Xp_InvalidToken, this._scanner.SourceText);
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00076A2D File Offset: 0x0007562D
		private void PassToken(XPathScanner.LexKind t)
		{
			this.CheckToken(t);
			this.NextLex();
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00076A3C File Offset: 0x0007563C
		private void NextLex()
		{
			this._scanner.NextLex();
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00076A4A File Offset: 0x0007564A
		private bool TestOp(string op)
		{
			return this._scanner.Kind == XPathScanner.LexKind.Name && this._scanner.Prefix.Length == 0 && this._scanner.Name.Equals(op);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00076A80 File Offset: 0x00075680
		private void CheckNodeSet(XPathResultType t)
		{
			if (t != XPathResultType.NodeSet && t != XPathResultType.Any)
			{
				throw XPathException.Create(SR.Xp_NodeSetExpected, this._scanner.SourceText);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00076AA0 File Offset: 0x000756A0
		private static Dictionary<string, XPathParser.ParamInfo> CreateFunctionTable()
		{
			return new Dictionary<string, XPathParser.ParamInfo>(36)
			{
				{
					"last",
					new XPathParser.ParamInfo(Function.FunctionType.FuncLast, 0, 0, XPathParser.s_temparray1)
				},
				{
					"position",
					new XPathParser.ParamInfo(Function.FunctionType.FuncPosition, 0, 0, XPathParser.s_temparray1)
				},
				{
					"name",
					new XPathParser.ParamInfo(Function.FunctionType.FuncName, 0, 1, XPathParser.s_temparray2)
				},
				{
					"namespace-uri",
					new XPathParser.ParamInfo(Function.FunctionType.FuncNameSpaceUri, 0, 1, XPathParser.s_temparray2)
				},
				{
					"local-name",
					new XPathParser.ParamInfo(Function.FunctionType.FuncLocalName, 0, 1, XPathParser.s_temparray2)
				},
				{
					"count",
					new XPathParser.ParamInfo(Function.FunctionType.FuncCount, 1, 1, XPathParser.s_temparray2)
				},
				{
					"id",
					new XPathParser.ParamInfo(Function.FunctionType.FuncID, 1, 1, XPathParser.s_temparray3)
				},
				{
					"string",
					new XPathParser.ParamInfo(Function.FunctionType.FuncString, 0, 1, XPathParser.s_temparray3)
				},
				{
					"concat",
					new XPathParser.ParamInfo(Function.FunctionType.FuncConcat, 2, 100, XPathParser.s_temparray4)
				},
				{
					"starts-with",
					new XPathParser.ParamInfo(Function.FunctionType.FuncStartsWith, 2, 2, XPathParser.s_temparray5)
				},
				{
					"contains",
					new XPathParser.ParamInfo(Function.FunctionType.FuncContains, 2, 2, XPathParser.s_temparray5)
				},
				{
					"substring-before",
					new XPathParser.ParamInfo(Function.FunctionType.FuncSubstringBefore, 2, 2, XPathParser.s_temparray5)
				},
				{
					"substring-after",
					new XPathParser.ParamInfo(Function.FunctionType.FuncSubstringAfter, 2, 2, XPathParser.s_temparray5)
				},
				{
					"substring",
					new XPathParser.ParamInfo(Function.FunctionType.FuncSubstring, 2, 3, XPathParser.s_temparray6)
				},
				{
					"string-length",
					new XPathParser.ParamInfo(Function.FunctionType.FuncStringLength, 0, 1, XPathParser.s_temparray4)
				},
				{
					"normalize-space",
					new XPathParser.ParamInfo(Function.FunctionType.FuncNormalize, 0, 1, XPathParser.s_temparray4)
				},
				{
					"translate",
					new XPathParser.ParamInfo(Function.FunctionType.FuncTranslate, 3, 3, XPathParser.s_temparray7)
				},
				{
					"boolean",
					new XPathParser.ParamInfo(Function.FunctionType.FuncBoolean, 1, 1, XPathParser.s_temparray3)
				},
				{
					"not",
					new XPathParser.ParamInfo(Function.FunctionType.FuncNot, 1, 1, XPathParser.s_temparray8)
				},
				{
					"true",
					new XPathParser.ParamInfo(Function.FunctionType.FuncTrue, 0, 0, XPathParser.s_temparray8)
				},
				{
					"false",
					new XPathParser.ParamInfo(Function.FunctionType.FuncFalse, 0, 0, XPathParser.s_temparray8)
				},
				{
					"lang",
					new XPathParser.ParamInfo(Function.FunctionType.FuncLang, 1, 1, XPathParser.s_temparray4)
				},
				{
					"number",
					new XPathParser.ParamInfo(Function.FunctionType.FuncNumber, 0, 1, XPathParser.s_temparray3)
				},
				{
					"sum",
					new XPathParser.ParamInfo(Function.FunctionType.FuncSum, 1, 1, XPathParser.s_temparray2)
				},
				{
					"floor",
					new XPathParser.ParamInfo(Function.FunctionType.FuncFloor, 1, 1, XPathParser.s_temparray9)
				},
				{
					"ceiling",
					new XPathParser.ParamInfo(Function.FunctionType.FuncCeiling, 1, 1, XPathParser.s_temparray9)
				},
				{
					"round",
					new XPathParser.ParamInfo(Function.FunctionType.FuncRound, 1, 1, XPathParser.s_temparray9)
				}
			};
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00076D54 File Offset: 0x00075954
		private static Dictionary<string, Axis.AxisType> CreateAxesTable()
		{
			return new Dictionary<string, Axis.AxisType>(13)
			{
				{
					"ancestor",
					Axis.AxisType.Ancestor
				},
				{
					"ancestor-or-self",
					Axis.AxisType.AncestorOrSelf
				},
				{
					"attribute",
					Axis.AxisType.Attribute
				},
				{
					"child",
					Axis.AxisType.Child
				},
				{
					"descendant",
					Axis.AxisType.Descendant
				},
				{
					"descendant-or-self",
					Axis.AxisType.DescendantOrSelf
				},
				{
					"following",
					Axis.AxisType.Following
				},
				{
					"following-sibling",
					Axis.AxisType.FollowingSibling
				},
				{
					"namespace",
					Axis.AxisType.Namespace
				},
				{
					"parent",
					Axis.AxisType.Parent
				},
				{
					"preceding",
					Axis.AxisType.Preceding
				},
				{
					"preceding-sibling",
					Axis.AxisType.PrecedingSibling
				},
				{
					"self",
					Axis.AxisType.Self
				}
			};
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00076E0C File Offset: 0x00075A0C
		private Axis.AxisType GetAxis()
		{
			Axis.AxisType result;
			if (!XPathParser.s_AxesTable.TryGetValue(this._scanner.Name, out result))
			{
				throw XPathException.Create(SR.Xp_InvalidToken, this._scanner.SourceText);
			}
			return result;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00076E4C File Offset: 0x00075A4C
		// Note: this type is marked as 'beforefieldinit'.
		static XPathParser()
		{
			XPathResultType[] array = new XPathResultType[3];
			array[0] = XPathResultType.String;
			XPathParser.s_temparray6 = array;
			XPathParser.s_temparray7 = new XPathResultType[]
			{
				XPathResultType.String,
				XPathResultType.String,
				XPathResultType.String
			};
			XPathParser.s_temparray8 = new XPathResultType[]
			{
				XPathResultType.Boolean
			};
			XPathParser.s_temparray9 = new XPathResultType[1];
			XPathParser.s_functionTable = XPathParser.CreateFunctionTable();
			XPathParser.s_AxesTable = XPathParser.CreateAxesTable();
		}

		// Token: 0x040000E4 RID: 228
		private readonly XPathScanner _scanner;

		// Token: 0x040000E5 RID: 229
		private int _parseDepth;

		// Token: 0x040000E6 RID: 230
		private static readonly XPathResultType[] s_temparray1 = Array.Empty<XPathResultType>();

		// Token: 0x040000E7 RID: 231
		private static readonly XPathResultType[] s_temparray2 = new XPathResultType[]
		{
			XPathResultType.NodeSet
		};

		// Token: 0x040000E8 RID: 232
		private static readonly XPathResultType[] s_temparray3 = new XPathResultType[]
		{
			XPathResultType.Any
		};

		// Token: 0x040000E9 RID: 233
		private static readonly XPathResultType[] s_temparray4 = new XPathResultType[]
		{
			XPathResultType.String
		};

		// Token: 0x040000EA RID: 234
		private static readonly XPathResultType[] s_temparray5 = new XPathResultType[]
		{
			XPathResultType.String,
			XPathResultType.String
		};

		// Token: 0x040000EB RID: 235
		private static readonly XPathResultType[] s_temparray6;

		// Token: 0x040000EC RID: 236
		private static readonly XPathResultType[] s_temparray7;

		// Token: 0x040000ED RID: 237
		private static readonly XPathResultType[] s_temparray8;

		// Token: 0x040000EE RID: 238
		private static readonly XPathResultType[] s_temparray9;

		// Token: 0x040000EF RID: 239
		private static readonly Dictionary<string, XPathParser.ParamInfo> s_functionTable;

		// Token: 0x040000F0 RID: 240
		private static readonly Dictionary<string, Axis.AxisType> s_AxesTable;

		// Token: 0x02000053 RID: 83
		private class ParamInfo
		{
			// Token: 0x17000085 RID: 133
			// (get) Token: 0x06000247 RID: 583 RVA: 0x00076EF6 File Offset: 0x00075AF6
			public Function.FunctionType FType
			{
				get
				{
					return this._ftype;
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x06000248 RID: 584 RVA: 0x00076EFE File Offset: 0x00075AFE
			public int Minargs
			{
				get
				{
					return this._minargs;
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x06000249 RID: 585 RVA: 0x00076F06 File Offset: 0x00075B06
			public int Maxargs
			{
				get
				{
					return this._maxargs;
				}
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x0600024A RID: 586 RVA: 0x00076F0E File Offset: 0x00075B0E
			public XPathResultType[] ArgTypes
			{
				get
				{
					return this._argTypes;
				}
			}

			// Token: 0x0600024B RID: 587 RVA: 0x00076F16 File Offset: 0x00075B16
			internal ParamInfo(Function.FunctionType ftype, int minargs, int maxargs, XPathResultType[] argTypes)
			{
				this._ftype = ftype;
				this._minargs = minargs;
				this._maxargs = maxargs;
				this._argTypes = argTypes;
			}

			// Token: 0x040000F1 RID: 241
			private readonly Function.FunctionType _ftype;

			// Token: 0x040000F2 RID: 242
			private readonly int _minargs;

			// Token: 0x040000F3 RID: 243
			private readonly int _maxargs;

			// Token: 0x040000F4 RID: 244
			private readonly XPathResultType[] _argTypes;
		}
	}
}
