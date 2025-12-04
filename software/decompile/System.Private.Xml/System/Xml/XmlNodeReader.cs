using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200026B RID: 619
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlNodeReader : XmlReader, IXmlNamespaceResolver
	{
		// Token: 0x06001B52 RID: 6994 RVA: 0x000F18B8 File Offset: 0x000F04B8
		public XmlNodeReader(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this._readerNav = new XmlNodeReaderNavigator(node);
			this._curDepth = 0;
			this._readState = ReadState.Initial;
			this._fEOF = false;
			this._nodeType = XmlNodeType.None;
			this._bResolveEntity = false;
			this._bStartFromDocument = false;
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x000F190F File Offset: 0x000F050F
		internal bool IsInReadingStates()
		{
			return this._readState == ReadState.Interactive;
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x000F191A File Offset: 0x000F051A
		public override XmlNodeType NodeType
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return XmlNodeType.None;
				}
				return this._nodeType;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001B55 RID: 6997 RVA: 0x000F192C File Offset: 0x000F052C
		public override string Name
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this._readerNav.Name;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x000F1947 File Offset: 0x000F0547
		public override string LocalName
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this._readerNav.LocalName;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001B57 RID: 6999 RVA: 0x000F1962 File Offset: 0x000F0562
		public override string NamespaceURI
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this._readerNav.NamespaceURI;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001B58 RID: 7000 RVA: 0x000F197D File Offset: 0x000F057D
		public override string Prefix
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this._readerNav.Prefix;
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001B59 RID: 7001 RVA: 0x000F1998 File Offset: 0x000F0598
		public override bool HasValue
		{
			get
			{
				return this.IsInReadingStates() && this._readerNav.HasValue;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x000F19AF File Offset: 0x000F05AF
		public override string Value
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this._readerNav.Value;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001B5B RID: 7003 RVA: 0x000F19CA File Offset: 0x000F05CA
		public override int Depth
		{
			get
			{
				return this._curDepth;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001B5C RID: 7004 RVA: 0x000F19D2 File Offset: 0x000F05D2
		public override string BaseURI
		{
			get
			{
				return this._readerNav.BaseURI;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001B5D RID: 7005 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001B5E RID: 7006 RVA: 0x000F19DF File Offset: 0x000F05DF
		public override bool IsEmptyElement
		{
			get
			{
				return this.IsInReadingStates() && this._readerNav.IsEmptyElement;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001B5F RID: 7007 RVA: 0x000F19F6 File Offset: 0x000F05F6
		public override bool IsDefault
		{
			get
			{
				return this.IsInReadingStates() && this._readerNav.IsDefault;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001B60 RID: 7008 RVA: 0x000F1A0D File Offset: 0x000F060D
		public override XmlSpace XmlSpace
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return XmlSpace.None;
				}
				return this._readerNav.XmlSpace;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001B61 RID: 7009 RVA: 0x000F1A24 File Offset: 0x000F0624
		public override string XmlLang
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this._readerNav.XmlLang;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001B62 RID: 7010 RVA: 0x000F1A3F File Offset: 0x000F063F
		[Nullable(2)]
		public override IXmlSchemaInfo SchemaInfo
		{
			[NullableContext(2)]
			get
			{
				if (!this.IsInReadingStates())
				{
					return null;
				}
				return this._readerNav.SchemaInfo;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x000F1A56 File Offset: 0x000F0656
		public override int AttributeCount
		{
			get
			{
				if (!this.IsInReadingStates() || this._nodeType == XmlNodeType.EndElement)
				{
					return 0;
				}
				return this._readerNav.AttributeCount;
			}
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x000F1A77 File Offset: 0x000F0677
		[return: Nullable(2)]
		public override string GetAttribute(string name)
		{
			if (!this.IsInReadingStates())
			{
				return null;
			}
			return this._readerNav.GetAttribute(name);
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x000F1A90 File Offset: 0x000F0690
		[NullableContext(2)]
		public override string GetAttribute([Nullable(1)] string name, string namespaceURI)
		{
			if (!this.IsInReadingStates())
			{
				return null;
			}
			string ns = (namespaceURI == null) ? string.Empty : namespaceURI;
			return this._readerNav.GetAttribute(name, ns);
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x000F1AC0 File Offset: 0x000F06C0
		public override string GetAttribute(int attributeIndex)
		{
			if (!this.IsInReadingStates())
			{
				throw new ArgumentOutOfRangeException("attributeIndex");
			}
			return this._readerNav.GetAttribute(attributeIndex);
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x000F1AE4 File Offset: 0x000F06E4
		public override bool MoveToAttribute(string name)
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			this._readerNav.ResetMove(ref this._curDepth, ref this._nodeType);
			if (this._readerNav.MoveToAttribute(name))
			{
				this._curDepth++;
				this._nodeType = this._readerNav.NodeType;
				if (this._bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this._readerNav.RollBackMove(ref this._curDepth);
			return false;
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x000F1B64 File Offset: 0x000F0764
		public override bool MoveToAttribute(string name, [Nullable(2)] string namespaceURI)
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			this._readerNav.ResetMove(ref this._curDepth, ref this._nodeType);
			string namespaceURI2 = (namespaceURI == null) ? string.Empty : namespaceURI;
			if (this._readerNav.MoveToAttribute(name, namespaceURI2))
			{
				this._curDepth++;
				this._nodeType = this._readerNav.NodeType;
				if (this._bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this._readerNav.RollBackMove(ref this._curDepth);
			return false;
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x000F1BF0 File Offset: 0x000F07F0
		public override void MoveToAttribute(int attributeIndex)
		{
			if (!this.IsInReadingStates())
			{
				throw new ArgumentOutOfRangeException("attributeIndex");
			}
			this._readerNav.ResetMove(ref this._curDepth, ref this._nodeType);
			try
			{
				if (this.AttributeCount <= 0)
				{
					throw new ArgumentOutOfRangeException("attributeIndex");
				}
				this._readerNav.MoveToAttribute(attributeIndex);
				if (this._bInReadBinary)
				{
					this.FinishReadBinary();
				}
			}
			catch
			{
				this._readerNav.RollBackMove(ref this._curDepth);
				throw;
			}
			this._curDepth++;
			this._nodeType = this._readerNav.NodeType;
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x000F1C9C File Offset: 0x000F089C
		public override bool MoveToFirstAttribute()
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			this._readerNav.ResetMove(ref this._curDepth, ref this._nodeType);
			if (this.AttributeCount > 0)
			{
				this._readerNav.MoveToAttribute(0);
				this._curDepth++;
				this._nodeType = this._readerNav.NodeType;
				if (this._bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this._readerNav.RollBackMove(ref this._curDepth);
			return false;
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x000F1D20 File Offset: 0x000F0920
		public override bool MoveToNextAttribute()
		{
			if (!this.IsInReadingStates() || this._nodeType == XmlNodeType.EndElement)
			{
				return false;
			}
			this._readerNav.LogMove(this._curDepth);
			this._readerNav.ResetToAttribute(ref this._curDepth);
			if (this._readerNav.MoveToNextAttribute(ref this._curDepth))
			{
				this._nodeType = this._readerNav.NodeType;
				if (this._bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this._readerNav.RollBackMove(ref this._curDepth);
			return false;
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x000F1DAC File Offset: 0x000F09AC
		public override bool MoveToElement()
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			this._readerNav.LogMove(this._curDepth);
			this._readerNav.ResetToAttribute(ref this._curDepth);
			if (this._readerNav.MoveToElement())
			{
				this._curDepth--;
				this._nodeType = this._readerNav.NodeType;
				if (this._bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this._readerNav.RollBackMove(ref this._curDepth);
			return false;
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x000F1E33 File Offset: 0x000F0A33
		public override bool Read()
		{
			return this.Read(false);
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x000F1E3C File Offset: 0x000F0A3C
		private bool Read(bool fSkipChildren)
		{
			if (this._fEOF)
			{
				return false;
			}
			if (this._readState == ReadState.Initial)
			{
				if (this._readerNav.NodeType == XmlNodeType.Document || this._readerNav.NodeType == XmlNodeType.DocumentFragment)
				{
					this._bStartFromDocument = true;
					if (!this.ReadNextNode(fSkipChildren))
					{
						this._readState = ReadState.Error;
						return false;
					}
				}
				this.ReSetReadingMarks();
				this._readState = ReadState.Interactive;
				this._nodeType = this._readerNav.NodeType;
				this._curDepth = 0;
				return true;
			}
			if (this._bInReadBinary)
			{
				this.FinishReadBinary();
			}
			if (this._readerNav.CreatedOnAttribute)
			{
				return false;
			}
			this.ReSetReadingMarks();
			bool flag = this.ReadNextNode(fSkipChildren);
			if (flag)
			{
				return true;
			}
			if (this._readState == ReadState.Initial || this._readState == ReadState.Interactive)
			{
				this._readState = ReadState.Error;
			}
			if (this._readState == ReadState.EndOfFile)
			{
				this._nodeType = XmlNodeType.None;
			}
			return false;
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x000F1F14 File Offset: 0x000F0B14
		private bool ReadNextNode(bool fSkipChildren)
		{
			if (this._readState != ReadState.Interactive && this._readState != ReadState.Initial)
			{
				this._nodeType = XmlNodeType.None;
				return false;
			}
			bool flag = !fSkipChildren;
			XmlNodeType nodeType = this._readerNav.NodeType;
			flag = (flag && this._nodeType != XmlNodeType.EndElement && this._nodeType != XmlNodeType.EndEntity && (nodeType == XmlNodeType.Element || (nodeType == XmlNodeType.EntityReference && this._bResolveEntity) || ((this._readerNav.NodeType == XmlNodeType.Document || this._readerNav.NodeType == XmlNodeType.DocumentFragment) && this._readState == ReadState.Initial)));
			if (flag)
			{
				if (this._readerNav.MoveToFirstChild())
				{
					this._nodeType = this._readerNav.NodeType;
					this._curDepth++;
					if (this._bResolveEntity)
					{
						this._bResolveEntity = false;
					}
					return true;
				}
				if (this._readerNav.NodeType == XmlNodeType.Element && !this._readerNav.IsEmptyElement)
				{
					this._nodeType = XmlNodeType.EndElement;
					return true;
				}
				if (this._readerNav.NodeType == XmlNodeType.EntityReference && this._bResolveEntity)
				{
					this._bResolveEntity = false;
					this._nodeType = XmlNodeType.EndEntity;
					return true;
				}
				return this.ReadForward(fSkipChildren);
			}
			else
			{
				if (this._readerNav.NodeType == XmlNodeType.EntityReference && this._bResolveEntity)
				{
					if (this._readerNav.MoveToFirstChild())
					{
						this._nodeType = this._readerNav.NodeType;
						this._curDepth++;
					}
					else
					{
						this._nodeType = XmlNodeType.EndEntity;
					}
					this._bResolveEntity = false;
					return true;
				}
				return this.ReadForward(fSkipChildren);
			}
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000F2097 File Offset: 0x000F0C97
		private void SetEndOfFile()
		{
			this._fEOF = true;
			this._readState = ReadState.EndOfFile;
			this._nodeType = XmlNodeType.None;
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000F20AE File Offset: 0x000F0CAE
		private bool ReadAtZeroLevel(bool fSkipChildren)
		{
			if (!fSkipChildren && this._nodeType != XmlNodeType.EndElement && this._readerNav.NodeType == XmlNodeType.Element && !this._readerNav.IsEmptyElement)
			{
				this._nodeType = XmlNodeType.EndElement;
				return true;
			}
			this.SetEndOfFile();
			return false;
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x000F20EC File Offset: 0x000F0CEC
		private bool ReadForward(bool fSkipChildren)
		{
			if (this._readState == ReadState.Error)
			{
				return false;
			}
			if (!this._bStartFromDocument && this._curDepth == 0)
			{
				return this.ReadAtZeroLevel(fSkipChildren);
			}
			if (this._readerNav.MoveToNext())
			{
				this._nodeType = this._readerNav.NodeType;
				return true;
			}
			if (this._curDepth == 0)
			{
				return this.ReadAtZeroLevel(fSkipChildren);
			}
			if (!this._readerNav.MoveToParent())
			{
				return false;
			}
			if (this._readerNav.NodeType == XmlNodeType.Element)
			{
				this._curDepth--;
				this._nodeType = XmlNodeType.EndElement;
				return true;
			}
			if (this._readerNav.NodeType == XmlNodeType.EntityReference)
			{
				this._curDepth--;
				this._nodeType = XmlNodeType.EndEntity;
				return true;
			}
			return true;
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x000F21A8 File Offset: 0x000F0DA8
		private void ReSetReadingMarks()
		{
			this._readerNav.ResetMove(ref this._curDepth, ref this._nodeType);
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x000F21C1 File Offset: 0x000F0DC1
		public override bool EOF
		{
			get
			{
				return this._readState != ReadState.Closed && this._fEOF;
			}
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x000F21D4 File Offset: 0x000F0DD4
		public override void Close()
		{
			this._readState = ReadState.Closed;
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x000F21DD File Offset: 0x000F0DDD
		public override ReadState ReadState
		{
			get
			{
				return this._readState;
			}
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x000F21E5 File Offset: 0x000F0DE5
		public override void Skip()
		{
			this.Read(true);
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x000F21EF File Offset: 0x000F0DEF
		public override string ReadString()
		{
			if (this.NodeType == XmlNodeType.EntityReference && this._bResolveEntity && !this.Read())
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
			return base.ReadString();
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001B79 RID: 7033 RVA: 0x000A9486 File Offset: 0x000A8086
		public override bool HasAttributes
		{
			get
			{
				return this.AttributeCount > 0;
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x000F221B File Offset: 0x000F0E1B
		public override XmlNameTable NameTable
		{
			get
			{
				return this._readerNav.NameTable;
			}
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x000F2228 File Offset: 0x000F0E28
		[return: Nullable(2)]
		public override string LookupNamespace(string prefix)
		{
			if (!this.IsInReadingStates())
			{
				return null;
			}
			string text = this._readerNav.LookupNamespace(prefix);
			if (text != null && text.Length == 0)
			{
				return null;
			}
			return text;
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x000F225A File Offset: 0x000F0E5A
		public override void ResolveEntity()
		{
			if (!this.IsInReadingStates() || this._nodeType != XmlNodeType.EntityReference)
			{
				throw new InvalidOperationException(SR.Xnr_ResolveEntity);
			}
			this._bResolveEntity = true;
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x000F227F File Offset: 0x000F0E7F
		public override bool ReadAttributeValue()
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			if (this._readerNav.ReadAttributeValue(ref this._curDepth, ref this._bResolveEntity, ref this._nodeType))
			{
				this._bInReadBinary = false;
				return true;
			}
			return false;
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001B7E RID: 7038 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x000F22B4 File Offset: 0x000F0EB4
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this._readState != ReadState.Interactive)
			{
				return 0;
			}
			if (!this._bInReadBinary)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
			}
			this._bInReadBinary = false;
			int result = this._readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this._bInReadBinary = true;
			return result;
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000F2304 File Offset: 0x000F0F04
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this._readState != ReadState.Interactive)
			{
				return 0;
			}
			if (!this._bInReadBinary)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
			}
			this._bInReadBinary = false;
			int result = this._readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this._bInReadBinary = true;
			return result;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x000F2354 File Offset: 0x000F0F54
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this._readState != ReadState.Interactive)
			{
				return 0;
			}
			if (!this._bInReadBinary)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
			}
			this._bInReadBinary = false;
			int result = this._readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this._bInReadBinary = true;
			return result;
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x000F23A4 File Offset: 0x000F0FA4
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this._readState != ReadState.Interactive)
			{
				return 0;
			}
			if (!this._bInReadBinary)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
			}
			this._bInReadBinary = false;
			int result = this._readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this._bInReadBinary = true;
			return result;
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000F23F4 File Offset: 0x000F0FF4
		private void FinishReadBinary()
		{
			this._bInReadBinary = false;
			this._readBinaryHelper.Finish();
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000F2408 File Offset: 0x000F1008
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._readerNav.GetNamespacesInScope(scope);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000F2416 File Offset: 0x000F1016
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this._readerNav.LookupPrefix(namespaceName);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000F2424 File Offset: 0x000F1024
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			if (!this.IsInReadingStates())
			{
				return this._readerNav.DefaultLookupNamespace(prefix);
			}
			string text = this._readerNav.LookupNamespace(prefix);
			if (text != null)
			{
				text = this._readerNav.NameTable.Add(text);
			}
			return text;
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001B87 RID: 7047 RVA: 0x000F2469 File Offset: 0x000F1069
		[Nullable(2)]
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this._readerNav.Document.DtdSchemaInfo;
			}
		}

		// Token: 0x04000DDE RID: 3550
		private readonly XmlNodeReaderNavigator _readerNav;

		// Token: 0x04000DDF RID: 3551
		private XmlNodeType _nodeType;

		// Token: 0x04000DE0 RID: 3552
		private int _curDepth;

		// Token: 0x04000DE1 RID: 3553
		private ReadState _readState;

		// Token: 0x04000DE2 RID: 3554
		private bool _fEOF;

		// Token: 0x04000DE3 RID: 3555
		private bool _bResolveEntity;

		// Token: 0x04000DE4 RID: 3556
		private bool _bStartFromDocument;

		// Token: 0x04000DE5 RID: 3557
		private bool _bInReadBinary;

		// Token: 0x04000DE6 RID: 3558
		private ReadContentAsBinaryHelper _readBinaryHelper;
	}
}
