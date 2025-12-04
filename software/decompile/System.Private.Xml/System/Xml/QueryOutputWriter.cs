using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x02000124 RID: 292
	internal class QueryOutputWriter : XmlRawWriter
	{
		// Token: 0x06000D12 RID: 3346 RVA: 0x0009F9E4 File Offset: 0x0009E5E4
		public QueryOutputWriter(XmlRawWriter writer, XmlWriterSettings settings)
		{
			this._wrapped = writer;
			this._systemId = settings.DocTypeSystem;
			this._publicId = settings.DocTypePublic;
			if (settings.OutputMethod == XmlOutputMethod.Xml)
			{
				if (this._systemId != null)
				{
					this._outputDocType = true;
					this._checkWellFormedDoc = true;
				}
				if (settings.AutoXmlDeclaration && settings.Standalone == XmlStandalone.Yes)
				{
					this._checkWellFormedDoc = true;
				}
				if (settings.CDataSectionElements.Count > 0)
				{
					this._bitsCData = new BitStack();
					this._lookupCDataElems = new Dictionary<XmlQualifiedName, int>();
					this._qnameCData = new XmlQualifiedName();
					foreach (XmlQualifiedName key in settings.CDataSectionElements)
					{
						this._lookupCDataElems[key] = 0;
					}
					this._bitsCData.PushBit(false);
					return;
				}
			}
			else if (settings.OutputMethod == XmlOutputMethod.Html && (this._systemId != null || this._publicId != null))
			{
				this._outputDocType = true;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x0009FAFC File Offset: 0x0009E6FC
		internal override IXmlNamespaceResolver NamespaceResolver
		{
			set
			{
				this._resolver = value;
				this._wrapped.NamespaceResolver = value;
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0009FB11 File Offset: 0x0009E711
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this._wrapped.WriteXmlDeclaration(standalone);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0009FB1F File Offset: 0x0009E71F
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this._wrapped.WriteXmlDeclaration(xmldecl);
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0009FB30 File Offset: 0x0009E730
		public override XmlWriterSettings Settings
		{
			get
			{
				XmlWriterSettings settings = this._wrapped.Settings;
				settings.ReadOnly = false;
				settings.DocTypeSystem = this._systemId;
				settings.DocTypePublic = this._publicId;
				settings.ReadOnly = true;
				return settings;
			}
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0009FB70 File Offset: 0x0009E770
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this._publicId == null && this._systemId == null)
			{
				this._wrapped.WriteDocType(name, pubid, sysid, subset);
			}
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0009FB94 File Offset: 0x0009E794
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			if (this._checkWellFormedDoc)
			{
				if (this._depth == 0 && this._hasDocElem)
				{
					throw new XmlException(SR.Xml_NoMultipleRoots, string.Empty);
				}
				this._depth++;
				this._hasDocElem = true;
			}
			if (this._outputDocType)
			{
				this._wrapped.WriteDocType(string.IsNullOrEmpty(prefix) ? localName : (prefix + ":" + localName), this._publicId, this._systemId, null);
				this._outputDocType = false;
			}
			this._wrapped.WriteStartElement(prefix, localName, ns);
			if (this._lookupCDataElems != null)
			{
				this._qnameCData.Init(localName, ns);
				this._bitsCData.PushBit(this._lookupCDataElems.ContainsKey(this._qnameCData));
			}
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0009FC61 File Offset: 0x0009E861
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			this._wrapped.WriteEndElement(prefix, localName, ns);
			if (this._checkWellFormedDoc)
			{
				this._depth--;
			}
			if (this._lookupCDataElems != null)
			{
				this._bitsCData.PopBit();
			}
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0009FCA1 File Offset: 0x0009E8A1
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			this._wrapped.WriteFullEndElement(prefix, localName, ns);
			if (this._checkWellFormedDoc)
			{
				this._depth--;
			}
			if (this._lookupCDataElems != null)
			{
				this._bitsCData.PopBit();
			}
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0009FCE1 File Offset: 0x0009E8E1
		internal override void StartElementContent()
		{
			this._wrapped.StartElementContent();
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0009FCEE File Offset: 0x0009E8EE
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this._inAttr = true;
			this._wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0009FD05 File Offset: 0x0009E905
		public override void WriteEndAttribute()
		{
			this._inAttr = false;
			this._wrapped.WriteEndAttribute();
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0009FD19 File Offset: 0x0009E919
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this._wrapped.WriteNamespaceDeclaration(prefix, ns);
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x0009FD28 File Offset: 0x0009E928
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return this._wrapped.SupportsNamespaceDeclarationInChunks;
			}
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0009FD35 File Offset: 0x0009E935
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			this._wrapped.WriteStartNamespaceDeclaration(prefix);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0009FD43 File Offset: 0x0009E943
		internal override void WriteEndNamespaceDeclaration()
		{
			this._wrapped.WriteEndNamespaceDeclaration();
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0009FD50 File Offset: 0x0009E950
		public override void WriteCData(string text)
		{
			this._wrapped.WriteCData(text);
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0009FD5E File Offset: 0x0009E95E
		public override void WriteComment(string text)
		{
			this.EndCDataSection();
			this._wrapped.WriteComment(text);
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0009FD72 File Offset: 0x0009E972
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.EndCDataSection();
			this._wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0009FD87 File Offset: 0x0009E987
		public override void WriteWhitespace(string ws)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(ws);
				return;
			}
			this._wrapped.WriteWhitespace(ws);
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0009FDBA File Offset: 0x0009E9BA
		public override void WriteString(string text)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(text);
				return;
			}
			this._wrapped.WriteString(text);
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0009FDED File Offset: 0x0009E9ED
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this._wrapped.WriteChars(buffer, index, count);
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0009FE29 File Offset: 0x0009EA29
		public override void WriteEntityRef(string name)
		{
			this.EndCDataSection();
			this._wrapped.WriteEntityRef(name);
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0009FE3D File Offset: 0x0009EA3D
		public override void WriteCharEntity(char ch)
		{
			this.EndCDataSection();
			this._wrapped.WriteCharEntity(ch);
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0009FE51 File Offset: 0x0009EA51
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.EndCDataSection();
			this._wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0009FE66 File Offset: 0x0009EA66
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this._wrapped.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0009FEA2 File Offset: 0x0009EAA2
		public override void WriteRaw(string data)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(data);
				return;
			}
			this._wrapped.WriteRaw(data);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0009FED5 File Offset: 0x0009EAD5
		public override void Close()
		{
			this._wrapped.Close();
			if (this._checkWellFormedDoc && !this._hasDocElem)
			{
				throw new XmlException(SR.Xml_NoRoot, string.Empty);
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0009FF02 File Offset: 0x0009EB02
		public override void Flush()
		{
			this._wrapped.Flush();
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x0009FF0F File Offset: 0x0009EB0F
		private bool StartCDataSection()
		{
			if (this._lookupCDataElems != null && this._bitsCData.PeekBit())
			{
				this._inCDataSection = true;
				return true;
			}
			return false;
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0009FF30 File Offset: 0x0009EB30
		private void EndCDataSection()
		{
			this._inCDataSection = false;
		}

		// Token: 0x0400053A RID: 1338
		private readonly XmlRawWriter _wrapped;

		// Token: 0x0400053B RID: 1339
		private bool _inCDataSection;

		// Token: 0x0400053C RID: 1340
		private readonly Dictionary<XmlQualifiedName, int> _lookupCDataElems;

		// Token: 0x0400053D RID: 1341
		private readonly BitStack _bitsCData;

		// Token: 0x0400053E RID: 1342
		private readonly XmlQualifiedName _qnameCData;

		// Token: 0x0400053F RID: 1343
		private bool _outputDocType;

		// Token: 0x04000540 RID: 1344
		private readonly bool _checkWellFormedDoc;

		// Token: 0x04000541 RID: 1345
		private bool _hasDocElem;

		// Token: 0x04000542 RID: 1346
		private bool _inAttr;

		// Token: 0x04000543 RID: 1347
		private readonly string _systemId;

		// Token: 0x04000544 RID: 1348
		private readonly string _publicId;

		// Token: 0x04000545 RID: 1349
		private int _depth;
	}
}
