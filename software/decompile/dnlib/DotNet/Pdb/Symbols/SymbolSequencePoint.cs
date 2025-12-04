using System;
using System.Diagnostics;
using System.Text;

namespace dnlib.DotNet.Pdb.Symbols
{
	// Token: 0x0200020B RID: 523
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public struct SymbolSequencePoint
	{
		// Token: 0x06001A3A RID: 6714 RVA: 0x000517A4 File Offset: 0x0004F9A4
		private readonly string GetDebuggerString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.Line == 16707566 && this.EndLine == 16707566)
			{
				stringBuilder.Append("<hidden>");
			}
			else
			{
				stringBuilder.Append("(");
				stringBuilder.Append(this.Line);
				stringBuilder.Append(",");
				stringBuilder.Append(this.Column);
				stringBuilder.Append(")-(");
				stringBuilder.Append(this.EndLine);
				stringBuilder.Append(",");
				stringBuilder.Append(this.EndColumn);
				stringBuilder.Append(")");
			}
			stringBuilder.Append(": ");
			stringBuilder.Append(this.Document.URL);
			return stringBuilder.ToString();
		}

		// Token: 0x04000971 RID: 2417
		public int Offset;

		// Token: 0x04000972 RID: 2418
		public SymbolDocument Document;

		// Token: 0x04000973 RID: 2419
		public int Line;

		// Token: 0x04000974 RID: 2420
		public int Column;

		// Token: 0x04000975 RID: 2421
		public int EndLine;

		// Token: 0x04000976 RID: 2422
		public int EndColumn;
	}
}
