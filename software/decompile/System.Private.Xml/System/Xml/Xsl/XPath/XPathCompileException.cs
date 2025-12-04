using System;
using System.Runtime.Serialization;
using System.Text;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004C1 RID: 1217
	[Serializable]
	internal class XPathCompileException : XslLoadException
	{
		// Token: 0x060030FB RID: 12539 RVA: 0x0016B0F9 File Offset: 0x00169CF9
		internal XPathCompileException(string queryString, int startChar, int endChar, string resId, params string[] args) : base(resId, args)
		{
			this.queryString = queryString;
			this.startChar = startChar;
			this.endChar = endChar;
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x0016B11A File Offset: 0x00169D1A
		internal XPathCompileException(string resId, params string[] args) : base(resId, args)
		{
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x0016B124 File Offset: 0x00169D24
		internal XPathCompileException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.queryString = (string)info.GetValue("QueryString", typeof(string));
			this.startChar = (int)info.GetValue("StartChar", typeof(int));
			this.endChar = (int)info.GetValue("EndChar", typeof(int));
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0016B199 File Offset: 0x00169D99
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("QueryString", this.queryString);
			info.AddValue("StartChar", this.startChar);
			info.AddValue("EndChar", this.endChar);
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x0016B1D8 File Offset: 0x00169DD8
		private static void AppendTrimmed(StringBuilder sb, string value, int startIndex, int count, XPathCompileException.TrimType trimType)
		{
			if (count <= 32)
			{
				sb.Append(value, startIndex, count);
				return;
			}
			switch (trimType)
			{
			case XPathCompileException.TrimType.Left:
				sb.Append("...");
				sb.Append(value, startIndex + count - 32, 32);
				return;
			case XPathCompileException.TrimType.Right:
				sb.Append(value, startIndex, 32);
				sb.Append("...");
				return;
			case XPathCompileException.TrimType.Middle:
				sb.Append(value, startIndex, 16);
				sb.Append("...");
				sb.Append(value, startIndex + count - 16, 16);
				return;
			default:
				return;
			}
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x0016B268 File Offset: 0x00169E68
		internal string MarkOutError()
		{
			if (this.queryString == null || this.queryString.Trim(' ').Length == 0)
			{
				return null;
			}
			int num = this.endChar - this.startChar;
			StringBuilder stringBuilder = new StringBuilder();
			XPathCompileException.AppendTrimmed(stringBuilder, this.queryString, 0, this.startChar, XPathCompileException.TrimType.Left);
			if (num > 0)
			{
				stringBuilder.Append(" -->");
				XPathCompileException.AppendTrimmed(stringBuilder, this.queryString, this.startChar, num, XPathCompileException.TrimType.Middle);
			}
			stringBuilder.Append("<-- ");
			XPathCompileException.AppendTrimmed(stringBuilder, this.queryString, this.endChar, this.queryString.Length - this.endChar, XPathCompileException.TrimType.Right);
			return stringBuilder.ToString();
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x0016B318 File Offset: 0x00169F18
		internal override string FormatDetailedMessage()
		{
			string text = this.Message;
			string text2 = this.MarkOutError();
			if (text2 != null && text2.Length > 0)
			{
				if (text.Length > 0)
				{
					text += Environment.NewLine;
				}
				text += text2;
			}
			return text;
		}

		// Token: 0x04001B5B RID: 7003
		public string queryString;

		// Token: 0x04001B5C RID: 7004
		public int startChar;

		// Token: 0x04001B5D RID: 7005
		public int endChar;

		// Token: 0x020004C2 RID: 1218
		private enum TrimType
		{
			// Token: 0x04001B5F RID: 7007
			Left,
			// Token: 0x04001B60 RID: 7008
			Right,
			// Token: 0x04001B61 RID: 7009
			Middle
		}
	}
}
