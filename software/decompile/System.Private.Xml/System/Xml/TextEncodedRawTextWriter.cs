using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000091 RID: 145
	internal class TextEncodedRawTextWriter : XmlEncodedRawTextWriter
	{
		// Token: 0x06000901 RID: 2305 RVA: 0x00088DEE File Offset: 0x000879EE
		public TextEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) : base(writer, settings)
		{
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00088DF8 File Offset: 0x000879F8
		public TextEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void StartElementContent()
		{
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00088E02 File Offset: 0x00087A02
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this._inAttributeValue = true;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00088E0B File Offset: 0x00087A0B
		public override void WriteEndAttribute()
		{
			this._inAttributeValue = false;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00088E14 File Offset: 0x00087A14
		public override void WriteCData(string text)
		{
			base.WriteRaw(text);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteComment(string text)
		{
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00088E1D File Offset: 0x00087A1D
		public override void WriteWhitespace(string ws)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(ws);
			}
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00088E1D File Offset: 0x00087A1D
		public override void WriteString(string textBlock)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(textBlock);
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00088E2E File Offset: 0x00087A2E
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00088E2E File Offset: 0x00087A2E
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00088E1D File Offset: 0x00087A1D
		public override void WriteRaw(string data)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(data);
			}
		}
	}
}
