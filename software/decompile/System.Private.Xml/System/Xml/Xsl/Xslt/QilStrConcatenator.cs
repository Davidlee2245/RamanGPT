using System;
using System.Text;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000425 RID: 1061
	internal class QilStrConcatenator
	{
		// Token: 0x06002B8C RID: 11148 RVA: 0x00150478 File Offset: 0x0014F078
		public QilStrConcatenator(XPathQilFactory f)
		{
			this._f = f;
			this._builder = new StringBuilder();
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x00150492 File Offset: 0x0014F092
		public void Reset()
		{
			this._inUse = true;
			this._builder.Length = 0;
			this._concat = null;
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x001504B0 File Offset: 0x0014F0B0
		private void FlushBuilder()
		{
			if (this._concat == null)
			{
				this._concat = this._f.BaseFactory.Sequence();
			}
			if (this._builder.Length != 0)
			{
				this._concat.Add(this._f.String(this._builder.ToString()));
				this._builder.Length = 0;
			}
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x00150515 File Offset: 0x0014F115
		public void Append(string value)
		{
			this._builder.Append(value);
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x00150524 File Offset: 0x0014F124
		public void Append(char value)
		{
			this._builder.Append(value);
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x00150533 File Offset: 0x0014F133
		public void Append(QilNode value)
		{
			if (value != null)
			{
				if (value.NodeType == QilNodeType.LiteralString)
				{
					this._builder.Append((QilLiteral)value);
					return;
				}
				this.FlushBuilder();
				this._concat.Add(value);
			}
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x0015056C File Offset: 0x0014F16C
		public QilNode ToQil()
		{
			this._inUse = false;
			if (this._concat == null)
			{
				return this._f.String(this._builder.ToString());
			}
			this.FlushBuilder();
			return this._f.StrConcat(this._concat);
		}

		// Token: 0x0400187C RID: 6268
		private readonly XPathQilFactory _f;

		// Token: 0x0400187D RID: 6269
		private readonly StringBuilder _builder;

		// Token: 0x0400187E RID: 6270
		private QilList _concat;

		// Token: 0x0400187F RID: 6271
		private bool _inUse;
	}
}
