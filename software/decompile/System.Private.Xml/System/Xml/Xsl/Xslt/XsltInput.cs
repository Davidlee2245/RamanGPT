using System;
using System.Collections.Generic;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000446 RID: 1094
	internal class XsltInput : IErrorHelper
	{
		// Token: 0x06002C4F RID: 11343 RVA: 0x00153A78 File Offset: 0x00152678
		public XsltInput(XmlReader reader, Compiler compiler, KeywordsTable atoms)
		{
			XsltInput.EnsureExpandEntities(reader);
			IXmlLineInfo xmlLineInfo = reader as IXmlLineInfo;
			this._atoms = atoms;
			this._reader = reader;
			this._reatomize = (reader.NameTable != atoms.NameTable);
			this._readerLineInfo = ((xmlLineInfo != null && xmlLineInfo.HasLineInfo()) ? xmlLineInfo : null);
			this._topLevelReader = (reader.ReadState == ReadState.Initial);
			this._scopeManager = new CompilerScopeManager<VarPar>(atoms);
			this._compiler = compiler;
			this._nodeType = XmlNodeType.Document;
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06002C50 RID: 11344 RVA: 0x00153B16 File Offset: 0x00152716
		public XmlNodeType NodeType
		{
			get
			{
				if (this._nodeType != XmlNodeType.Element || 0 >= this._currentRecord)
				{
					return this._nodeType;
				}
				return XmlNodeType.Attribute;
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06002C51 RID: 11345 RVA: 0x00153B32 File Offset: 0x00152732
		public string LocalName
		{
			get
			{
				return this._records[this._currentRecord].localName;
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06002C52 RID: 11346 RVA: 0x00153B4A File Offset: 0x0015274A
		public string NamespaceUri
		{
			get
			{
				return this._records[this._currentRecord].nsUri;
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x00153B62 File Offset: 0x00152762
		public string Prefix
		{
			get
			{
				return this._records[this._currentRecord].prefix;
			}
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06002C54 RID: 11348 RVA: 0x00153B7A File Offset: 0x0015277A
		public string Value
		{
			get
			{
				return this._records[this._currentRecord].value;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06002C55 RID: 11349 RVA: 0x00153B92 File Offset: 0x00152792
		public string BaseUri
		{
			get
			{
				return this._records[this._currentRecord].baseUri;
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06002C56 RID: 11350 RVA: 0x00153BAA File Offset: 0x001527AA
		public string QualifiedName
		{
			get
			{
				return this._records[this._currentRecord].QualifiedName;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06002C57 RID: 11351 RVA: 0x00153BC2 File Offset: 0x001527C2
		public bool IsEmptyElement
		{
			get
			{
				return this._isEmptyElement;
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06002C58 RID: 11352 RVA: 0x00153B92 File Offset: 0x00152792
		public string Uri
		{
			get
			{
				return this._records[this._currentRecord].baseUri;
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06002C59 RID: 11353 RVA: 0x00153BCA File Offset: 0x001527CA
		public Location Start
		{
			get
			{
				return this._records[this._currentRecord].start;
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002C5A RID: 11354 RVA: 0x00153BE2 File Offset: 0x001527E2
		public Location End
		{
			get
			{
				return this._records[this._currentRecord].end;
			}
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x00153BFC File Offset: 0x001527FC
		private static void EnsureExpandEntities(XmlReader reader)
		{
			XmlTextReader xmlTextReader = reader as XmlTextReader;
			if (xmlTextReader != null && xmlTextReader.EntityHandling != EntityHandling.ExpandEntities)
			{
				xmlTextReader.EntityHandling = EntityHandling.ExpandEntities;
			}
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x00153C24 File Offset: 0x00152824
		private void ExtendRecordBuffer(int position)
		{
			if (this._records.Length <= position)
			{
				int num = this._records.Length * 2;
				if (num <= position)
				{
					num = position + 1;
				}
				XsltInput.Record[] array = new XsltInput.Record[num];
				Array.Copy(this._records, array, this._records.Length);
				this._records = array;
			}
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x00153C74 File Offset: 0x00152874
		public bool FindStylesheetElement()
		{
			if (!this._topLevelReader && this._reader.ReadState != ReadState.Interactive)
			{
				return false;
			}
			IDictionary<string, string> dictionary = null;
			if (this._reader.ReadState == ReadState.Interactive)
			{
				IXmlNamespaceResolver xmlNamespaceResolver = this._reader as IXmlNamespaceResolver;
				if (xmlNamespaceResolver != null)
				{
					dictionary = xmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope.ExcludeXml);
				}
			}
			while (this.MoveToNextSibling() && this._nodeType == XmlNodeType.Whitespace)
			{
			}
			if (this._nodeType == XmlNodeType.Element)
			{
				if (dictionary != null)
				{
					foreach (KeyValuePair<string, string> keyValuePair in dictionary)
					{
						if (this._scopeManager.LookupNamespace(keyValuePair.Key) == null)
						{
							string nsUri = this._atoms.NameTable.Add(keyValuePair.Value);
							this._scopeManager.AddNsDeclaration(keyValuePair.Key, nsUri);
							this._ctxInfo.AddNamespace(keyValuePair.Key, nsUri);
						}
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x00153D6C File Offset: 0x0015296C
		public void Finish()
		{
			if (this._topLevelReader)
			{
				while (this._reader.ReadState == ReadState.Interactive)
				{
					this._reader.Skip();
				}
			}
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x00153D94 File Offset: 0x00152994
		private void FillupRecord(ref XsltInput.Record rec)
		{
			rec.localName = this._reader.LocalName;
			rec.nsUri = this._reader.NamespaceURI;
			rec.prefix = this._reader.Prefix;
			rec.value = this._reader.Value;
			rec.baseUri = this._reader.BaseURI;
			if (this._reatomize)
			{
				rec.localName = this._atoms.NameTable.Add(rec.localName);
				rec.nsUri = this._atoms.NameTable.Add(rec.nsUri);
				rec.prefix = this._atoms.NameTable.Add(rec.prefix);
			}
			if (this._readerLineInfo != null)
			{
				rec.start = new Location(this._readerLineInfo.LineNumber, this._readerLineInfo.LinePosition - XsltInput.PositionAdjustment(this._reader.NodeType));
			}
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x00153E8C File Offset: 0x00152A8C
		private void SetRecordEnd(ref XsltInput.Record rec)
		{
			if (this._readerLineInfo != null)
			{
				rec.end = new Location(this._readerLineInfo.LineNumber, this._readerLineInfo.LinePosition - XsltInput.PositionAdjustment(this._reader.NodeType));
				if (this._reader.BaseURI != rec.baseUri || rec.end.LessOrEqual(rec.start))
				{
					rec.end = new Location(rec.start.Line, int.MaxValue);
				}
			}
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x00153F1C File Offset: 0x00152B1C
		private void FillupTextRecord(ref XsltInput.Record rec)
		{
			rec.localName = string.Empty;
			rec.nsUri = string.Empty;
			rec.prefix = string.Empty;
			rec.value = this._reader.Value;
			rec.baseUri = this._reader.BaseURI;
			if (this._readerLineInfo != null)
			{
				bool flag = this._reader.NodeType == XmlNodeType.CDATA;
				int num = this._readerLineInfo.LineNumber;
				int num2 = this._readerLineInfo.LinePosition;
				rec.start = new Location(num, num2 - (flag ? 9 : 0));
				char c = ' ';
				string value = rec.value;
				int i = 0;
				while (i < value.Length)
				{
					char c2 = value[i];
					if (c2 != '\n')
					{
						if (c2 == '\r')
						{
							goto IL_B9;
						}
						num2++;
					}
					else if (c != '\r')
					{
						goto IL_B9;
					}
					IL_C5:
					c = c2;
					i++;
					continue;
					IL_B9:
					num++;
					num2 = 1;
					goto IL_C5;
				}
				rec.end = new Location(num, num2 + (flag ? 3 : 0));
			}
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x00154018 File Offset: 0x00152C18
		private void FillupCharacterEntityRecord(ref XsltInput.Record rec)
		{
			string localName = this._reader.LocalName;
			rec.localName = string.Empty;
			rec.nsUri = string.Empty;
			rec.prefix = string.Empty;
			rec.baseUri = this._reader.BaseURI;
			if (this._readerLineInfo != null)
			{
				rec.start = new Location(this._readerLineInfo.LineNumber, this._readerLineInfo.LinePosition - 1);
			}
			this._reader.ResolveEntity();
			this._reader.Read();
			rec.value = this._reader.Value;
			this._reader.Read();
			if (this._readerLineInfo != null)
			{
				rec.end = new Location(this._readerLineInfo.LineNumber, this._readerLineInfo.LinePosition + 1);
			}
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x001540F0 File Offset: 0x00152CF0
		private bool ReadAttribute(ref XsltInput.Record rec)
		{
			this.FillupRecord(ref rec);
			if (Ref.Equal(rec.prefix, this._atoms.Xmlns))
			{
				string nsUri = this._atoms.NameTable.Add(this._reader.Value);
				if (!Ref.Equal(rec.localName, this._atoms.Xml))
				{
					this._scopeManager.AddNsDeclaration(rec.localName, nsUri);
					this._ctxInfo.AddNamespace(rec.localName, nsUri);
				}
				return false;
			}
			if (rec.prefix.Length == 0 && Ref.Equal(rec.localName, this._atoms.Xmlns))
			{
				string nsUri2 = this._atoms.NameTable.Add(this._reader.Value);
				this._scopeManager.AddNsDeclaration(string.Empty, nsUri2);
				this._ctxInfo.AddNamespace(string.Empty, nsUri2);
				return false;
			}
			if (!this._reader.ReadAttributeValue())
			{
				rec.value = string.Empty;
				this.SetRecordEnd(ref rec);
				return true;
			}
			if (this._readerLineInfo != null)
			{
				int num = (this._reader.NodeType == XmlNodeType.EntityReference) ? -2 : -1;
				rec.valueStart = new Location(this._readerLineInfo.LineNumber, this._readerLineInfo.LinePosition + num);
				if (this._reader.BaseURI != rec.baseUri || rec.valueStart.LessOrEqual(rec.start))
				{
					int num2 = ((rec.prefix.Length != 0) ? (rec.prefix.Length + 1) : 0) + rec.localName.Length;
					rec.end = new Location(rec.start.Line, rec.start.Pos + num2 + 1);
				}
			}
			string text = string.Empty;
			this._strConcat.Clear();
			do
			{
				XmlNodeType nodeType = this._reader.NodeType;
				if (nodeType != XmlNodeType.EntityReference)
				{
					if (nodeType != XmlNodeType.EndEntity)
					{
						text = this._reader.Value;
						this._strConcat.Concat(text);
					}
				}
				else
				{
					this._reader.ResolveEntity();
				}
			}
			while (this._reader.ReadAttributeValue());
			rec.value = this._strConcat.GetResult();
			if (this._readerLineInfo != null)
			{
				int num3 = ((this._reader.NodeType == XmlNodeType.EndEntity) ? 1 : text.Length) + 1;
				rec.end = new Location(this._readerLineInfo.LineNumber, this._readerLineInfo.LinePosition + num3);
				if (this._reader.BaseURI != rec.baseUri || rec.end.LessOrEqual(rec.valueStart))
				{
					rec.end = new Location(rec.start.Line, int.MaxValue);
				}
			}
			return true;
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x001543BA File Offset: 0x00152FBA
		public bool MoveToFirstChild()
		{
			return !this.IsEmptyElement && this.ReadNextSibling();
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x001543CC File Offset: 0x00152FCC
		public bool MoveToNextSibling()
		{
			if (this._nodeType == XmlNodeType.Element || this._nodeType == XmlNodeType.EndElement)
			{
				this._scopeManager.ExitScope();
			}
			return this.ReadNextSibling();
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x001543F2 File Offset: 0x00152FF2
		public void SkipNode()
		{
			if (this._nodeType == XmlNodeType.Element && this.MoveToFirstChild())
			{
				do
				{
					this.SkipNode();
				}
				while (this.MoveToNextSibling());
			}
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x00154414 File Offset: 0x00153014
		private int ReadTextNodes()
		{
			bool flag = this._reader.XmlSpace == XmlSpace.Preserve;
			bool flag2 = true;
			int num = 0;
			for (;;)
			{
				XmlNodeType nodeType = this._reader.NodeType;
				if (nodeType <= XmlNodeType.EntityReference)
				{
					if (nodeType - XmlNodeType.Text > 1)
					{
						if (nodeType != XmlNodeType.EntityReference)
						{
							break;
						}
						string localName = this._reader.LocalName;
						if (localName.Length > 0 && (localName[0] == '#' || localName == "lt" || localName == "gt" || localName == "quot" || localName == "apos"))
						{
							this.ExtendRecordBuffer(num);
							this.FillupCharacterEntityRecord(ref this._records[num]);
							if (flag2 && !XmlCharType.Instance.IsOnlyWhitespace(this._records[num].value))
							{
								flag2 = false;
							}
							num++;
							continue;
						}
						this._reader.ResolveEntity();
						this._reader.Read();
						continue;
					}
					else if (flag2 && !XmlCharType.Instance.IsOnlyWhitespace(this._reader.Value))
					{
						flag2 = false;
					}
				}
				else if (nodeType - XmlNodeType.Whitespace > 1)
				{
					if (nodeType != XmlNodeType.EndEntity)
					{
						break;
					}
					this._reader.Read();
					continue;
				}
				this.ExtendRecordBuffer(num);
				this.FillupTextRecord(ref this._records[num]);
				this._reader.Read();
				num++;
			}
			this._nodeType = ((!flag2) ? XmlNodeType.Text : (flag ? XmlNodeType.SignificantWhitespace : XmlNodeType.Whitespace));
			return num;
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x001545A0 File Offset: 0x001531A0
		private bool ReadNextSibling()
		{
			if (this._currentRecord < this._lastTextNode)
			{
				this._currentRecord++;
				if (this._currentRecord == this._lastTextNode)
				{
					this._lastTextNode = 0;
				}
				return true;
			}
			this._currentRecord = 0;
			while (!this._reader.EOF)
			{
				XmlNodeType nodeType = this._reader.NodeType;
				if (nodeType <= XmlNodeType.EntityReference)
				{
					if (nodeType == XmlNodeType.Element)
					{
						this._scopeManager.EnterScope();
						this._numAttributes = this.ReadElement();
						return true;
					}
					if (nodeType - XmlNodeType.Text > 2)
					{
						goto IL_D8;
					}
				}
				else if (nodeType - XmlNodeType.Whitespace > 1)
				{
					if (nodeType != XmlNodeType.EndElement)
					{
						goto IL_D8;
					}
					this._nodeType = XmlNodeType.EndElement;
					this._isEmptyElement = false;
					this.FillupRecord(ref this._records[0]);
					this._reader.Read();
					this.SetRecordEnd(ref this._records[0]);
					return false;
				}
				int num = this.ReadTextNodes();
				if (num != 0)
				{
					this._lastTextNode = num - 1;
					return true;
				}
				continue;
				IL_D8:
				this._reader.Read();
			}
			return false;
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x001546A4 File Offset: 0x001532A4
		private int ReadElement()
		{
			this._attributesRead = false;
			this.FillupRecord(ref this._records[0]);
			this._nodeType = XmlNodeType.Element;
			this._isEmptyElement = this._reader.IsEmptyElement;
			this._ctxInfo = new XsltInput.ContextInfo(this);
			int num = 1;
			if (this._reader.MoveToFirstAttribute())
			{
				do
				{
					this.ExtendRecordBuffer(num);
					if (this.ReadAttribute(ref this._records[num]))
					{
						num++;
					}
				}
				while (this._reader.MoveToNextAttribute());
				this._reader.MoveToElement();
			}
			this._reader.Read();
			this.SetRecordEnd(ref this._records[0]);
			this._ctxInfo.lineInfo = this.BuildLineInfo();
			this._attributes = null;
			return num - 1;
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x0015476E File Offset: 0x0015336E
		public void MoveToElement()
		{
			this._currentRecord = 0;
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x00154777 File Offset: 0x00153377
		private bool MoveToAttributeBase(int attNum)
		{
			if (0 < attNum && attNum <= this._numAttributes)
			{
				this._currentRecord = attNum;
				return true;
			}
			this._currentRecord = 0;
			return false;
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x00154777 File Offset: 0x00153377
		public bool MoveToLiteralAttribute(int attNum)
		{
			if (0 < attNum && attNum <= this._numAttributes)
			{
				this._currentRecord = attNum;
				return true;
			}
			this._currentRecord = 0;
			return false;
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x00154797 File Offset: 0x00153397
		public bool MoveToXsltAttribute(int attNum, string attName)
		{
			this._currentRecord = this._xsltAttributeNumber[attNum];
			return this._currentRecord != 0;
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x001547B0 File Offset: 0x001533B0
		public bool IsRequiredAttribute(int attNum)
		{
			return (this._attributes[attNum].flags & ((this._compiler.Version == 2) ? XsltLoader.V2Req : XsltLoader.V1Req)) != 0;
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x001547E1 File Offset: 0x001533E1
		public bool AttributeExists(int attNum, string attName)
		{
			return this._xsltAttributeNumber[attNum] != 0;
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06002C70 RID: 11376 RVA: 0x001547EE File Offset: 0x001533EE
		public XsltInput.DelayedQName ElementName
		{
			get
			{
				return new XsltInput.DelayedQName(ref this._records[0]);
			}
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x00154801 File Offset: 0x00153401
		public bool IsNs(string ns)
		{
			return Ref.Equal(ns, this.NamespaceUri);
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x0015480F File Offset: 0x0015340F
		public bool IsKeyword(string kwd)
		{
			return Ref.Equal(kwd, this.LocalName);
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x0015481D File Offset: 0x0015341D
		public bool IsXsltNamespace()
		{
			return this.IsNs(this._atoms.UriXsl);
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x00154830 File Offset: 0x00153430
		public bool IsNullNamespace()
		{
			return this.IsNs(string.Empty);
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x0015483D File Offset: 0x0015343D
		public bool IsXsltKeyword(string kwd)
		{
			return this.IsKeyword(kwd) && this.IsXsltNamespace();
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06002C76 RID: 11382 RVA: 0x00154850 File Offset: 0x00153450
		// (set) Token: 0x06002C77 RID: 11383 RVA: 0x0015485D File Offset: 0x0015345D
		public bool CanHaveApplyImports
		{
			get
			{
				return this._scopeManager.CanHaveApplyImports;
			}
			set
			{
				this._scopeManager.CanHaveApplyImports = value;
			}
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x0015486B File Offset: 0x0015346B
		public bool IsExtensionNamespace(string uri)
		{
			return this._scopeManager.IsExNamespace(uri);
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06002C79 RID: 11385 RVA: 0x00154879 File Offset: 0x00153479
		public bool ForwardCompatibility
		{
			get
			{
				return this._scopeManager.ForwardCompatibility;
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06002C7A RID: 11386 RVA: 0x00154886 File Offset: 0x00153486
		public bool BackwardCompatibility
		{
			get
			{
				return this._scopeManager.BackwardCompatibility;
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06002C7B RID: 11387 RVA: 0x00154893 File Offset: 0x00153493
		public XslVersion XslVersion
		{
			get
			{
				if (!this._scopeManager.ForwardCompatibility)
				{
					return XslVersion.Version10;
				}
				return XslVersion.ForwardsCompatible;
			}
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x001548A8 File Offset: 0x001534A8
		private void SetVersion(int attVersion)
		{
			this.MoveToLiteralAttribute(attVersion);
			double num = XPathConvert.StringToDouble(this.Value);
			if (double.IsNaN(num))
			{
				this.ReportError(SR.Xslt_InvalidAttrValue, new string[]
				{
					this._atoms.Version,
					this.Value
				});
				num = 1.0;
			}
			this.SetVersion(num);
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x0015490C File Offset: 0x0015350C
		private void SetVersion(double version)
		{
			if (this._compiler.Version == 0)
			{
				this._compiler.Version = 1;
			}
			if (this._compiler.Version == 1)
			{
				this._scopeManager.BackwardCompatibility = false;
				this._scopeManager.ForwardCompatibility = (version != 1.0);
				return;
			}
			this._scopeManager.BackwardCompatibility = (version < 2.0);
			this._scopeManager.ForwardCompatibility = (2.0 < version);
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x00154995 File Offset: 0x00153595
		public XsltInput.ContextInfo GetAttributes()
		{
			return this.GetAttributes(Array.Empty<XsltInput.XsltAttribute>());
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x001549A4 File Offset: 0x001535A4
		public XsltInput.ContextInfo GetAttributes(XsltInput.XsltAttribute[] attributes)
		{
			this._attributes = attributes;
			this._records[0].value = null;
			int attExPrefixes = 0;
			int attExPrefixes2 = 0;
			int xpathDefaultNamespace = 0;
			int defaultCollation = 0;
			int num = 0;
			bool flag = this.IsXsltNamespace() && this.IsKeyword(this._atoms.Output);
			bool flag2 = this.IsXsltNamespace() && (this.IsKeyword(this._atoms.Stylesheet) || this.IsKeyword(this._atoms.Transform));
			bool flag3 = this._compiler.Version == 2;
			for (int i = 0; i < attributes.Length; i++)
			{
				this._xsltAttributeNumber[i] = 0;
			}
			this._compiler.EnterForwardsCompatible();
			if (flag2 || (flag3 && !flag))
			{
				int num2 = 1;
				while (this.MoveToAttributeBase(num2))
				{
					if (this.IsNullNamespace() && this.IsKeyword(this._atoms.Version))
					{
						this.SetVersion(num2);
						break;
					}
					num2++;
				}
			}
			if (this._compiler.Version == 0)
			{
				this.SetVersion(1.0);
			}
			flag3 = (this._compiler.Version == 2);
			int num3 = flag3 ? (XsltLoader.V2Opt | XsltLoader.V2Req) : (XsltLoader.V1Opt | XsltLoader.V1Req);
			int num4 = 1;
			while (this.MoveToAttributeBase(num4))
			{
				if (this.IsNullNamespace())
				{
					string localName = this.LocalName;
					int j;
					for (j = 0; j < attributes.Length; j++)
					{
						if (Ref.Equal(localName, attributes[j].name) && (attributes[j].flags & num3) != 0)
						{
							this._xsltAttributeNumber[j] = num4;
							break;
						}
					}
					if (j == attributes.Length)
					{
						if (Ref.Equal(localName, this._atoms.ExcludeResultPrefixes) && (flag2 || flag3))
						{
							attExPrefixes2 = num4;
						}
						else if (Ref.Equal(localName, this._atoms.ExtensionElementPrefixes) && (flag2 || flag3))
						{
							attExPrefixes = num4;
						}
						else if (Ref.Equal(localName, this._atoms.XPathDefaultNamespace) && flag3)
						{
							xpathDefaultNamespace = num4;
						}
						else if (Ref.Equal(localName, this._atoms.DefaultCollation) && flag3)
						{
							defaultCollation = num4;
						}
						else if (Ref.Equal(localName, this._atoms.UseWhen) && flag3)
						{
							num = num4;
						}
						else
						{
							this.ReportError(SR.Xslt_InvalidAttribute, new string[]
							{
								this.QualifiedName,
								this._records[0].QualifiedName
							});
						}
					}
				}
				else if (this.IsXsltNamespace())
				{
					this.ReportError(SR.Xslt_InvalidAttribute, new string[]
					{
						this.QualifiedName,
						this._records[0].QualifiedName
					});
				}
				num4++;
			}
			this._attributesRead = true;
			this._compiler.ExitForwardsCompatible(this.ForwardCompatibility);
			this.InsertExNamespaces(attExPrefixes, this._ctxInfo, true);
			this.InsertExNamespaces(attExPrefixes2, this._ctxInfo, false);
			this.SetXPathDefaultNamespace(xpathDefaultNamespace);
			this.SetDefaultCollation(defaultCollation);
			if (num != 0)
			{
				this.ReportNYI(this._atoms.UseWhen);
			}
			this.MoveToElement();
			for (int k = 0; k < attributes.Length; k++)
			{
				if (this._xsltAttributeNumber[k] == 0)
				{
					int flags = attributes[k].flags;
					if ((this._compiler.Version == 2 && (flags & XsltLoader.V2Req) != 0) || (this._compiler.Version == 1 && (flags & XsltLoader.V1Req) != 0 && (!this.ForwardCompatibility || (flags & XsltLoader.V2Req) != 0)))
					{
						this.ReportError(SR.Xslt_MissingAttribute, new string[]
						{
							attributes[k].name
						});
					}
				}
			}
			return this._ctxInfo;
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x00154D70 File Offset: 0x00153970
		public XsltInput.ContextInfo GetLiteralAttributes(bool asStylesheet)
		{
			int num = 0;
			int attExPrefixes = 0;
			int attExPrefixes2 = 0;
			int xpathDefaultNamespace = 0;
			int defaultCollation = 0;
			int num2 = 0;
			int num3 = 1;
			while (this.MoveToLiteralAttribute(num3))
			{
				if (this.IsXsltNamespace())
				{
					string localName = this.LocalName;
					if (Ref.Equal(localName, this._atoms.Version))
					{
						num = num3;
					}
					else if (Ref.Equal(localName, this._atoms.ExtensionElementPrefixes))
					{
						attExPrefixes = num3;
					}
					else if (Ref.Equal(localName, this._atoms.ExcludeResultPrefixes))
					{
						attExPrefixes2 = num3;
					}
					else if (Ref.Equal(localName, this._atoms.XPathDefaultNamespace))
					{
						xpathDefaultNamespace = num3;
					}
					else if (Ref.Equal(localName, this._atoms.DefaultCollation))
					{
						defaultCollation = num3;
					}
					else if (Ref.Equal(localName, this._atoms.UseWhen))
					{
						num2 = num3;
					}
				}
				num3++;
			}
			this._attributesRead = true;
			this.MoveToElement();
			if (num != 0)
			{
				this.SetVersion(num);
			}
			else if (asStylesheet)
			{
				this.ReportError((Ref.Equal(this.NamespaceUri, this._atoms.UriWdXsl) && Ref.Equal(this.LocalName, this._atoms.Stylesheet)) ? SR.Xslt_WdXslNamespace : SR.Xslt_WrongStylesheetElement, Array.Empty<string>());
				this.SetVersion(1.0);
			}
			this.InsertExNamespaces(attExPrefixes, this._ctxInfo, true);
			if (!this.IsExtensionNamespace(this._records[0].nsUri))
			{
				if (this._compiler.Version == 2)
				{
					this.SetXPathDefaultNamespace(xpathDefaultNamespace);
					this.SetDefaultCollation(defaultCollation);
					if (num2 != 0)
					{
						this.ReportNYI(this._atoms.UseWhen);
					}
				}
				this.InsertExNamespaces(attExPrefixes2, this._ctxInfo, false);
			}
			return this._ctxInfo;
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x00154F30 File Offset: 0x00153B30
		public void GetVersionAttribute()
		{
			bool flag = this._compiler.Version == 2;
			if (flag)
			{
				int num = 1;
				while (this.MoveToAttributeBase(num))
				{
					if (this.IsNullNamespace() && this.IsKeyword(this._atoms.Version))
					{
						this.SetVersion(num);
						break;
					}
					num++;
				}
			}
			this._attributesRead = true;
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x00154F8C File Offset: 0x00153B8C
		private void InsertExNamespaces(int attExPrefixes, XsltInput.ContextInfo ctxInfo, bool extensions)
		{
			if (this.MoveToLiteralAttribute(attExPrefixes))
			{
				string value = this.Value;
				if (value.Length != 0)
				{
					if (!extensions && this._compiler.Version != 1 && value == "#all")
					{
						ctxInfo.nsList = new NsDecl(ctxInfo.nsList, null, null);
						return;
					}
					this._compiler.EnterForwardsCompatible();
					string[] array = XmlConvert.SplitString(value);
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] == "#default")
						{
							array[i] = this.LookupXmlNamespace(string.Empty);
							if (array[i].Length == 0 && this._compiler.Version != 1 && !this.BackwardCompatibility)
							{
								this.ReportError(SR.Xslt_ExcludeDefault, Array.Empty<string>());
							}
						}
						else
						{
							array[i] = this.LookupXmlNamespace(array[i]);
						}
					}
					if (!this._compiler.ExitForwardsCompatible(this.ForwardCompatibility))
					{
						return;
					}
					for (int j = 0; j < array.Length; j++)
					{
						if (array[j] != null)
						{
							ctxInfo.nsList = new NsDecl(ctxInfo.nsList, null, array[j]);
							if (extensions)
							{
								this._scopeManager.AddExNamespace(array[j]);
							}
						}
					}
				}
			}
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x001550B1 File Offset: 0x00153CB1
		private void SetXPathDefaultNamespace(int attNamespace)
		{
			if (this.MoveToLiteralAttribute(attNamespace) && this.Value.Length != 0)
			{
				this.ReportNYI(this._atoms.XPathDefaultNamespace);
			}
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x001550DC File Offset: 0x00153CDC
		private void SetDefaultCollation(int attCollation)
		{
			if (this.MoveToLiteralAttribute(attCollation))
			{
				string[] array = XmlConvert.SplitString(this.Value);
				int num = 0;
				while (num < array.Length && XmlCollation.Create(array[num], false) == null)
				{
					num++;
				}
				if (num == array.Length)
				{
					this.ReportErrorFC(SR.Xslt_CollationSyntax, Array.Empty<string>());
					return;
				}
				if (array[num] != "http://www.w3.org/2004/10/xpath-functions/collation/codepoint")
				{
					this.ReportNYI(this._atoms.DefaultCollation);
				}
			}
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x00155150 File Offset: 0x00153D50
		private static int PositionAdjustment(XmlNodeType nt)
		{
			switch (nt)
			{
			case XmlNodeType.Element:
				return 1;
			case XmlNodeType.Attribute:
			case XmlNodeType.Text:
			case XmlNodeType.Entity:
				break;
			case XmlNodeType.CDATA:
				return 9;
			case XmlNodeType.EntityReference:
				return 1;
			case XmlNodeType.ProcessingInstruction:
				return 2;
			case XmlNodeType.Comment:
				return 4;
			default:
				if (nt == XmlNodeType.EndElement)
				{
					return 2;
				}
				break;
			}
			return 0;
		}

		// Token: 0x06002C86 RID: 11398 RVA: 0x001551A8 File Offset: 0x00153DA8
		public ISourceLineInfo BuildLineInfo()
		{
			return new SourceLineInfo(this.Uri, this.Start, this.End);
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x001551C4 File Offset: 0x00153DC4
		public ISourceLineInfo BuildNameLineInfo()
		{
			if (this._readerLineInfo == null)
			{
				return this.BuildLineInfo();
			}
			if (this.LocalName == null)
			{
				this.FillupRecord(ref this._records[this._currentRecord]);
			}
			Location start = this.Start;
			int line = start.Line;
			int num = start.Pos + XsltInput.PositionAdjustment(this.NodeType);
			return new SourceLineInfo(this.Uri, new Location(line, num), new Location(line, num + this.QualifiedName.Length));
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x00155248 File Offset: 0x00153E48
		public ISourceLineInfo BuildReaderLineInfo()
		{
			Location location;
			if (this._readerLineInfo != null)
			{
				location = new Location(this._readerLineInfo.LineNumber, this._readerLineInfo.LinePosition);
			}
			else
			{
				location = new Location(0, 0);
			}
			return new SourceLineInfo(this._reader.BaseURI, location, location);
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x00155298 File Offset: 0x00153E98
		public string LookupXmlNamespace(string prefix)
		{
			string text = this._scopeManager.LookupNamespace(prefix);
			if (text != null)
			{
				return text;
			}
			if (prefix.Length == 0)
			{
				return string.Empty;
			}
			this.ReportError(SR.Xslt_InvalidPrefix, new string[]
			{
				prefix
			});
			return null;
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x001552DB File Offset: 0x00153EDB
		public void ReportError(string res, params string[] args)
		{
			this._compiler.ReportError(this.BuildNameLineInfo(), res, args);
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x001552F0 File Offset: 0x00153EF0
		public void ReportErrorFC(string res, params string[] args)
		{
			if (!this.ForwardCompatibility)
			{
				this._compiler.ReportError(this.BuildNameLineInfo(), res, args);
			}
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x0015530D File Offset: 0x00153F0D
		private void ReportNYI(string arg)
		{
			this.ReportErrorFC(SR.Xslt_NotYetImplemented, new string[]
			{
				arg
			});
		}

		// Token: 0x04001913 RID: 6419
		private readonly XmlReader _reader;

		// Token: 0x04001914 RID: 6420
		private readonly IXmlLineInfo _readerLineInfo;

		// Token: 0x04001915 RID: 6421
		private readonly bool _topLevelReader;

		// Token: 0x04001916 RID: 6422
		private readonly CompilerScopeManager<VarPar> _scopeManager;

		// Token: 0x04001917 RID: 6423
		private readonly KeywordsTable _atoms;

		// Token: 0x04001918 RID: 6424
		private readonly Compiler _compiler;

		// Token: 0x04001919 RID: 6425
		private readonly bool _reatomize;

		// Token: 0x0400191A RID: 6426
		private XmlNodeType _nodeType;

		// Token: 0x0400191B RID: 6427
		private XsltInput.Record[] _records = new XsltInput.Record[22];

		// Token: 0x0400191C RID: 6428
		private int _currentRecord;

		// Token: 0x0400191D RID: 6429
		private bool _isEmptyElement;

		// Token: 0x0400191E RID: 6430
		private int _lastTextNode;

		// Token: 0x0400191F RID: 6431
		private int _numAttributes;

		// Token: 0x04001920 RID: 6432
		private XsltInput.ContextInfo _ctxInfo;

		// Token: 0x04001921 RID: 6433
		private bool _attributesRead;

		// Token: 0x04001922 RID: 6434
		private StringConcat _strConcat;

		// Token: 0x04001923 RID: 6435
		private XsltInput.XsltAttribute[] _attributes;

		// Token: 0x04001924 RID: 6436
		private readonly int[] _xsltAttributeNumber = new int[21];

		// Token: 0x02000447 RID: 1095
		public struct DelayedQName
		{
			// Token: 0x06002C8D RID: 11405 RVA: 0x00155324 File Offset: 0x00153F24
			public DelayedQName(ref XsltInput.Record rec)
			{
				this._prefix = rec.prefix;
				this._localName = rec.localName;
			}

			// Token: 0x06002C8E RID: 11406 RVA: 0x0015533E File Offset: 0x00153F3E
			public static implicit operator string(XsltInput.DelayedQName qn)
			{
				if (qn._prefix.Length != 0)
				{
					return qn._prefix + ":" + qn._localName;
				}
				return qn._localName;
			}

			// Token: 0x04001925 RID: 6437
			private readonly string _prefix;

			// Token: 0x04001926 RID: 6438
			private readonly string _localName;
		}

		// Token: 0x02000448 RID: 1096
		public struct XsltAttribute
		{
			// Token: 0x06002C8F RID: 11407 RVA: 0x0015536A File Offset: 0x00153F6A
			public XsltAttribute(string name, int flags)
			{
				this.name = name;
				this.flags = flags;
			}

			// Token: 0x04001927 RID: 6439
			public string name;

			// Token: 0x04001928 RID: 6440
			public int flags;
		}

		// Token: 0x02000449 RID: 1097
		internal class ContextInfo
		{
			// Token: 0x06002C90 RID: 11408 RVA: 0x0015537A File Offset: 0x00153F7A
			internal ContextInfo(ISourceLineInfo lineinfo)
			{
				this.elemNameLi = lineinfo;
				this.endTagLi = lineinfo;
				this.lineInfo = lineinfo;
			}

			// Token: 0x06002C91 RID: 11409 RVA: 0x00155397 File Offset: 0x00153F97
			public ContextInfo(XsltInput input)
			{
				this._elemNameLength = input.QualifiedName.Length;
			}

			// Token: 0x06002C92 RID: 11410 RVA: 0x001553B0 File Offset: 0x00153FB0
			public void AddNamespace(string prefix, string nsUri)
			{
				this.nsList = new NsDecl(this.nsList, prefix, nsUri);
			}

			// Token: 0x06002C93 RID: 11411 RVA: 0x001553C8 File Offset: 0x00153FC8
			public void SaveExtendedLineInfo(XsltInput input)
			{
				if (this.lineInfo.Start.Line == 0)
				{
					this.elemNameLi = (this.endTagLi = null);
					return;
				}
				this.elemNameLi = new SourceLineInfo(this.lineInfo.Uri, this.lineInfo.Start.Line, this.lineInfo.Start.Pos + 1, this.lineInfo.Start.Line, this.lineInfo.Start.Pos + 1 + this._elemNameLength);
				if (!input.IsEmptyElement)
				{
					this.endTagLi = input.BuildLineInfo();
					return;
				}
				this.endTagLi = new XsltInput.ContextInfo.EmptyElementEndTag(this.lineInfo);
			}

			// Token: 0x04001929 RID: 6441
			public NsDecl nsList;

			// Token: 0x0400192A RID: 6442
			public ISourceLineInfo lineInfo;

			// Token: 0x0400192B RID: 6443
			public ISourceLineInfo elemNameLi;

			// Token: 0x0400192C RID: 6444
			public ISourceLineInfo endTagLi;

			// Token: 0x0400192D RID: 6445
			private readonly int _elemNameLength;

			// Token: 0x0200044A RID: 1098
			internal class EmptyElementEndTag : ISourceLineInfo
			{
				// Token: 0x06002C94 RID: 11412 RVA: 0x0015548E File Offset: 0x0015408E
				public EmptyElementEndTag(ISourceLineInfo elementTagLi)
				{
					this._elementTagLi = elementTagLi;
				}

				// Token: 0x17000C8D RID: 3213
				// (get) Token: 0x06002C95 RID: 11413 RVA: 0x0015549D File Offset: 0x0015409D
				public string Uri
				{
					get
					{
						return this._elementTagLi.Uri;
					}
				}

				// Token: 0x17000C8E RID: 3214
				// (get) Token: 0x06002C96 RID: 11414 RVA: 0x001554AA File Offset: 0x001540AA
				public bool IsNoSource
				{
					get
					{
						return this._elementTagLi.IsNoSource;
					}
				}

				// Token: 0x17000C8F RID: 3215
				// (get) Token: 0x06002C97 RID: 11415 RVA: 0x001554B8 File Offset: 0x001540B8
				public Location Start
				{
					get
					{
						return new Location(this._elementTagLi.End.Line, this._elementTagLi.End.Pos - 2);
					}
				}

				// Token: 0x17000C90 RID: 3216
				// (get) Token: 0x06002C98 RID: 11416 RVA: 0x001554F2 File Offset: 0x001540F2
				public Location End
				{
					get
					{
						return this._elementTagLi.End;
					}
				}

				// Token: 0x0400192E RID: 6446
				private readonly ISourceLineInfo _elementTagLi;
			}
		}

		// Token: 0x0200044B RID: 1099
		internal struct Record
		{
			// Token: 0x17000C91 RID: 3217
			// (get) Token: 0x06002C99 RID: 11417 RVA: 0x001554FF File Offset: 0x001540FF
			public string QualifiedName
			{
				get
				{
					if (this.prefix.Length != 0)
					{
						return this.prefix + ":" + this.localName;
					}
					return this.localName;
				}
			}

			// Token: 0x0400192F RID: 6447
			public string localName;

			// Token: 0x04001930 RID: 6448
			public string nsUri;

			// Token: 0x04001931 RID: 6449
			public string prefix;

			// Token: 0x04001932 RID: 6450
			public string value;

			// Token: 0x04001933 RID: 6451
			public string baseUri;

			// Token: 0x04001934 RID: 6452
			public Location start;

			// Token: 0x04001935 RID: 6453
			public Location valueStart;

			// Token: 0x04001936 RID: 6454
			public Location end;
		}
	}
}
