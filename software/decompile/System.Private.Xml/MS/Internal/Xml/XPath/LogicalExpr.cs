using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200002D RID: 45
	internal sealed class LogicalExpr : ValueQuery
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00072565 File Offset: 0x00071165
		public LogicalExpr(Operator.Op op, Query opnd1, Query opnd2)
		{
			this._op = op;
			this._opnd1 = opnd1;
			this._opnd2 = opnd2;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00072582 File Offset: 0x00071182
		private LogicalExpr(LogicalExpr other) : base(other)
		{
			this._op = other._op;
			this._opnd1 = Query.Clone(other._opnd1);
			this._opnd2 = Query.Clone(other._opnd2);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000725B9 File Offset: 0x000711B9
		public override void SetXsltContext(XsltContext context)
		{
			this._opnd1.SetXsltContext(context);
			this._opnd2.SetXsltContext(context);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000725D4 File Offset: 0x000711D4
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			Operator.Op op = this._op;
			object obj = this._opnd1.Evaluate(nodeIterator);
			object obj2 = this._opnd2.Evaluate(nodeIterator);
			int num = (int)base.GetXPathType(obj);
			int num2 = (int)base.GetXPathType(obj2);
			if (num < num2)
			{
				op = Operator.InvertOperator(op);
				object obj3 = obj;
				obj = obj2;
				obj2 = obj3;
				int num3 = num;
				num = num2;
				num2 = num3;
			}
			LogicalExpr.cmpXslt cmpXslt;
			if (op == Operator.Op.EQ || op == Operator.Op.NE)
			{
				cmpXslt = LogicalExpr.s_CompXsltE[num][num2];
			}
			else
			{
				cmpXslt = LogicalExpr.s_CompXsltO[num][num2];
			}
			return cmpXslt(op, obj, obj2);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00072664 File Offset: 0x00071264
		private static bool cmpQueryQueryE(Operator.Op op, object val1, object val2)
		{
			bool flag = op == Operator.Op.EQ;
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val1);
			LogicalExpr.NodeSet nodeSet2 = new LogicalExpr.NodeSet(val2);
			IL_15:
			while (nodeSet.MoveNext())
			{
				if (!nodeSet2.MoveNext())
				{
					return false;
				}
				string value = nodeSet.Value;
				while (value == nodeSet2.Value != flag)
				{
					if (!nodeSet2.MoveNext())
					{
						nodeSet2.Reset();
						goto IL_15;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000726C8 File Offset: 0x000712C8
		private static bool cmpQueryQueryO(Operator.Op op, object val1, object val2)
		{
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val1);
			LogicalExpr.NodeSet nodeSet2 = new LogicalExpr.NodeSet(val2);
			IL_10:
			while (nodeSet.MoveNext())
			{
				if (!nodeSet2.MoveNext())
				{
					return false;
				}
				double n = NumberFunctions.Number(nodeSet.Value);
				while (!LogicalExpr.cmpNumberNumber(op, n, NumberFunctions.Number(nodeSet2.Value)))
				{
					if (!nodeSet2.MoveNext())
					{
						nodeSet2.Reset();
						goto IL_10;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00072730 File Offset: 0x00071330
		private static bool cmpQueryNumber(Operator.Op op, object val1, object val2)
		{
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val1);
			double n = (double)val2;
			while (nodeSet.MoveNext())
			{
				if (LogicalExpr.cmpNumberNumber(op, NumberFunctions.Number(nodeSet.Value), n))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00072770 File Offset: 0x00071370
		private static bool cmpQueryStringE(Operator.Op op, object val1, object val2)
		{
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val1);
			string n = (string)val2;
			while (nodeSet.MoveNext())
			{
				if (LogicalExpr.cmpStringStringE(op, nodeSet.Value, n))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000727AC File Offset: 0x000713AC
		private static bool cmpQueryStringO(Operator.Op op, object val1, object val2)
		{
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val1);
			double n = NumberFunctions.Number((string)val2);
			while (nodeSet.MoveNext())
			{
				if (LogicalExpr.cmpNumberNumberO(op, NumberFunctions.Number(nodeSet.Value), n))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000727F0 File Offset: 0x000713F0
		private static bool cmpRtfQueryE(Operator.Op op, object val1, object val2)
		{
			string n = LogicalExpr.Rtf(val1);
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val2);
			while (nodeSet.MoveNext())
			{
				if (LogicalExpr.cmpStringStringE(op, n, nodeSet.Value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0007282C File Offset: 0x0007142C
		private static bool cmpRtfQueryO(Operator.Op op, object val1, object val2)
		{
			double n = NumberFunctions.Number(LogicalExpr.Rtf(val1));
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val2);
			while (nodeSet.MoveNext())
			{
				if (LogicalExpr.cmpNumberNumberO(op, n, NumberFunctions.Number(nodeSet.Value)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00072870 File Offset: 0x00071470
		private static bool cmpQueryBoolE(Operator.Op op, object val1, object val2)
		{
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val1);
			bool n = nodeSet.MoveNext();
			bool n2 = (bool)val2;
			return LogicalExpr.cmpBoolBoolE(op, n, n2);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0007289C File Offset: 0x0007149C
		private static bool cmpQueryBoolO(Operator.Op op, object val1, object val2)
		{
			LogicalExpr.NodeSet nodeSet = new LogicalExpr.NodeSet(val1);
			double n = nodeSet.MoveNext() ? 1.0 : 0.0;
			double n2 = NumberFunctions.Number((bool)val2);
			return LogicalExpr.cmpNumberNumberO(op, n, n2);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000728E3 File Offset: 0x000714E3
		private static bool cmpBoolBoolE(Operator.Op op, bool n1, bool n2)
		{
			return op == Operator.Op.EQ == (n1 == n2);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000728F0 File Offset: 0x000714F0
		private static bool cmpBoolBoolE(Operator.Op op, object val1, object val2)
		{
			bool n = (bool)val1;
			bool n2 = (bool)val2;
			return LogicalExpr.cmpBoolBoolE(op, n, n2);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00072914 File Offset: 0x00071514
		private static bool cmpBoolBoolO(Operator.Op op, object val1, object val2)
		{
			double n = NumberFunctions.Number((bool)val1);
			double n2 = NumberFunctions.Number((bool)val2);
			return LogicalExpr.cmpNumberNumberO(op, n, n2);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00072944 File Offset: 0x00071544
		private static bool cmpBoolNumberE(Operator.Op op, object val1, object val2)
		{
			bool n = (bool)val1;
			bool n2 = BooleanFunctions.toBoolean((double)val2);
			return LogicalExpr.cmpBoolBoolE(op, n, n2);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0007296C File Offset: 0x0007156C
		private static bool cmpBoolNumberO(Operator.Op op, object val1, object val2)
		{
			double n = NumberFunctions.Number((bool)val1);
			double n2 = (double)val2;
			return LogicalExpr.cmpNumberNumberO(op, n, n2);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00072994 File Offset: 0x00071594
		private static bool cmpBoolStringE(Operator.Op op, object val1, object val2)
		{
			bool n = (bool)val1;
			bool n2 = BooleanFunctions.toBoolean((string)val2);
			return LogicalExpr.cmpBoolBoolE(op, n, n2);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000729BC File Offset: 0x000715BC
		private static bool cmpRtfBoolE(Operator.Op op, object val1, object val2)
		{
			bool n = BooleanFunctions.toBoolean(LogicalExpr.Rtf(val1));
			bool n2 = (bool)val2;
			return LogicalExpr.cmpBoolBoolE(op, n, n2);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000729E4 File Offset: 0x000715E4
		private static bool cmpBoolStringO(Operator.Op op, object val1, object val2)
		{
			return LogicalExpr.cmpNumberNumberO(op, NumberFunctions.Number((bool)val1), NumberFunctions.Number((string)val2));
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00072A02 File Offset: 0x00071602
		private static bool cmpRtfBoolO(Operator.Op op, object val1, object val2)
		{
			return LogicalExpr.cmpNumberNumberO(op, NumberFunctions.Number(LogicalExpr.Rtf(val1)), NumberFunctions.Number((bool)val2));
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00072A20 File Offset: 0x00071620
		private static bool cmpNumberNumber(Operator.Op op, double n1, double n2)
		{
			switch (op)
			{
			case Operator.Op.EQ:
				return n1 == n2;
			case Operator.Op.NE:
				return n1 != n2;
			case Operator.Op.LT:
				return n1 < n2;
			case Operator.Op.LE:
				return n1 <= n2;
			case Operator.Op.GT:
				return n1 > n2;
			case Operator.Op.GE:
				return n1 >= n2;
			default:
				return false;
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00072A77 File Offset: 0x00071677
		private static bool cmpNumberNumberO(Operator.Op op, double n1, double n2)
		{
			switch (op)
			{
			case Operator.Op.LT:
				return n1 < n2;
			case Operator.Op.LE:
				return n1 <= n2;
			case Operator.Op.GT:
				return n1 > n2;
			case Operator.Op.GE:
				return n1 >= n2;
			default:
				return false;
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00072AB0 File Offset: 0x000716B0
		private static bool cmpNumberNumber(Operator.Op op, object val1, object val2)
		{
			double n = (double)val1;
			double n2 = (double)val2;
			return LogicalExpr.cmpNumberNumber(op, n, n2);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00072AD4 File Offset: 0x000716D4
		private static bool cmpStringNumber(Operator.Op op, object val1, object val2)
		{
			double n = (double)val2;
			double n2 = NumberFunctions.Number((string)val1);
			return LogicalExpr.cmpNumberNumber(op, n2, n);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00072AFC File Offset: 0x000716FC
		private static bool cmpRtfNumber(Operator.Op op, object val1, object val2)
		{
			double n = (double)val2;
			double n2 = NumberFunctions.Number(LogicalExpr.Rtf(val1));
			return LogicalExpr.cmpNumberNumber(op, n2, n);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00072B24 File Offset: 0x00071724
		private static bool cmpStringStringE(Operator.Op op, string n1, string n2)
		{
			return op == Operator.Op.EQ == (n1 == n2);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00072B34 File Offset: 0x00071734
		private static bool cmpStringStringE(Operator.Op op, object val1, object val2)
		{
			string n = (string)val1;
			string n2 = (string)val2;
			return LogicalExpr.cmpStringStringE(op, n, n2);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00072B58 File Offset: 0x00071758
		private static bool cmpRtfStringE(Operator.Op op, object val1, object val2)
		{
			string n = LogicalExpr.Rtf(val1);
			string n2 = (string)val2;
			return LogicalExpr.cmpStringStringE(op, n, n2);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00072B7C File Offset: 0x0007177C
		private static bool cmpRtfRtfE(Operator.Op op, object val1, object val2)
		{
			string n = LogicalExpr.Rtf(val1);
			string n2 = LogicalExpr.Rtf(val2);
			return LogicalExpr.cmpStringStringE(op, n, n2);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00072BA0 File Offset: 0x000717A0
		private static bool cmpStringStringO(Operator.Op op, object val1, object val2)
		{
			double n = NumberFunctions.Number((string)val1);
			double n2 = NumberFunctions.Number((string)val2);
			return LogicalExpr.cmpNumberNumberO(op, n, n2);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00072BD0 File Offset: 0x000717D0
		private static bool cmpRtfStringO(Operator.Op op, object val1, object val2)
		{
			double n = NumberFunctions.Number(LogicalExpr.Rtf(val1));
			double n2 = NumberFunctions.Number((string)val2);
			return LogicalExpr.cmpNumberNumberO(op, n, n2);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00072C00 File Offset: 0x00071800
		private static bool cmpRtfRtfO(Operator.Op op, object val1, object val2)
		{
			double n = NumberFunctions.Number(LogicalExpr.Rtf(val1));
			double n2 = NumberFunctions.Number(LogicalExpr.Rtf(val2));
			return LogicalExpr.cmpNumberNumberO(op, n, n2);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00072C2D File Offset: 0x0007182D
		public override XPathNodeIterator Clone()
		{
			return new LogicalExpr(this);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00072C35 File Offset: 0x00071835
		private static string Rtf(object o)
		{
			return ((XPathNavigator)o).Value;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000705DA File Offset: 0x0006F1DA
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.Boolean;
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00072C44 File Offset: 0x00071844
		// Note: this type is marked as 'beforefieldinit'.
		static LogicalExpr()
		{
			LogicalExpr.cmpXslt[][] array = new LogicalExpr.cmpXslt[5][];
			int num = 0;
			LogicalExpr.cmpXslt[] array2 = new LogicalExpr.cmpXslt[5];
			array2[0] = new LogicalExpr.cmpXslt(LogicalExpr.cmpNumberNumber);
			array[num] = array2;
			int num2 = 1;
			LogicalExpr.cmpXslt[] array3 = new LogicalExpr.cmpXslt[5];
			array3[0] = new LogicalExpr.cmpXslt(LogicalExpr.cmpStringNumber);
			array3[1] = new LogicalExpr.cmpXslt(LogicalExpr.cmpStringStringE);
			array[num2] = array3;
			int num3 = 2;
			LogicalExpr.cmpXslt[] array4 = new LogicalExpr.cmpXslt[5];
			array4[0] = new LogicalExpr.cmpXslt(LogicalExpr.cmpBoolNumberE);
			array4[1] = new LogicalExpr.cmpXslt(LogicalExpr.cmpBoolStringE);
			array4[2] = new LogicalExpr.cmpXslt(LogicalExpr.cmpBoolBoolE);
			array[num3] = array4;
			int num4 = 3;
			LogicalExpr.cmpXslt[] array5 = new LogicalExpr.cmpXslt[5];
			array5[0] = new LogicalExpr.cmpXslt(LogicalExpr.cmpQueryNumber);
			array5[1] = new LogicalExpr.cmpXslt(LogicalExpr.cmpQueryStringE);
			array5[2] = new LogicalExpr.cmpXslt(LogicalExpr.cmpQueryBoolE);
			array5[3] = new LogicalExpr.cmpXslt(LogicalExpr.cmpQueryQueryE);
			array[num4] = array5;
			array[4] = new LogicalExpr.cmpXslt[]
			{
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfNumber),
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfStringE),
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfBoolE),
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfQueryE),
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfRtfE)
			};
			LogicalExpr.s_CompXsltE = array;
			LogicalExpr.cmpXslt[][] array6 = new LogicalExpr.cmpXslt[5][];
			int num5 = 0;
			LogicalExpr.cmpXslt[] array7 = new LogicalExpr.cmpXslt[5];
			array7[0] = new LogicalExpr.cmpXslt(LogicalExpr.cmpNumberNumber);
			array6[num5] = array7;
			int num6 = 1;
			LogicalExpr.cmpXslt[] array8 = new LogicalExpr.cmpXslt[5];
			array8[0] = new LogicalExpr.cmpXslt(LogicalExpr.cmpStringNumber);
			array8[1] = new LogicalExpr.cmpXslt(LogicalExpr.cmpStringStringO);
			array6[num6] = array8;
			int num7 = 2;
			LogicalExpr.cmpXslt[] array9 = new LogicalExpr.cmpXslt[5];
			array9[0] = new LogicalExpr.cmpXslt(LogicalExpr.cmpBoolNumberO);
			array9[1] = new LogicalExpr.cmpXslt(LogicalExpr.cmpBoolStringO);
			array9[2] = new LogicalExpr.cmpXslt(LogicalExpr.cmpBoolBoolO);
			array6[num7] = array9;
			int num8 = 3;
			LogicalExpr.cmpXslt[] array10 = new LogicalExpr.cmpXslt[5];
			array10[0] = new LogicalExpr.cmpXslt(LogicalExpr.cmpQueryNumber);
			array10[1] = new LogicalExpr.cmpXslt(LogicalExpr.cmpQueryStringO);
			array10[2] = new LogicalExpr.cmpXslt(LogicalExpr.cmpQueryBoolO);
			array10[3] = new LogicalExpr.cmpXslt(LogicalExpr.cmpQueryQueryO);
			array6[num8] = array10;
			array6[4] = new LogicalExpr.cmpXslt[]
			{
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfNumber),
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfStringO),
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfBoolO),
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfQueryO),
				new LogicalExpr.cmpXslt(LogicalExpr.cmpRtfRtfO)
			};
			LogicalExpr.s_CompXsltO = array6;
		}

		// Token: 0x04000083 RID: 131
		private readonly Operator.Op _op;

		// Token: 0x04000084 RID: 132
		private readonly Query _opnd1;

		// Token: 0x04000085 RID: 133
		private readonly Query _opnd2;

		// Token: 0x04000086 RID: 134
		private static readonly LogicalExpr.cmpXslt[][] s_CompXsltE;

		// Token: 0x04000087 RID: 135
		private static readonly LogicalExpr.cmpXslt[][] s_CompXsltO;

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x06000131 RID: 305
		private delegate bool cmpXslt(Operator.Op op, object val1, object val2);

		// Token: 0x0200002F RID: 47
		private struct NodeSet
		{
			// Token: 0x06000132 RID: 306 RVA: 0x00072E83 File Offset: 0x00071A83
			public NodeSet(object opnd)
			{
				this._opnd = (Query)opnd;
				this._current = null;
			}

			// Token: 0x06000133 RID: 307 RVA: 0x00072E98 File Offset: 0x00071A98
			public bool MoveNext()
			{
				this._current = this._opnd.Advance();
				return this._current != null;
			}

			// Token: 0x06000134 RID: 308 RVA: 0x00072EB4 File Offset: 0x00071AB4
			public void Reset()
			{
				this._opnd.Reset();
			}

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x06000135 RID: 309 RVA: 0x00072EC1 File Offset: 0x00071AC1
			public string Value
			{
				get
				{
					return this._current.Value;
				}
			}

			// Token: 0x04000088 RID: 136
			private readonly Query _opnd;

			// Token: 0x04000089 RID: 137
			private XPathNavigator _current;
		}
	}
}
