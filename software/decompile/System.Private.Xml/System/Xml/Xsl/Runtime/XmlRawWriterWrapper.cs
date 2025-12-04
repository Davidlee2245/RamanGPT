using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200051A RID: 1306
	internal sealed class XmlRawWriterWrapper : XmlRawWriter
	{
		// Token: 0x060033B1 RID: 13233 RVA: 0x0017424A File Offset: 0x00172E4A
		public XmlRawWriterWrapper(XmlWriter writer)
		{
			this._wrapped = writer;
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x060033B2 RID: 13234 RVA: 0x00174259 File Offset: 0x00172E59
		public override XmlWriterSettings Settings
		{
			get
			{
				return this._wrapped.Settings;
			}
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x00174266 File Offset: 0x00172E66
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this._wrapped.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x00174278 File Offset: 0x00172E78
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this._wrapped.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x00174288 File Offset: 0x00172E88
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this._wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x00174298 File Offset: 0x00172E98
		public override void WriteEndAttribute()
		{
			this._wrapped.WriteEndAttribute();
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x001742A5 File Offset: 0x00172EA5
		public override void WriteCData(string text)
		{
			this._wrapped.WriteCData(text);
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x001742B3 File Offset: 0x00172EB3
		public override void WriteComment(string text)
		{
			this._wrapped.WriteComment(text);
		}

		// Token: 0x060033B9 RID: 13241 RVA: 0x001742C1 File Offset: 0x00172EC1
		public override void WriteProcessingInstruction(string name, string text)
		{
			this._wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x060033BA RID: 13242 RVA: 0x001742D0 File Offset: 0x00172ED0
		public override void WriteWhitespace(string ws)
		{
			this._wrapped.WriteWhitespace(ws);
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x001742DE File Offset: 0x00172EDE
		public override void WriteString(string text)
		{
			this._wrapped.WriteString(text);
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x001742EC File Offset: 0x00172EEC
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this._wrapped.WriteChars(buffer, index, count);
		}

		// Token: 0x060033BD RID: 13245 RVA: 0x001742FC File Offset: 0x00172EFC
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this._wrapped.WriteRaw(buffer, index, count);
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x0017430C File Offset: 0x00172F0C
		public override void WriteRaw(string data)
		{
			this._wrapped.WriteRaw(data);
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x0017431A File Offset: 0x00172F1A
		public override void WriteEntityRef(string name)
		{
			this._wrapped.WriteEntityRef(name);
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x00174328 File Offset: 0x00172F28
		public override void WriteCharEntity(char ch)
		{
			this._wrapped.WriteCharEntity(ch);
		}

		// Token: 0x060033C1 RID: 13249 RVA: 0x00174336 File Offset: 0x00172F36
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this._wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x060033C2 RID: 13250 RVA: 0x00174345 File Offset: 0x00172F45
		public override void Close()
		{
			this._wrapped.Close();
		}

		// Token: 0x060033C3 RID: 13251 RVA: 0x00174352 File Offset: 0x00172F52
		public override void Flush()
		{
			this._wrapped.Flush();
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x0017435F File Offset: 0x00172F5F
		public override void WriteValue(object value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x0017436D File Offset: 0x00172F6D
		public override void WriteValue(string value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x0017437B File Offset: 0x00172F7B
		public override void WriteValue(bool value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x00174389 File Offset: 0x00172F89
		public override void WriteValue(DateTime value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x00174397 File Offset: 0x00172F97
		public override void WriteValue(float value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x001743A5 File Offset: 0x00172FA5
		public override void WriteValue(decimal value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x001743B3 File Offset: 0x00172FB3
		public override void WriteValue(double value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x001743C1 File Offset: 0x00172FC1
		public override void WriteValue(int value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033CC RID: 13260 RVA: 0x001743CF File Offset: 0x00172FCF
		public override void WriteValue(long value)
		{
			this._wrapped.WriteValue(value);
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x001743E0 File Offset: 0x00172FE0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					((IDisposable)this._wrapped).Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void StartElementContent()
		{
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x00174418 File Offset: 0x00173018
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this._wrapped.WriteEndElement();
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x00174425 File Offset: 0x00173025
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this._wrapped.WriteFullEndElement();
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x00174432 File Offset: 0x00173032
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			if (prefix.Length == 0)
			{
				this._wrapped.WriteAttributeString(string.Empty, "xmlns", "http://www.w3.org/2000/xmlns/", ns);
				return;
			}
			this._wrapped.WriteAttributeString("xmlns", prefix, "http://www.w3.org/2000/xmlns/", ns);
		}

		// Token: 0x04001D05 RID: 7429
		private readonly XmlWriter _wrapped;
	}
}
