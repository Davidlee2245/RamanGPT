using System;
using System.Collections.Generic;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000533 RID: 1331
	internal sealed class QilFactory
	{
		// Token: 0x0600348A RID: 13450 RVA: 0x00177532 File Offset: 0x00176132
		public QilFactory()
		{
			this._typeCheck = new QilTypeChecker();
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x0600348B RID: 13451 RVA: 0x00177545 File Offset: 0x00176145
		public QilTypeChecker TypeChecker
		{
			get
			{
				return this._typeCheck;
			}
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x00177550 File Offset: 0x00176150
		public QilExpression QilExpression(QilNode root, QilFactory factory)
		{
			QilExpression qilExpression = new QilExpression(QilNodeType.QilExpression, root, factory);
			qilExpression.XmlType = this._typeCheck.CheckQilExpression(qilExpression);
			return qilExpression;
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x0017757C File Offset: 0x0017617C
		public QilList ActualParameterList(IList<QilNode> values)
		{
			QilList qilList = this.ActualParameterList();
			qilList.Add(values);
			return qilList;
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x00177598 File Offset: 0x00176198
		public QilList FormalParameterList(IList<QilNode> values)
		{
			QilList qilList = this.FormalParameterList();
			qilList.Add(values);
			return qilList;
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x001775B4 File Offset: 0x001761B4
		public QilList BranchList(IList<QilNode> values)
		{
			QilList qilList = this.BranchList();
			qilList.Add(values);
			return qilList;
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x001775D0 File Offset: 0x001761D0
		public QilList Sequence(IList<QilNode> values)
		{
			QilList qilList = this.Sequence();
			qilList.Add(values);
			return qilList;
		}

		// Token: 0x06003491 RID: 13457 RVA: 0x001775EC File Offset: 0x001761EC
		public QilParameter Parameter(XmlQueryType xmlType)
		{
			return this.Parameter(null, null, xmlType);
		}

		// Token: 0x06003492 RID: 13458 RVA: 0x001775F7 File Offset: 0x001761F7
		public QilStrConcat StrConcat(QilNode values)
		{
			return this.StrConcat(this.LiteralString(""), values);
		}

		// Token: 0x06003493 RID: 13459 RVA: 0x0017760B File Offset: 0x0017620B
		public QilName LiteralQName(string local)
		{
			return this.LiteralQName(local, string.Empty, string.Empty);
		}

		// Token: 0x06003494 RID: 13460 RVA: 0x0017761E File Offset: 0x0017621E
		public QilTargetType TypeAssert(QilNode expr, XmlQueryType xmlType)
		{
			return this.TypeAssert(expr, this.LiteralType(xmlType));
		}

		// Token: 0x06003495 RID: 13461 RVA: 0x0017762E File Offset: 0x0017622E
		public QilTargetType IsType(QilNode expr, XmlQueryType xmlType)
		{
			return this.IsType(expr, this.LiteralType(xmlType));
		}

		// Token: 0x06003496 RID: 13462 RVA: 0x0017763E File Offset: 0x0017623E
		public QilTargetType XsltConvert(QilNode expr, XmlQueryType xmlType)
		{
			return this.XsltConvert(expr, this.LiteralType(xmlType));
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x0017764E File Offset: 0x0017624E
		public QilFunction Function(QilNode arguments, QilNode sideEffects, XmlQueryType xmlType)
		{
			return this.Function(arguments, this.Unknown(xmlType), sideEffects, xmlType);
		}

		// Token: 0x06003498 RID: 13464 RVA: 0x00177660 File Offset: 0x00176260
		public QilList FunctionList()
		{
			QilList qilList = new QilList(QilNodeType.FunctionList);
			qilList.XmlType = this._typeCheck.CheckFunctionList(qilList);
			return qilList;
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x00177688 File Offset: 0x00176288
		public QilList GlobalVariableList()
		{
			QilList qilList = new QilList(QilNodeType.GlobalVariableList);
			qilList.XmlType = this._typeCheck.CheckGlobalVariableList(qilList);
			return qilList;
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x001776B0 File Offset: 0x001762B0
		public QilList GlobalParameterList()
		{
			QilList qilList = new QilList(QilNodeType.GlobalParameterList);
			qilList.XmlType = this._typeCheck.CheckGlobalParameterList(qilList);
			return qilList;
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x001776D8 File Offset: 0x001762D8
		public QilList ActualParameterList()
		{
			QilList qilList = new QilList(QilNodeType.ActualParameterList);
			qilList.XmlType = this._typeCheck.CheckActualParameterList(qilList);
			return qilList;
		}

		// Token: 0x0600349C RID: 13468 RVA: 0x00177700 File Offset: 0x00176300
		public QilList FormalParameterList()
		{
			QilList qilList = new QilList(QilNodeType.FormalParameterList);
			qilList.XmlType = this._typeCheck.CheckFormalParameterList(qilList);
			return qilList;
		}

		// Token: 0x0600349D RID: 13469 RVA: 0x00177728 File Offset: 0x00176328
		public QilList SortKeyList()
		{
			QilList qilList = new QilList(QilNodeType.SortKeyList);
			qilList.XmlType = this._typeCheck.CheckSortKeyList(qilList);
			return qilList;
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x00177750 File Offset: 0x00176350
		public QilList BranchList()
		{
			QilList qilList = new QilList(QilNodeType.BranchList);
			qilList.XmlType = this._typeCheck.CheckBranchList(qilList);
			return qilList;
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x00177778 File Offset: 0x00176378
		public QilUnary OptimizeBarrier(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.OptimizeBarrier, child);
			qilUnary.XmlType = this._typeCheck.CheckOptimizeBarrier(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x001777A0 File Offset: 0x001763A0
		public QilNode Unknown(XmlQueryType xmlType)
		{
			QilNode qilNode = new QilNode(QilNodeType.Unknown, xmlType);
			qilNode.XmlType = this._typeCheck.CheckUnknown(qilNode);
			return qilNode;
		}

		// Token: 0x060034A1 RID: 13473 RVA: 0x001777CC File Offset: 0x001763CC
		public QilDataSource DataSource(QilNode name, QilNode baseUri)
		{
			QilDataSource qilDataSource = new QilDataSource(QilNodeType.DataSource, name, baseUri);
			qilDataSource.XmlType = this._typeCheck.CheckDataSource(qilDataSource);
			return qilDataSource;
		}

		// Token: 0x060034A2 RID: 13474 RVA: 0x001777F8 File Offset: 0x001763F8
		public QilUnary Nop(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Nop, child);
			qilUnary.XmlType = this._typeCheck.CheckNop(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034A3 RID: 13475 RVA: 0x00177824 File Offset: 0x00176424
		public QilUnary Error(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Error, child);
			qilUnary.XmlType = this._typeCheck.CheckError(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034A4 RID: 13476 RVA: 0x00177850 File Offset: 0x00176450
		public QilUnary Warning(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Warning, child);
			qilUnary.XmlType = this._typeCheck.CheckWarning(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034A5 RID: 13477 RVA: 0x0017787C File Offset: 0x0017647C
		public QilIterator For(QilNode binding)
		{
			QilIterator qilIterator = new QilIterator(QilNodeType.For, binding);
			qilIterator.XmlType = this._typeCheck.CheckFor(qilIterator);
			return qilIterator;
		}

		// Token: 0x060034A6 RID: 13478 RVA: 0x001778A8 File Offset: 0x001764A8
		public QilIterator Let(QilNode binding)
		{
			QilIterator qilIterator = new QilIterator(QilNodeType.Let, binding);
			qilIterator.XmlType = this._typeCheck.CheckLet(qilIterator);
			return qilIterator;
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x001778D4 File Offset: 0x001764D4
		public QilParameter Parameter(QilNode defaultValue, QilNode name, XmlQueryType xmlType)
		{
			QilParameter qilParameter = new QilParameter(QilNodeType.Parameter, defaultValue, name, xmlType);
			qilParameter.XmlType = this._typeCheck.CheckParameter(qilParameter);
			return qilParameter;
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x00177900 File Offset: 0x00176500
		public QilUnary PositionOf(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.PositionOf, child);
			qilUnary.XmlType = this._typeCheck.CheckPositionOf(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x0017792C File Offset: 0x0017652C
		public QilNode True()
		{
			QilNode qilNode = new QilNode(QilNodeType.True);
			qilNode.XmlType = this._typeCheck.CheckTrue(qilNode);
			return qilNode;
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x00177954 File Offset: 0x00176554
		public QilNode False()
		{
			QilNode qilNode = new QilNode(QilNodeType.False);
			qilNode.XmlType = this._typeCheck.CheckFalse(qilNode);
			return qilNode;
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x0017797C File Offset: 0x0017657C
		public QilLiteral LiteralString(string value)
		{
			QilLiteral qilLiteral = new QilLiteral(QilNodeType.LiteralString, value);
			qilLiteral.XmlType = this._typeCheck.CheckLiteralString(qilLiteral);
			return qilLiteral;
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x001779A8 File Offset: 0x001765A8
		public QilLiteral LiteralInt32(int value)
		{
			QilLiteral qilLiteral = new QilLiteral(QilNodeType.LiteralInt32, value);
			qilLiteral.XmlType = this._typeCheck.CheckLiteralInt32(qilLiteral);
			return qilLiteral;
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x001779D8 File Offset: 0x001765D8
		public QilLiteral LiteralInt64(long value)
		{
			QilLiteral qilLiteral = new QilLiteral(QilNodeType.LiteralInt64, value);
			qilLiteral.XmlType = this._typeCheck.CheckLiteralInt64(qilLiteral);
			return qilLiteral;
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x00177A08 File Offset: 0x00176608
		public QilLiteral LiteralDouble(double value)
		{
			QilLiteral qilLiteral = new QilLiteral(QilNodeType.LiteralDouble, value);
			qilLiteral.XmlType = this._typeCheck.CheckLiteralDouble(qilLiteral);
			return qilLiteral;
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x00177A38 File Offset: 0x00176638
		public QilLiteral LiteralDecimal(decimal value)
		{
			QilLiteral qilLiteral = new QilLiteral(QilNodeType.LiteralDecimal, value);
			qilLiteral.XmlType = this._typeCheck.CheckLiteralDecimal(qilLiteral);
			return qilLiteral;
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x00177A68 File Offset: 0x00176668
		public QilName LiteralQName(string localName, string namespaceUri, string prefix)
		{
			QilName qilName = new QilName(QilNodeType.LiteralQName, localName, namespaceUri, prefix);
			qilName.XmlType = this._typeCheck.CheckLiteralQName(qilName);
			return qilName;
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x00177A94 File Offset: 0x00176694
		public QilLiteral LiteralType(XmlQueryType value)
		{
			QilLiteral qilLiteral = new QilLiteral(QilNodeType.LiteralType, value);
			qilLiteral.XmlType = this._typeCheck.CheckLiteralType(qilLiteral);
			return qilLiteral;
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x00177AC0 File Offset: 0x001766C0
		public QilLiteral LiteralObject(object value)
		{
			QilLiteral qilLiteral = new QilLiteral(QilNodeType.LiteralObject, value);
			qilLiteral.XmlType = this._typeCheck.CheckLiteralObject(qilLiteral);
			return qilLiteral;
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x00177AEC File Offset: 0x001766EC
		public QilBinary And(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.And, left, right);
			qilBinary.XmlType = this._typeCheck.CheckAnd(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x00177B18 File Offset: 0x00176718
		public QilBinary Or(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Or, left, right);
			qilBinary.XmlType = this._typeCheck.CheckOr(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x00177B44 File Offset: 0x00176744
		public QilUnary Not(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Not, child);
			qilUnary.XmlType = this._typeCheck.CheckNot(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x00177B70 File Offset: 0x00176770
		public QilTernary Conditional(QilNode left, QilNode center, QilNode right)
		{
			QilTernary qilTernary = new QilTernary(QilNodeType.Conditional, left, center, right);
			qilTernary.XmlType = this._typeCheck.CheckConditional(qilTernary);
			return qilTernary;
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x00177B9C File Offset: 0x0017679C
		public QilChoice Choice(QilNode expression, QilNode branches)
		{
			QilChoice qilChoice = new QilChoice(QilNodeType.Choice, expression, branches);
			qilChoice.XmlType = this._typeCheck.CheckChoice(qilChoice);
			return qilChoice;
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x00177BC8 File Offset: 0x001767C8
		public QilUnary Length(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Length, child);
			qilUnary.XmlType = this._typeCheck.CheckLength(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x00177BF4 File Offset: 0x001767F4
		public QilList Sequence()
		{
			QilList qilList = new QilList(QilNodeType.Sequence);
			qilList.XmlType = this._typeCheck.CheckSequence(qilList);
			return qilList;
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x00177C1C File Offset: 0x0017681C
		public QilBinary Union(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Union, left, right);
			qilBinary.XmlType = this._typeCheck.CheckUnion(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034BB RID: 13499 RVA: 0x00177C48 File Offset: 0x00176848
		public QilBinary Intersection(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Intersection, left, right);
			qilBinary.XmlType = this._typeCheck.CheckIntersection(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034BC RID: 13500 RVA: 0x00177C74 File Offset: 0x00176874
		public QilBinary Difference(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Difference, left, right);
			qilBinary.XmlType = this._typeCheck.CheckDifference(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x00177CA0 File Offset: 0x001768A0
		public QilUnary Sum(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Sum, child);
			qilUnary.XmlType = this._typeCheck.CheckSum(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x00177CCC File Offset: 0x001768CC
		public QilUnary Negate(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Negate, child);
			qilUnary.XmlType = this._typeCheck.CheckNegate(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x00177CF8 File Offset: 0x001768F8
		public QilBinary Add(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Add, left, right);
			qilBinary.XmlType = this._typeCheck.CheckAdd(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x00177D24 File Offset: 0x00176924
		public QilBinary Subtract(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Subtract, left, right);
			qilBinary.XmlType = this._typeCheck.CheckSubtract(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x00177D50 File Offset: 0x00176950
		public QilBinary Multiply(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Multiply, left, right);
			qilBinary.XmlType = this._typeCheck.CheckMultiply(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x00177D7C File Offset: 0x0017697C
		public QilBinary Divide(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Divide, left, right);
			qilBinary.XmlType = this._typeCheck.CheckDivide(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x00177DA8 File Offset: 0x001769A8
		public QilBinary Modulo(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Modulo, left, right);
			qilBinary.XmlType = this._typeCheck.CheckModulo(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x00177DD4 File Offset: 0x001769D4
		public QilUnary StrLength(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.StrLength, child);
			qilUnary.XmlType = this._typeCheck.CheckStrLength(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x00177E00 File Offset: 0x00176A00
		public QilStrConcat StrConcat(QilNode delimiter, QilNode values)
		{
			QilStrConcat qilStrConcat = new QilStrConcat(QilNodeType.StrConcat, delimiter, values);
			qilStrConcat.XmlType = this._typeCheck.CheckStrConcat(qilStrConcat);
			return qilStrConcat;
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x00177E2C File Offset: 0x00176A2C
		public QilBinary StrParseQName(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.StrParseQName, left, right);
			qilBinary.XmlType = this._typeCheck.CheckStrParseQName(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x00177E58 File Offset: 0x00176A58
		public QilBinary Ne(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Ne, left, right);
			qilBinary.XmlType = this._typeCheck.CheckNe(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x00177E84 File Offset: 0x00176A84
		public QilBinary Eq(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Eq, left, right);
			qilBinary.XmlType = this._typeCheck.CheckEq(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x00177EB0 File Offset: 0x00176AB0
		public QilBinary Gt(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Gt, left, right);
			qilBinary.XmlType = this._typeCheck.CheckGt(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x00177EDC File Offset: 0x00176ADC
		public QilBinary Ge(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Ge, left, right);
			qilBinary.XmlType = this._typeCheck.CheckGe(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x00177F08 File Offset: 0x00176B08
		public QilBinary Lt(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Lt, left, right);
			qilBinary.XmlType = this._typeCheck.CheckLt(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x00177F34 File Offset: 0x00176B34
		public QilBinary Le(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Le, left, right);
			qilBinary.XmlType = this._typeCheck.CheckLe(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x00177F60 File Offset: 0x00176B60
		public QilBinary Is(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Is, left, right);
			qilBinary.XmlType = this._typeCheck.CheckIs(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x00177F8C File Offset: 0x00176B8C
		public QilBinary Before(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Before, left, right);
			qilBinary.XmlType = this._typeCheck.CheckBefore(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034CF RID: 13519 RVA: 0x00177FB8 File Offset: 0x00176BB8
		public QilLoop Loop(QilNode variable, QilNode body)
		{
			QilLoop qilLoop = new QilLoop(QilNodeType.Loop, variable, body);
			qilLoop.XmlType = this._typeCheck.CheckLoop(qilLoop);
			return qilLoop;
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x00177FE4 File Offset: 0x00176BE4
		public QilLoop Filter(QilNode variable, QilNode body)
		{
			QilLoop qilLoop = new QilLoop(QilNodeType.Filter, variable, body);
			qilLoop.XmlType = this._typeCheck.CheckFilter(qilLoop);
			return qilLoop;
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x00178010 File Offset: 0x00176C10
		public QilLoop Sort(QilNode variable, QilNode body)
		{
			QilLoop qilLoop = new QilLoop(QilNodeType.Sort, variable, body);
			qilLoop.XmlType = this._typeCheck.CheckSort(qilLoop);
			return qilLoop;
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x0017803C File Offset: 0x00176C3C
		public QilSortKey SortKey(QilNode key, QilNode collation)
		{
			QilSortKey qilSortKey = new QilSortKey(QilNodeType.SortKey, key, collation);
			qilSortKey.XmlType = this._typeCheck.CheckSortKey(qilSortKey);
			return qilSortKey;
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x00178068 File Offset: 0x00176C68
		public QilUnary DocOrderDistinct(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.DocOrderDistinct, child);
			qilUnary.XmlType = this._typeCheck.CheckDocOrderDistinct(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x00178094 File Offset: 0x00176C94
		public QilFunction Function(QilNode arguments, QilNode definition, QilNode sideEffects, XmlQueryType xmlType)
		{
			QilFunction qilFunction = new QilFunction(QilNodeType.Function, arguments, definition, sideEffects, xmlType);
			qilFunction.XmlType = this._typeCheck.CheckFunction(qilFunction);
			return qilFunction;
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x001780C4 File Offset: 0x00176CC4
		public QilInvoke Invoke(QilNode function, QilNode arguments)
		{
			QilInvoke qilInvoke = new QilInvoke(QilNodeType.Invoke, function, arguments);
			qilInvoke.XmlType = this._typeCheck.CheckInvoke(qilInvoke);
			return qilInvoke;
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x001780F0 File Offset: 0x00176CF0
		public QilUnary Content(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Content, child);
			qilUnary.XmlType = this._typeCheck.CheckContent(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x0017811C File Offset: 0x00176D1C
		public QilBinary Attribute(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Attribute, left, right);
			qilBinary.XmlType = this._typeCheck.CheckAttribute(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x00178148 File Offset: 0x00176D48
		public QilUnary Parent(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Parent, child);
			qilUnary.XmlType = this._typeCheck.CheckParent(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x00178174 File Offset: 0x00176D74
		public QilUnary Root(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Root, child);
			qilUnary.XmlType = this._typeCheck.CheckRoot(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x001781A0 File Offset: 0x00176DA0
		public QilNode XmlContext()
		{
			QilNode qilNode = new QilNode(QilNodeType.XmlContext);
			qilNode.XmlType = this._typeCheck.CheckXmlContext(qilNode);
			return qilNode;
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x001781C8 File Offset: 0x00176DC8
		public QilUnary Descendant(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Descendant, child);
			qilUnary.XmlType = this._typeCheck.CheckDescendant(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034DC RID: 13532 RVA: 0x001781F4 File Offset: 0x00176DF4
		public QilUnary DescendantOrSelf(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.DescendantOrSelf, child);
			qilUnary.XmlType = this._typeCheck.CheckDescendantOrSelf(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034DD RID: 13533 RVA: 0x00178220 File Offset: 0x00176E20
		public QilUnary Ancestor(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Ancestor, child);
			qilUnary.XmlType = this._typeCheck.CheckAncestor(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034DE RID: 13534 RVA: 0x0017824C File Offset: 0x00176E4C
		public QilUnary AncestorOrSelf(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.AncestorOrSelf, child);
			qilUnary.XmlType = this._typeCheck.CheckAncestorOrSelf(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x00178278 File Offset: 0x00176E78
		public QilUnary Preceding(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.Preceding, child);
			qilUnary.XmlType = this._typeCheck.CheckPreceding(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x001782A4 File Offset: 0x00176EA4
		public QilUnary FollowingSibling(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.FollowingSibling, child);
			qilUnary.XmlType = this._typeCheck.CheckFollowingSibling(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x001782D0 File Offset: 0x00176ED0
		public QilUnary PrecedingSibling(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.PrecedingSibling, child);
			qilUnary.XmlType = this._typeCheck.CheckPrecedingSibling(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x001782FC File Offset: 0x00176EFC
		public QilBinary NodeRange(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.NodeRange, left, right);
			qilBinary.XmlType = this._typeCheck.CheckNodeRange(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x00178328 File Offset: 0x00176F28
		public QilBinary Deref(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.Deref, left, right);
			qilBinary.XmlType = this._typeCheck.CheckDeref(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x00178354 File Offset: 0x00176F54
		public QilBinary ElementCtor(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.ElementCtor, left, right);
			qilBinary.XmlType = this._typeCheck.CheckElementCtor(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x00178380 File Offset: 0x00176F80
		public QilBinary AttributeCtor(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.AttributeCtor, left, right);
			qilBinary.XmlType = this._typeCheck.CheckAttributeCtor(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x001783AC File Offset: 0x00176FAC
		public QilUnary CommentCtor(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.CommentCtor, child);
			qilUnary.XmlType = this._typeCheck.CheckCommentCtor(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x001783D8 File Offset: 0x00176FD8
		public QilBinary PICtor(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.PICtor, left, right);
			qilBinary.XmlType = this._typeCheck.CheckPICtor(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x00178404 File Offset: 0x00177004
		public QilUnary TextCtor(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.TextCtor, child);
			qilUnary.XmlType = this._typeCheck.CheckTextCtor(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x00178430 File Offset: 0x00177030
		public QilUnary RawTextCtor(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.RawTextCtor, child);
			qilUnary.XmlType = this._typeCheck.CheckRawTextCtor(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x0017845C File Offset: 0x0017705C
		public QilUnary DocumentCtor(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.DocumentCtor, child);
			qilUnary.XmlType = this._typeCheck.CheckDocumentCtor(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x00178488 File Offset: 0x00177088
		public QilBinary NamespaceDecl(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.NamespaceDecl, left, right);
			qilBinary.XmlType = this._typeCheck.CheckNamespaceDecl(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x001784B4 File Offset: 0x001770B4
		public QilBinary RtfCtor(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.RtfCtor, left, right);
			qilBinary.XmlType = this._typeCheck.CheckRtfCtor(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x001784E0 File Offset: 0x001770E0
		public QilUnary NameOf(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.NameOf, child);
			qilUnary.XmlType = this._typeCheck.CheckNameOf(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x0017850C File Offset: 0x0017710C
		public QilUnary LocalNameOf(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.LocalNameOf, child);
			qilUnary.XmlType = this._typeCheck.CheckLocalNameOf(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x00178538 File Offset: 0x00177138
		public QilUnary NamespaceUriOf(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.NamespaceUriOf, child);
			qilUnary.XmlType = this._typeCheck.CheckNamespaceUriOf(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x00178564 File Offset: 0x00177164
		public QilUnary PrefixOf(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.PrefixOf, child);
			qilUnary.XmlType = this._typeCheck.CheckPrefixOf(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x00178590 File Offset: 0x00177190
		public QilTargetType TypeAssert(QilNode source, QilNode targetType)
		{
			QilTargetType qilTargetType = new QilTargetType(QilNodeType.TypeAssert, source, targetType);
			qilTargetType.XmlType = this._typeCheck.CheckTypeAssert(qilTargetType);
			return qilTargetType;
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x001785BC File Offset: 0x001771BC
		public QilTargetType IsType(QilNode source, QilNode targetType)
		{
			QilTargetType qilTargetType = new QilTargetType(QilNodeType.IsType, source, targetType);
			qilTargetType.XmlType = this._typeCheck.CheckIsType(qilTargetType);
			return qilTargetType;
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x001785E8 File Offset: 0x001771E8
		public QilUnary IsEmpty(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.IsEmpty, child);
			qilUnary.XmlType = this._typeCheck.CheckIsEmpty(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x00178614 File Offset: 0x00177214
		public QilUnary XPathNodeValue(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.XPathNodeValue, child);
			qilUnary.XmlType = this._typeCheck.CheckXPathNodeValue(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x00178640 File Offset: 0x00177240
		public QilUnary XPathFollowing(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.XPathFollowing, child);
			qilUnary.XmlType = this._typeCheck.CheckXPathFollowing(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x0017866C File Offset: 0x0017726C
		public QilUnary XPathPreceding(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.XPathPreceding, child);
			qilUnary.XmlType = this._typeCheck.CheckXPathPreceding(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x00178698 File Offset: 0x00177298
		public QilUnary XPathNamespace(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.XPathNamespace, child);
			qilUnary.XmlType = this._typeCheck.CheckXPathNamespace(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x001786C4 File Offset: 0x001772C4
		public QilUnary XsltGenerateId(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.XsltGenerateId, child);
			qilUnary.XmlType = this._typeCheck.CheckXsltGenerateId(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x001786F0 File Offset: 0x001772F0
		public QilInvokeLateBound XsltInvokeLateBound(QilNode name, QilNode arguments)
		{
			QilInvokeLateBound qilInvokeLateBound = new QilInvokeLateBound(QilNodeType.XsltInvokeLateBound, name, arguments);
			qilInvokeLateBound.XmlType = this._typeCheck.CheckXsltInvokeLateBound(qilInvokeLateBound);
			return qilInvokeLateBound;
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x0017871C File Offset: 0x0017731C
		public QilInvokeEarlyBound XsltInvokeEarlyBound(QilNode name, QilNode clrMethod, QilNode arguments, XmlQueryType xmlType)
		{
			QilInvokeEarlyBound qilInvokeEarlyBound = new QilInvokeEarlyBound(QilNodeType.XsltInvokeEarlyBound, name, clrMethod, arguments, xmlType);
			qilInvokeEarlyBound.XmlType = this._typeCheck.CheckXsltInvokeEarlyBound(qilInvokeEarlyBound);
			return qilInvokeEarlyBound;
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x0017874C File Offset: 0x0017734C
		public QilBinary XsltCopy(QilNode left, QilNode right)
		{
			QilBinary qilBinary = new QilBinary(QilNodeType.XsltCopy, left, right);
			qilBinary.XmlType = this._typeCheck.CheckXsltCopy(qilBinary);
			return qilBinary;
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x00178778 File Offset: 0x00177378
		public QilUnary XsltCopyOf(QilNode child)
		{
			QilUnary qilUnary = new QilUnary(QilNodeType.XsltCopyOf, child);
			qilUnary.XmlType = this._typeCheck.CheckXsltCopyOf(qilUnary);
			return qilUnary;
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x001787A4 File Offset: 0x001773A4
		public QilTargetType XsltConvert(QilNode source, QilNode targetType)
		{
			QilTargetType qilTargetType = new QilTargetType(QilNodeType.XsltConvert, source, targetType);
			qilTargetType.XmlType = this._typeCheck.CheckXsltConvert(qilTargetType);
			return qilTargetType;
		}

		// Token: 0x04001D7F RID: 7551
		private readonly QilTypeChecker _typeCheck;
	}
}
