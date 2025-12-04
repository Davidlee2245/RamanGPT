using System;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004C6 RID: 1222
	internal enum LexKind
	{
		// Token: 0x04001B89 RID: 7049
		Unknown,
		// Token: 0x04001B8A RID: 7050
		Or,
		// Token: 0x04001B8B RID: 7051
		And,
		// Token: 0x04001B8C RID: 7052
		Eq,
		// Token: 0x04001B8D RID: 7053
		Ne,
		// Token: 0x04001B8E RID: 7054
		Lt,
		// Token: 0x04001B8F RID: 7055
		Le,
		// Token: 0x04001B90 RID: 7056
		Gt,
		// Token: 0x04001B91 RID: 7057
		Ge,
		// Token: 0x04001B92 RID: 7058
		Plus,
		// Token: 0x04001B93 RID: 7059
		Minus,
		// Token: 0x04001B94 RID: 7060
		Multiply,
		// Token: 0x04001B95 RID: 7061
		Divide,
		// Token: 0x04001B96 RID: 7062
		Modulo,
		// Token: 0x04001B97 RID: 7063
		UnaryMinus,
		// Token: 0x04001B98 RID: 7064
		Union,
		// Token: 0x04001B99 RID: 7065
		LastOperator = 15,
		// Token: 0x04001B9A RID: 7066
		DotDot,
		// Token: 0x04001B9B RID: 7067
		ColonColon,
		// Token: 0x04001B9C RID: 7068
		SlashSlash,
		// Token: 0x04001B9D RID: 7069
		Number,
		// Token: 0x04001B9E RID: 7070
		Axis,
		// Token: 0x04001B9F RID: 7071
		Name,
		// Token: 0x04001BA0 RID: 7072
		String,
		// Token: 0x04001BA1 RID: 7073
		Eof,
		// Token: 0x04001BA2 RID: 7074
		FirstStringable = 21,
		// Token: 0x04001BA3 RID: 7075
		LastNonChar = 23,
		// Token: 0x04001BA4 RID: 7076
		LParens = 40,
		// Token: 0x04001BA5 RID: 7077
		RParens,
		// Token: 0x04001BA6 RID: 7078
		LBracket = 91,
		// Token: 0x04001BA7 RID: 7079
		RBracket = 93,
		// Token: 0x04001BA8 RID: 7080
		Dot = 46,
		// Token: 0x04001BA9 RID: 7081
		At = 64,
		// Token: 0x04001BAA RID: 7082
		Comma = 44,
		// Token: 0x04001BAB RID: 7083
		Star = 42,
		// Token: 0x04001BAC RID: 7084
		Slash = 47,
		// Token: 0x04001BAD RID: 7085
		Dollar = 36,
		// Token: 0x04001BAE RID: 7086
		RBrace = 125
	}
}
