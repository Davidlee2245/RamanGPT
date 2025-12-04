using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000025 RID: 37
	internal class Function : AstNode
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x0007209C File Offset: 0x00070C9C
		public Function(Function.FunctionType ftype, List<AstNode> argumentList)
		{
			this._functionType = ftype;
			this._argumentList = new List<AstNode>(argumentList);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000720B7 File Offset: 0x00070CB7
		public Function(string prefix, string name, List<AstNode> argumentList)
		{
			this._functionType = Function.FunctionType.FuncUserDefined;
			this._prefix = prefix;
			this._name = name;
			this._argumentList = new List<AstNode>(argumentList);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000720E1 File Offset: 0x00070CE1
		public Function(Function.FunctionType ftype, AstNode arg)
		{
			this._functionType = ftype;
			this._argumentList = new List<AstNode>();
			this._argumentList.Add(arg);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00072107 File Offset: 0x00070D07
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Function;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000DB RID: 219 RVA: 0x0007210A File Offset: 0x00070D0A
		public override XPathResultType ReturnType
		{
			get
			{
				return Function.ReturnTypes[(int)this._functionType];
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00072118 File Offset: 0x00070D18
		public Function.FunctionType TypeOfFunction
		{
			get
			{
				return this._functionType;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00072120 File Offset: 0x00070D20
		public List<AstNode> ArgumentList
		{
			get
			{
				return this._argumentList;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00072128 File Offset: 0x00070D28
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00072130 File Offset: 0x00070D30
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x04000056 RID: 86
		private readonly Function.FunctionType _functionType;

		// Token: 0x04000057 RID: 87
		private readonly List<AstNode> _argumentList;

		// Token: 0x04000058 RID: 88
		private readonly string _name;

		// Token: 0x04000059 RID: 89
		private readonly string _prefix;

		// Token: 0x0400005A RID: 90
		internal static XPathResultType[] ReturnTypes = new XPathResultType[]
		{
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.NodeSet,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.Boolean,
			XPathResultType.Number,
			XPathResultType.Boolean,
			XPathResultType.Boolean,
			XPathResultType.Boolean,
			XPathResultType.String,
			XPathResultType.Boolean,
			XPathResultType.Boolean,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.Number,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.Boolean,
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.Any
		};

		// Token: 0x02000026 RID: 38
		public enum FunctionType
		{
			// Token: 0x0400005C RID: 92
			FuncLast,
			// Token: 0x0400005D RID: 93
			FuncPosition,
			// Token: 0x0400005E RID: 94
			FuncCount,
			// Token: 0x0400005F RID: 95
			FuncID,
			// Token: 0x04000060 RID: 96
			FuncLocalName,
			// Token: 0x04000061 RID: 97
			FuncNameSpaceUri,
			// Token: 0x04000062 RID: 98
			FuncName,
			// Token: 0x04000063 RID: 99
			FuncString,
			// Token: 0x04000064 RID: 100
			FuncBoolean,
			// Token: 0x04000065 RID: 101
			FuncNumber,
			// Token: 0x04000066 RID: 102
			FuncTrue,
			// Token: 0x04000067 RID: 103
			FuncFalse,
			// Token: 0x04000068 RID: 104
			FuncNot,
			// Token: 0x04000069 RID: 105
			FuncConcat,
			// Token: 0x0400006A RID: 106
			FuncStartsWith,
			// Token: 0x0400006B RID: 107
			FuncContains,
			// Token: 0x0400006C RID: 108
			FuncSubstringBefore,
			// Token: 0x0400006D RID: 109
			FuncSubstringAfter,
			// Token: 0x0400006E RID: 110
			FuncSubstring,
			// Token: 0x0400006F RID: 111
			FuncStringLength,
			// Token: 0x04000070 RID: 112
			FuncNormalize,
			// Token: 0x04000071 RID: 113
			FuncTranslate,
			// Token: 0x04000072 RID: 114
			FuncLang,
			// Token: 0x04000073 RID: 115
			FuncSum,
			// Token: 0x04000074 RID: 116
			FuncFloor,
			// Token: 0x04000075 RID: 117
			FuncCeiling,
			// Token: 0x04000076 RID: 118
			FuncRound,
			// Token: 0x04000077 RID: 119
			FuncUserDefined
		}
	}
}
