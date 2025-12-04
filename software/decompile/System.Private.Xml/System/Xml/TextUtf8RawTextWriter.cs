using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000092 RID: 146
	internal class TextUtf8RawTextWriter : XmlUtf8RawTextWriter
	{
		// Token: 0x06000919 RID: 2329 RVA: 0x00088E41 File Offset: 0x00087A41
		public TextUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00088E4B File Offset: 0x00087A4B
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this._inAttributeValue = true;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00088E54 File Offset: 0x00087A54
		public override void WriteEndAttribute()
		{
			this._inAttributeValue = false;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00088E5D File Offset: 0x00087A5D
		public override void WriteCData(string text)
		{
			base.WriteRaw(text);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteComment(string text)
		{
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00088E66 File Offset: 0x00087A66
		public override void WriteWhitespace(string ws)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(ws);
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00088E66 File Offset: 0x00087A66
		public override void WriteString(string textBlock)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(textBlock);
			}
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00088E77 File Offset: 0x00087A77
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00088E77 File Offset: 0x00087A77
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00088E66 File Offset: 0x00087A66
		public override void WriteRaw(string data)
		{
			if (!this._inAttributeValue)
			{
				base.WriteRaw(data);
			}
		}
	}
}
