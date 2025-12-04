using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000090 RID: 144
	internal class HtmlUtf8RawTextWriterIndent : HtmlUtf8RawTextWriter
	{
		// Token: 0x060008F8 RID: 2296 RVA: 0x00088B1D File Offset: 0x0008771D
		public HtmlUtf8RawTextWriterIndent(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00088B2E File Offset: 0x0008772E
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			base.WriteDocType(name, pubid, sysid, subset);
			this._endBlockPos = this._bufPos;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00088B48 File Offset: 0x00087748
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this._elementScope.Push((byte)this._currentElementProperties);
			if (ns.Length == 0)
			{
				this._currentElementProperties = (ElementProperties)HtmlUtf8RawTextWriter._elementPropertySearch.FindCaseInsensitiveString(localName);
				if (this._endBlockPos == this._bufPos && (this._currentElementProperties & ElementProperties.BLOCK_WS) != ElementProperties.DEFAULT)
				{
					this.WriteIndent();
				}
				this._indentLevel++;
				byte[] bufBytes = this._bufBytes;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes[bufPos] = 60;
			}
			else
			{
				this._currentElementProperties = (ElementProperties)192U;
				if (this._endBlockPos == this._bufPos)
				{
					this.WriteIndent();
				}
				this._indentLevel++;
				byte[] bufBytes2 = this._bufBytes;
				int bufPos = this._bufPos;
				this._bufPos = bufPos + 1;
				bufBytes2[bufPos] = 60;
				if (prefix.Length != 0)
				{
					base.RawText(prefix);
					byte[] bufBytes3 = this._bufBytes;
					bufPos = this._bufPos;
					this._bufPos = bufPos + 1;
					bufBytes3[bufPos] = 58;
				}
			}
			base.RawText(localName);
			this._attrEndPos = this._bufPos;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00088C4C File Offset: 0x0008784C
		internal override void StartElementContent()
		{
			byte[] bufBytes = this._bufBytes;
			int bufPos = this._bufPos;
			this._bufPos = bufPos + 1;
			bufBytes[bufPos] = 62;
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

		// Token: 0x060008FC RID: 2300 RVA: 0x00088CBC File Offset: 0x000878BC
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

		// Token: 0x060008FD RID: 2301 RVA: 0x00088D28 File Offset: 0x00087928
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

		// Token: 0x060008FE RID: 2302 RVA: 0x00088D74 File Offset: 0x00087974
		protected override void FlushBuffer()
		{
			this._endBlockPos = ((this._endBlockPos == this._bufPos) ? 1 : 0);
			base.FlushBuffer();
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00088D94 File Offset: 0x00087994
		private void Init(XmlWriterSettings settings)
		{
			this._indentLevel = 0;
			this._indentChars = settings.IndentChars;
			this._newLineOnAttributes = settings.NewLineOnAttributes;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00088DB8 File Offset: 0x000879B8
		private void WriteIndent()
		{
			base.RawText(this._newLineChars);
			for (int i = this._indentLevel; i > 0; i--)
			{
				base.RawText(this._indentChars);
			}
		}

		// Token: 0x0400028A RID: 650
		private int _indentLevel;

		// Token: 0x0400028B RID: 651
		private int _endBlockPos;

		// Token: 0x0400028C RID: 652
		private string _indentChars;

		// Token: 0x0400028D RID: 653
		private bool _newLineOnAttributes;
	}
}
