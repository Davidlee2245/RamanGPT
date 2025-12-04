using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x0200008E RID: 142
	internal class HtmlEncodedRawTextWriterIndent : HtmlEncodedRawTextWriter
	{
		// Token: 0x060008D7 RID: 2263 RVA: 0x00087D65 File Offset: 0x00086965
		public HtmlEncodedRawTextWriterIndent(TextWriter writer, XmlWriterSettings settings) : base(writer, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00087D76 File Offset: 0x00086976
		public HtmlEncodedRawTextWriterIndent(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00087D87 File Offset: 0x00086987
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			base.WriteDocType(name, pubid, sysid, subset);
			this._endBlockPos = this._bufPos;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00087DA0 File Offset: 0x000869A0
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (this._trackTextContent && this._inTextContent)
			{
				base.ChangeTextContentMark(false);
			}
			this._elementScope.Push((byte)this._currentElementProperties);
			if (ns.Length == 0)
			{
				this._currentElementProperties = (ElementProperties)HtmlEncodedRawTextWriter._elementPropertySearch.FindCaseInsensitiveString(localName);
				if (this._endBlockPos == this._bufPos && (this._currentElementProperties & ElementProperties.BLOCK_WS) != ElementProperties.DEFAULT)
				{
					this.WriteIndent();
				}
				this._indentLevel++;
				char[] bufChars = this._bufChars;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars[bufPos] = 60;
			}
			else
			{
				this._currentElementProperties = (ElementProperties)192U;
				if (this._endBlockPos == this._bufPos)
				{
					this.WriteIndent();
				}
				this._indentLevel++;
				char[] bufChars2 = this._bufChars;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufChars2[bufPos] = 60;
				if (prefix.Length != 0)
				{
					base.RawText(prefix);
					char[] bufChars3 = this._bufChars;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufChars3[bufPos] = 58;
				}
			}
			base.RawText(localName);
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00087EBC File Offset: 0x00086ABC
		internal override void StartElementContent()
		{
			char[] bufChars = this._bufChars;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufChars[bufPos] = 62;
			this._contentPos = this._bufPos;
			if ((this._currentElementProperties & ElementProperties.HEAD) != ElementProperties.DEFAULT)
			{
				this.WriteIndent();
				base.WriteMetaElement();
				this._endBlockPos = this._bufPos;
				return;
			}
			if ((this._currentElementProperties & ElementProperties.BLOCK_WS) != ElementProperties.DEFAULT)
			{
				this._endBlockPos = this._bufPos;
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00087F2C File Offset: 0x00086B2C
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this._indentLevel--;
			bool flag = (this._currentElementProperties & ElementProperties.BLOCK_WS) > ElementProperties.DEFAULT;
			if (flag && this._endBlockPos == this._bufPos && this._contentPos != this._bufPos)
			{
				this.WriteIndent();
			}
			base.WriteEndElement(prefix, localName, ns);
			this._contentPos = 0;
			if (flag)
			{
				this._endBlockPos = this._bufPos;
			}
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00087F98 File Offset: 0x00086B98
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (this._newLineOnAttributes)
			{
				base.RawText(this._newLineChars);
				this._indentLevel++;
				this.WriteIndent();
				this._indentLevel--;
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00087FE4 File Offset: 0x00086BE4
		protected override void FlushBuffer()
		{
			this._endBlockPos = ((this._endBlockPos == this._bufPos) ? 1 : 0);
			base.FlushBuffer();
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00088004 File Offset: 0x00086C04
		private void Init(XmlWriterSettings settings)
		{
			this._indentLevel = 0;
			this._indentChars = settings.IndentChars;
			this._newLineOnAttributes = settings.NewLineOnAttributes;
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00088028 File Offset: 0x00086C28
		private void WriteIndent()
		{
			base.RawText(this._newLineChars);
			for (int i = this._indentLevel; i > 0; i--)
			{
				base.RawText(this._indentChars);
			}
		}

		// Token: 0x0400027D RID: 637
		private int _indentLevel;

		// Token: 0x0400027E RID: 638
		private int _endBlockPos;

		// Token: 0x0400027F RID: 639
		private string _indentChars;

		// Token: 0x04000280 RID: 640
		private bool _newLineOnAttributes;
	}
}
