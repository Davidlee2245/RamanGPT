using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000162 RID: 354
	internal sealed class XmlSubtreeReader : XmlWrappingReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06001094 RID: 4244 RVA: 0x000AC100 File Offset: 0x000AAD00
		internal XmlSubtreeReader(XmlReader reader) : base(reader)
		{
			this._initialDepth = reader.Depth;
			this._state = XmlSubtreeReader.State.Initial;
			this._nsManager = new XmlNamespaceManager(reader.NameTable);
			this._xmlns = reader.NameTable.Add("xmlns");
			this._xmlnsUri = reader.NameTable.Add("http://www.w3.org/2000/xmlns/");
			this._tmpNode = new XmlSubtreeReader.NodeData(XmlNodeType.None, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			this.SetCurrentNode(this._tmpNode);
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x000AC1A3 File Offset: 0x000AADA3
		public override XmlNodeType NodeType
		{
			get
			{
				if (!this._useCurNode)
				{
					return this.reader.NodeType;
				}
				return this._curNode.type;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x000AC1C4 File Offset: 0x000AADC4
		public override string Name
		{
			get
			{
				if (!this._useCurNode)
				{
					return this.reader.Name;
				}
				return this._curNode.name;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x000AC1E5 File Offset: 0x000AADE5
		public override string LocalName
		{
			get
			{
				if (!this._useCurNode)
				{
					return this.reader.LocalName;
				}
				return this._curNode.localName;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x000AC206 File Offset: 0x000AAE06
		public override string NamespaceURI
		{
			get
			{
				if (!this._useCurNode)
				{
					return this.reader.NamespaceURI;
				}
				return this._curNode.namespaceUri;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x000AC227 File Offset: 0x000AAE27
		public override string Prefix
		{
			get
			{
				if (!this._useCurNode)
				{
					return this.reader.Prefix;
				}
				return this._curNode.prefix;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x000AC248 File Offset: 0x000AAE48
		public override string Value
		{
			get
			{
				if (!this._useCurNode)
				{
					return this.reader.Value;
				}
				return this._curNode.value;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x000AC26C File Offset: 0x000AAE6C
		public override int Depth
		{
			get
			{
				int num = this.reader.Depth - this._initialDepth;
				if (this._curNsAttr != -1)
				{
					if (this._curNode.type == XmlNodeType.Text)
					{
						num += 2;
					}
					else
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x000AC2AE File Offset: 0x000AAEAE
		public override string BaseURI
		{
			get
			{
				return this.reader.BaseURI;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x000AC2BB File Offset: 0x000AAEBB
		public override bool IsEmptyElement
		{
			get
			{
				return this.reader.IsEmptyElement;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x000AC2C8 File Offset: 0x000AAEC8
		public override bool EOF
		{
			get
			{
				return this._state == XmlSubtreeReader.State.EndOfFile || this._state == XmlSubtreeReader.State.Closed;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x000AC2DE File Offset: 0x000AAEDE
		public override ReadState ReadState
		{
			get
			{
				if (this.reader.ReadState == ReadState.Error)
				{
					return ReadState.Error;
				}
				if (this._state <= XmlSubtreeReader.State.Closed)
				{
					return (ReadState)this._state;
				}
				return ReadState.Interactive;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x000AC301 File Offset: 0x000AAF01
		public override XmlNameTable NameTable
		{
			get
			{
				return this.reader.NameTable;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x000AC30E File Offset: 0x000AAF0E
		public override int AttributeCount
		{
			get
			{
				if (!this.InAttributeActiveState)
				{
					return 0;
				}
				return this.reader.AttributeCount + this._nsAttrCount;
			}
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x000AC32C File Offset: 0x000AAF2C
		public override string GetAttribute(string name)
		{
			if (!this.InAttributeActiveState)
			{
				return null;
			}
			string attribute = this.reader.GetAttribute(name);
			if (attribute != null)
			{
				return attribute;
			}
			for (int i = 0; i < this._nsAttrCount; i++)
			{
				if (name == this._nsAttributes[i].name)
				{
					return this._nsAttributes[i].value;
				}
			}
			return null;
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x000AC38C File Offset: 0x000AAF8C
		public override string GetAttribute(string name, string namespaceURI)
		{
			if (!this.InAttributeActiveState)
			{
				return null;
			}
			string attribute = this.reader.GetAttribute(name, namespaceURI);
			if (attribute != null)
			{
				return attribute;
			}
			for (int i = 0; i < this._nsAttrCount; i++)
			{
				if (name == this._nsAttributes[i].localName && namespaceURI == this._xmlnsUri)
				{
					return this._nsAttributes[i].value;
				}
			}
			return null;
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x000AC3FC File Offset: 0x000AAFFC
		public override string GetAttribute(int i)
		{
			if (!this.InAttributeActiveState)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			int attributeCount = this.reader.AttributeCount;
			if (i < attributeCount)
			{
				return this.reader.GetAttribute(i);
			}
			if (i - attributeCount < this._nsAttrCount)
			{
				return this._nsAttributes[i - attributeCount].value;
			}
			throw new ArgumentOutOfRangeException("i");
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x000AC460 File Offset: 0x000AB060
		public override bool MoveToAttribute(string name)
		{
			if (!this.InAttributeActiveState)
			{
				return false;
			}
			if (this.reader.MoveToAttribute(name))
			{
				this._curNsAttr = -1;
				this._useCurNode = false;
				return true;
			}
			for (int i = 0; i < this._nsAttrCount; i++)
			{
				if (name == this._nsAttributes[i].name)
				{
					this.MoveToNsAttribute(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x000AC4C8 File Offset: 0x000AB0C8
		public override bool MoveToAttribute(string name, string ns)
		{
			if (!this.InAttributeActiveState)
			{
				return false;
			}
			if (this.reader.MoveToAttribute(name, ns))
			{
				this._curNsAttr = -1;
				this._useCurNode = false;
				return true;
			}
			for (int i = 0; i < this._nsAttrCount; i++)
			{
				if (name == this._nsAttributes[i].localName && ns == this._xmlnsUri)
				{
					this.MoveToNsAttribute(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x000AC53C File Offset: 0x000AB13C
		public override void MoveToAttribute(int i)
		{
			if (!this.InAttributeActiveState)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			int attributeCount = this.reader.AttributeCount;
			if (i < attributeCount)
			{
				this.reader.MoveToAttribute(i);
				this._curNsAttr = -1;
				this._useCurNode = false;
				return;
			}
			if (i - attributeCount < this._nsAttrCount)
			{
				this.MoveToNsAttribute(i - attributeCount);
				return;
			}
			throw new ArgumentOutOfRangeException("i");
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x000AC5A6 File Offset: 0x000AB1A6
		public override bool MoveToFirstAttribute()
		{
			if (!this.InAttributeActiveState)
			{
				return false;
			}
			if (this.reader.MoveToFirstAttribute())
			{
				this._useCurNode = false;
				return true;
			}
			if (this._nsAttrCount > 0)
			{
				this.MoveToNsAttribute(0);
				return true;
			}
			return false;
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x000AC5DC File Offset: 0x000AB1DC
		public override bool MoveToNextAttribute()
		{
			if (!this.InAttributeActiveState)
			{
				return false;
			}
			if (this._curNsAttr == -1 && this.reader.MoveToNextAttribute())
			{
				return true;
			}
			if (this._curNsAttr + 1 < this._nsAttrCount)
			{
				this.MoveToNsAttribute(this._curNsAttr + 1);
				return true;
			}
			return false;
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x000AC62C File Offset: 0x000AB22C
		public override bool MoveToElement()
		{
			if (!this.InAttributeActiveState)
			{
				return false;
			}
			this._useCurNode = false;
			if (this._curNsAttr >= 0)
			{
				this._curNsAttr = -1;
				return true;
			}
			return this.reader.MoveToElement();
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x000AC65C File Offset: 0x000AB25C
		public override bool ReadAttributeValue()
		{
			if (!this.InAttributeActiveState)
			{
				return false;
			}
			if (this._curNsAttr == -1)
			{
				return this.reader.ReadAttributeValue();
			}
			if (this._curNode.type == XmlNodeType.Text)
			{
				return false;
			}
			this._tmpNode.type = XmlNodeType.Text;
			this._tmpNode.value = this._curNode.value;
			this.SetCurrentNode(this._tmpNode);
			return true;
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x000AC6C8 File Offset: 0x000AB2C8
		public override bool Read()
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
				this._useCurNode = false;
				this._state = XmlSubtreeReader.State.Interactive;
				this.ProcessNamespaces();
				return true;
			case XmlSubtreeReader.State.Interactive:
				break;
			case XmlSubtreeReader.State.Error:
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				return false;
			case XmlSubtreeReader.State.PopNamespaceScope:
				this._nsManager.PopScope();
				goto IL_E5;
			case XmlSubtreeReader.State.ClearNsAttributes:
				goto IL_E5;
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
				return this.FinishReadElementContentAsBinary() && this.Read();
			case XmlSubtreeReader.State.ReadContentAsBase64:
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				return this.FinishReadContentAsBinary() && this.Read();
			default:
				return false;
			}
			IL_54:
			this._curNsAttr = -1;
			this._useCurNode = false;
			this.reader.MoveToElement();
			if (this.reader.Depth == this._initialDepth && (this.reader.NodeType == XmlNodeType.EndElement || (this.reader.NodeType == XmlNodeType.Element && this.reader.IsEmptyElement)))
			{
				this._state = XmlSubtreeReader.State.EndOfFile;
				this.SetEmptyNode();
				return false;
			}
			if (this.reader.Read())
			{
				this.ProcessNamespaces();
				return true;
			}
			this.SetEmptyNode();
			return false;
			IL_E5:
			this._nsAttrCount = 0;
			this._state = XmlSubtreeReader.State.Interactive;
			goto IL_54;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x000AC7F0 File Offset: 0x000AB3F0
		public override void Close()
		{
			if (this._state == XmlSubtreeReader.State.Closed)
			{
				return;
			}
			try
			{
				if (this._state != XmlSubtreeReader.State.EndOfFile)
				{
					this.reader.MoveToElement();
					if (this.reader.Depth == this._initialDepth && this.reader.NodeType == XmlNodeType.Element && !this.reader.IsEmptyElement)
					{
						this.reader.Read();
					}
					while (this.reader.Depth > this._initialDepth && this.reader.Read())
					{
					}
				}
			}
			catch
			{
			}
			finally
			{
				this._curNsAttr = -1;
				this._useCurNode = false;
				this._state = XmlSubtreeReader.State.Closed;
				this.SetEmptyNode();
			}
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x000AC8B4 File Offset: 0x000AB4B4
		public override void Skip()
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
				this.Read();
				return;
			case XmlSubtreeReader.State.Interactive:
				break;
			case XmlSubtreeReader.State.Error:
				return;
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				return;
			case XmlSubtreeReader.State.PopNamespaceScope:
				this._nsManager.PopScope();
				goto IL_11A;
			case XmlSubtreeReader.State.ClearNsAttributes:
				goto IL_11A;
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
				if (this.FinishReadElementContentAsBinary())
				{
					this.Skip();
					return;
				}
				return;
			case XmlSubtreeReader.State.ReadContentAsBase64:
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				if (this.FinishReadContentAsBinary())
				{
					this.Skip();
					return;
				}
				return;
			default:
				return;
			}
			IL_42:
			this._curNsAttr = -1;
			this._useCurNode = false;
			this.reader.MoveToElement();
			if (this.reader.Depth == this._initialDepth)
			{
				if (this.reader.NodeType == XmlNodeType.Element && !this.reader.IsEmptyElement && this.reader.Read())
				{
					while (this.reader.NodeType != XmlNodeType.EndElement && this.reader.Depth > this._initialDepth)
					{
						this.reader.Skip();
					}
				}
				this._state = XmlSubtreeReader.State.EndOfFile;
				this.SetEmptyNode();
				return;
			}
			if (this.reader.NodeType == XmlNodeType.Element && !this.reader.IsEmptyElement)
			{
				this._nsManager.PopScope();
			}
			this.reader.Skip();
			this.ProcessNamespaces();
			return;
			IL_11A:
			this._nsAttrCount = 0;
			this._state = XmlSubtreeReader.State.Interactive;
			goto IL_42;
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x000ACA10 File Offset: 0x000AB610
		public override object ReadContentAsObject()
		{
			object result;
			try
			{
				this.InitReadContentAsType("ReadContentAsObject");
				object obj = this.reader.ReadContentAsObject();
				this.FinishReadContentAsType();
				result = obj;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x000ACA5C File Offset: 0x000AB65C
		public override bool ReadContentAsBoolean()
		{
			bool result;
			try
			{
				this.InitReadContentAsType("ReadContentAsBoolean");
				bool flag = this.reader.ReadContentAsBoolean();
				this.FinishReadContentAsType();
				result = flag;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x000ACAA8 File Offset: 0x000AB6A8
		public override DateTime ReadContentAsDateTime()
		{
			DateTime result;
			try
			{
				this.InitReadContentAsType("ReadContentAsDateTime");
				DateTime dateTime = this.reader.ReadContentAsDateTime();
				this.FinishReadContentAsType();
				result = dateTime;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x000ACAF4 File Offset: 0x000AB6F4
		public override double ReadContentAsDouble()
		{
			double result;
			try
			{
				this.InitReadContentAsType("ReadContentAsDouble");
				double num = this.reader.ReadContentAsDouble();
				this.FinishReadContentAsType();
				result = num;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x000ACB40 File Offset: 0x000AB740
		public override float ReadContentAsFloat()
		{
			float result;
			try
			{
				this.InitReadContentAsType("ReadContentAsFloat");
				float num = this.reader.ReadContentAsFloat();
				this.FinishReadContentAsType();
				result = num;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x000ACB8C File Offset: 0x000AB78C
		public override decimal ReadContentAsDecimal()
		{
			decimal result;
			try
			{
				this.InitReadContentAsType("ReadContentAsDecimal");
				decimal num = this.reader.ReadContentAsDecimal();
				this.FinishReadContentAsType();
				result = num;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x000ACBD8 File Offset: 0x000AB7D8
		public override int ReadContentAsInt()
		{
			int result;
			try
			{
				this.InitReadContentAsType("ReadContentAsInt");
				int num = this.reader.ReadContentAsInt();
				this.FinishReadContentAsType();
				result = num;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x000ACC24 File Offset: 0x000AB824
		public override long ReadContentAsLong()
		{
			long result;
			try
			{
				this.InitReadContentAsType("ReadContentAsLong");
				long num = this.reader.ReadContentAsLong();
				this.FinishReadContentAsType();
				result = num;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x000ACC70 File Offset: 0x000AB870
		public override string ReadContentAsString()
		{
			string result;
			try
			{
				this.InitReadContentAsType("ReadContentAsString");
				string text = this.reader.ReadContentAsString();
				this.FinishReadContentAsType();
				result = text;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x000ACCBC File Offset: 0x000AB8BC
		public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			object result;
			try
			{
				this.InitReadContentAsType("ReadContentAs");
				object obj = this.reader.ReadContentAs(returnType, namespaceResolver);
				this.FinishReadContentAsType();
				result = obj;
			}
			catch
			{
				this._state = XmlSubtreeReader.State.Error;
				throw;
			}
			return result;
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x000ACD08 File Offset: 0x000AB908
		public override bool CanReadBinaryContent
		{
			get
			{
				return this.reader.CanReadBinaryContent;
			}
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x000ACD18 File Offset: 0x000AB918
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
			case XmlSubtreeReader.State.Error:
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				return 0;
			case XmlSubtreeReader.State.Interactive:
				this._state = XmlSubtreeReader.State.ReadContentAsBase64;
				break;
			case XmlSubtreeReader.State.PopNamespaceScope:
			case XmlSubtreeReader.State.ClearNsAttributes:
			{
				XmlNodeType nodeType = this.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Element:
					throw base.CreateReadContentAsException("ReadContentAsBase64");
				case XmlNodeType.Attribute:
					if (this._curNsAttr != -1 && this.reader.CanReadBinaryContent)
					{
						this.CheckBuffer(buffer, index, count);
						if (count == 0)
						{
							return 0;
						}
						if (this._nsIncReadOffset == 0)
						{
							if (this._binDecoder != null && this._binDecoder is Base64Decoder)
							{
								this._binDecoder.Reset();
							}
							else
							{
								this._binDecoder = new Base64Decoder();
							}
						}
						if (this._nsIncReadOffset == this._curNode.value.Length)
						{
							return 0;
						}
						this._binDecoder.SetNextOutputBuffer(buffer, index, count);
						this._nsIncReadOffset += this._binDecoder.Decode(this._curNode.value, this._nsIncReadOffset, this._curNode.value.Length - this._nsIncReadOffset);
						return this._binDecoder.DecodedCount;
					}
					break;
				case XmlNodeType.Text:
					break;
				default:
					if (nodeType != XmlNodeType.EndElement)
					{
						return 0;
					}
					return 0;
				}
				return this.reader.ReadContentAsBase64(buffer, index, count);
			}
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
			case XmlSubtreeReader.State.ReadContentAsBase64:
				break;
			default:
				return 0;
			}
			int num = this.reader.ReadContentAsBase64(buffer, index, count);
			if (num == 0)
			{
				this._state = XmlSubtreeReader.State.Interactive;
				this.ProcessNamespaces();
			}
			return num;
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x000ACEB4 File Offset: 0x000ABAB4
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
			case XmlSubtreeReader.State.Error:
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				return 0;
			case XmlSubtreeReader.State.Interactive:
			case XmlSubtreeReader.State.PopNamespaceScope:
			case XmlSubtreeReader.State.ClearNsAttributes:
				if (!this.InitReadElementContentAsBinary(XmlSubtreeReader.State.ReadElementContentAsBase64))
				{
					return 0;
				}
				break;
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
				break;
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
			case XmlSubtreeReader.State.ReadContentAsBase64:
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
			default:
				return 0;
			}
			int num = this.reader.ReadContentAsBase64(buffer, index, count);
			if (num > 0 || count == 0)
			{
				return num;
			}
			if (this.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException(SR.Xml_InvalidNodeType, this.reader.NodeType.ToString(), this.reader as IXmlLineInfo);
			}
			this._state = XmlSubtreeReader.State.Interactive;
			this.ProcessNamespaces();
			if (this.reader.Depth == this._initialDepth)
			{
				this._state = XmlSubtreeReader.State.EndOfFile;
				this.SetEmptyNode();
			}
			else
			{
				this.Read();
			}
			return 0;
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x000ACFA4 File Offset: 0x000ABBA4
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
			case XmlSubtreeReader.State.Error:
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				return 0;
			case XmlSubtreeReader.State.Interactive:
				this._state = XmlSubtreeReader.State.ReadContentAsBinHex;
				break;
			case XmlSubtreeReader.State.PopNamespaceScope:
			case XmlSubtreeReader.State.ClearNsAttributes:
			{
				XmlNodeType nodeType = this.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Element:
					throw base.CreateReadContentAsException("ReadContentAsBinHex");
				case XmlNodeType.Attribute:
					if (this._curNsAttr != -1 && this.reader.CanReadBinaryContent)
					{
						this.CheckBuffer(buffer, index, count);
						if (count == 0)
						{
							return 0;
						}
						if (this._nsIncReadOffset == 0)
						{
							if (this._binDecoder != null && this._binDecoder is BinHexDecoder)
							{
								this._binDecoder.Reset();
							}
							else
							{
								this._binDecoder = new BinHexDecoder();
							}
						}
						if (this._nsIncReadOffset == this._curNode.value.Length)
						{
							return 0;
						}
						this._binDecoder.SetNextOutputBuffer(buffer, index, count);
						this._nsIncReadOffset += this._binDecoder.Decode(this._curNode.value, this._nsIncReadOffset, this._curNode.value.Length - this._nsIncReadOffset);
						return this._binDecoder.DecodedCount;
					}
					break;
				case XmlNodeType.Text:
					break;
				default:
					if (nodeType != XmlNodeType.EndElement)
					{
						return 0;
					}
					return 0;
				}
				return this.reader.ReadContentAsBinHex(buffer, index, count);
			}
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
			case XmlSubtreeReader.State.ReadContentAsBase64:
				throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				break;
			default:
				return 0;
			}
			int num = this.reader.ReadContentAsBinHex(buffer, index, count);
			if (num == 0)
			{
				this._state = XmlSubtreeReader.State.Interactive;
				this.ProcessNamespaces();
			}
			return num;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x000AD140 File Offset: 0x000ABD40
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
			case XmlSubtreeReader.State.Error:
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				return 0;
			case XmlSubtreeReader.State.Interactive:
			case XmlSubtreeReader.State.PopNamespaceScope:
			case XmlSubtreeReader.State.ClearNsAttributes:
				if (!this.InitReadElementContentAsBinary(XmlSubtreeReader.State.ReadElementContentAsBinHex))
				{
					return 0;
				}
				break;
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
			case XmlSubtreeReader.State.ReadContentAsBase64:
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
				break;
			default:
				return 0;
			}
			int num = this.reader.ReadContentAsBinHex(buffer, index, count);
			if (num > 0 || count == 0)
			{
				return num;
			}
			if (this.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException(SR.Xml_InvalidNodeType, this.reader.NodeType.ToString(), this.reader as IXmlLineInfo);
			}
			this._state = XmlSubtreeReader.State.Interactive;
			this.ProcessNamespaces();
			if (this.reader.Depth == this._initialDepth)
			{
				this._state = XmlSubtreeReader.State.EndOfFile;
				this.SetEmptyNode();
			}
			else
			{
				this.Read();
			}
			return 0;
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x000AD22D File Offset: 0x000ABE2D
		public override bool CanReadValueChunk
		{
			get
			{
				return this.reader.CanReadValueChunk;
			}
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x000AD23C File Offset: 0x000ABE3C
		public override int ReadValueChunk(char[] buffer, int index, int count)
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
			case XmlSubtreeReader.State.Error:
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				return 0;
			case XmlSubtreeReader.State.Interactive:
				break;
			case XmlSubtreeReader.State.PopNamespaceScope:
			case XmlSubtreeReader.State.ClearNsAttributes:
				if (this._curNsAttr != -1 && this.reader.CanReadValueChunk)
				{
					this.CheckBuffer(buffer, index, count);
					int num = this._curNode.value.Length - this._nsIncReadOffset;
					if (num > count)
					{
						num = count;
					}
					if (num > 0)
					{
						this._curNode.value.CopyTo(this._nsIncReadOffset, buffer, index, num);
					}
					this._nsIncReadOffset += num;
					return num;
				}
				break;
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
			case XmlSubtreeReader.State.ReadContentAsBase64:
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				throw new InvalidOperationException(SR.Xml_MixingReadValueChunkWithBinary);
			default:
				return 0;
			}
			return this.reader.ReadValueChunk(buffer, index, count);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x000AD30E File Offset: 0x000ABF0E
		public override string LookupNamespace(string prefix)
		{
			return ((IXmlNamespaceResolver)this).LookupNamespace(prefix);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x000AD317 File Offset: 0x000ABF17
		protected override void Dispose(bool disposing)
		{
			this.Close();
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x000AD320 File Offset: 0x000ABF20
		int IXmlLineInfo.LineNumber
		{
			get
			{
				if (!this._useCurNode)
				{
					IXmlLineInfo xmlLineInfo = this.reader as IXmlLineInfo;
					if (xmlLineInfo != null)
					{
						return xmlLineInfo.LineNumber;
					}
				}
				return 0;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x000AD34C File Offset: 0x000ABF4C
		int IXmlLineInfo.LinePosition
		{
			get
			{
				if (!this._useCurNode)
				{
					IXmlLineInfo xmlLineInfo = this.reader as IXmlLineInfo;
					if (xmlLineInfo != null)
					{
						return xmlLineInfo.LinePosition;
					}
				}
				return 0;
			}
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x000AD378 File Offset: 0x000ABF78
		bool IXmlLineInfo.HasLineInfo()
		{
			return this.reader is IXmlLineInfo;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x000AD388 File Offset: 0x000ABF88
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			if (!this.InNamespaceActiveState)
			{
				return new Dictionary<string, string>();
			}
			return this._nsManager.GetNamespacesInScope(scope);
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x000AD3A4 File Offset: 0x000ABFA4
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			if (!this.InNamespaceActiveState)
			{
				return null;
			}
			return this._nsManager.LookupNamespace(prefix);
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x000AD3BC File Offset: 0x000ABFBC
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			if (!this.InNamespaceActiveState)
			{
				return null;
			}
			return this._nsManager.LookupPrefix(namespaceName);
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x000AD3D4 File Offset: 0x000ABFD4
		private void ProcessNamespaces()
		{
			XmlNodeType nodeType = this.reader.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType != XmlNodeType.EndElement)
				{
					return;
				}
				this._state = XmlSubtreeReader.State.PopNamespaceScope;
			}
			else
			{
				this._nsManager.PushScope();
				string text = this.reader.Prefix;
				string namespaceURI = this.reader.NamespaceURI;
				if (this._nsManager.LookupNamespace(text) != namespaceURI)
				{
					this.AddNamespace(text, namespaceURI);
				}
				if (this.reader.MoveToFirstAttribute())
				{
					do
					{
						text = this.reader.Prefix;
						namespaceURI = this.reader.NamespaceURI;
						if (Ref.Equal(namespaceURI, this._xmlnsUri))
						{
							if (text.Length == 0)
							{
								this._nsManager.AddNamespace(string.Empty, this.reader.Value);
								this.RemoveNamespace(string.Empty, this._xmlns);
							}
							else
							{
								text = this.reader.LocalName;
								this._nsManager.AddNamespace(text, this.reader.Value);
								this.RemoveNamespace(this._xmlns, text);
							}
						}
						else if (text.Length != 0 && this._nsManager.LookupNamespace(text) != namespaceURI)
						{
							this.AddNamespace(text, namespaceURI);
						}
					}
					while (this.reader.MoveToNextAttribute());
					this.reader.MoveToElement();
				}
				if (this.reader.IsEmptyElement)
				{
					this._state = XmlSubtreeReader.State.PopNamespaceScope;
					return;
				}
			}
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x000AD534 File Offset: 0x000AC134
		private void AddNamespace(string prefix, string ns)
		{
			this._nsManager.AddNamespace(prefix, ns);
			int nsAttrCount = this._nsAttrCount;
			this._nsAttrCount = nsAttrCount + 1;
			int num = nsAttrCount;
			if (this._nsAttributes == null)
			{
				this._nsAttributes = new XmlSubtreeReader.NodeData[this.InitialNamespaceAttributeCount];
			}
			if (num == this._nsAttributes.Length)
			{
				XmlSubtreeReader.NodeData[] array = new XmlSubtreeReader.NodeData[this._nsAttributes.Length * 2];
				Array.Copy(this._nsAttributes, array, num);
				this._nsAttributes = array;
			}
			string localName;
			string prefix2;
			string name;
			if (prefix.Length == 0)
			{
				localName = this._xmlns;
				prefix2 = string.Empty;
				name = this._xmlns;
			}
			else
			{
				localName = prefix;
				prefix2 = this._xmlns;
				name = this.reader.NameTable.Add(this._xmlns + ":" + prefix);
			}
			if (this._nsAttributes[num] == null)
			{
				this._nsAttributes[num] = new XmlSubtreeReader.NodeData(XmlNodeType.Attribute, localName, prefix2, name, this._xmlnsUri, ns);
			}
			else
			{
				this._nsAttributes[num].Set(XmlNodeType.Attribute, localName, prefix2, name, this._xmlnsUri, ns);
			}
			this._state = XmlSubtreeReader.State.ClearNsAttributes;
			this._curNsAttr = -1;
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x000AD644 File Offset: 0x000AC244
		private void RemoveNamespace(string prefix, string localName)
		{
			for (int i = 0; i < this._nsAttrCount; i++)
			{
				if (Ref.Equal(prefix, this._nsAttributes[i].prefix) && Ref.Equal(localName, this._nsAttributes[i].localName))
				{
					if (i < this._nsAttrCount - 1)
					{
						XmlSubtreeReader.NodeData nodeData = this._nsAttributes[i];
						this._nsAttributes[i] = this._nsAttributes[this._nsAttrCount - 1];
						this._nsAttributes[this._nsAttrCount - 1] = nodeData;
					}
					this._nsAttrCount--;
					return;
				}
			}
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x000AD6D9 File Offset: 0x000AC2D9
		private void MoveToNsAttribute(int index)
		{
			this.reader.MoveToElement();
			this._curNsAttr = index;
			this._nsIncReadOffset = 0;
			this.SetCurrentNode(this._nsAttributes[index]);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x000AD704 File Offset: 0x000AC304
		private bool InitReadElementContentAsBinary(XmlSubtreeReader.State binaryState)
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw this.reader.CreateReadElementContentAsException("ReadElementContentAsBase64");
			}
			bool isEmptyElement = this.IsEmptyElement;
			if (!this.Read() || isEmptyElement)
			{
				return false;
			}
			XmlNodeType nodeType = this.NodeType;
			if (nodeType == XmlNodeType.Element)
			{
				throw new XmlException(SR.Xml_InvalidNodeType, this.reader.NodeType.ToString(), this.reader as IXmlLineInfo);
			}
			if (nodeType != XmlNodeType.EndElement)
			{
				this._state = binaryState;
				return true;
			}
			this.ProcessNamespaces();
			this.Read();
			return false;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x000AD79C File Offset: 0x000AC39C
		private bool FinishReadElementContentAsBinary()
		{
			byte[] buffer = new byte[256];
			if (this._state == XmlSubtreeReader.State.ReadElementContentAsBase64)
			{
				while (this.reader.ReadContentAsBase64(buffer, 0, 256) > 0)
				{
				}
			}
			else
			{
				while (this.reader.ReadContentAsBinHex(buffer, 0, 256) > 0)
				{
				}
			}
			if (this.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException(SR.Xml_InvalidNodeType, this.reader.NodeType.ToString(), this.reader as IXmlLineInfo);
			}
			this._state = XmlSubtreeReader.State.Interactive;
			this.ProcessNamespaces();
			if (this.reader.Depth == this._initialDepth)
			{
				this._state = XmlSubtreeReader.State.EndOfFile;
				this.SetEmptyNode();
				return false;
			}
			return this.Read();
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x000AD858 File Offset: 0x000AC458
		private bool FinishReadContentAsBinary()
		{
			byte[] buffer = new byte[256];
			if (this._state == XmlSubtreeReader.State.ReadContentAsBase64)
			{
				while (this.reader.ReadContentAsBase64(buffer, 0, 256) > 0)
				{
				}
			}
			else
			{
				while (this.reader.ReadContentAsBinHex(buffer, 0, 256) > 0)
				{
				}
			}
			this._state = XmlSubtreeReader.State.Interactive;
			this.ProcessNamespaces();
			if (this.reader.Depth == this._initialDepth)
			{
				this._state = XmlSubtreeReader.State.EndOfFile;
				this.SetEmptyNode();
				return false;
			}
			return true;
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x000AD8D6 File Offset: 0x000AC4D6
		private bool InAttributeActiveState
		{
			get
			{
				return (98 & 1 << (int)this._state) != 0;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x000AD8E9 File Offset: 0x000AC4E9
		private bool InNamespaceActiveState
		{
			get
			{
				return (2018 & 1 << (int)this._state) != 0;
			}
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x000AD8FF File Offset: 0x000AC4FF
		private void SetEmptyNode()
		{
			this._tmpNode.type = XmlNodeType.None;
			this._tmpNode.value = string.Empty;
			this._curNode = this._tmpNode;
			this._useCurNode = true;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x000AD930 File Offset: 0x000AC530
		private void SetCurrentNode(XmlSubtreeReader.NodeData node)
		{
			this._curNode = node;
			this._useCurNode = true;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x000AD940 File Offset: 0x000AC540
		private void InitReadContentAsType(string methodName)
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
			case XmlSubtreeReader.State.Error:
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				throw new InvalidOperationException(SR.Xml_ClosedOrErrorReader);
			case XmlSubtreeReader.State.Interactive:
				return;
			case XmlSubtreeReader.State.PopNamespaceScope:
			case XmlSubtreeReader.State.ClearNsAttributes:
				return;
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
			case XmlSubtreeReader.State.ReadContentAsBase64:
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				throw new InvalidOperationException(SR.Xml_MixingReadValueChunkWithBinary);
			default:
				throw base.CreateReadContentAsException(methodName);
			}
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x000AD9A8 File Offset: 0x000AC5A8
		private void FinishReadContentAsType()
		{
			XmlNodeType nodeType = this.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType != XmlNodeType.Attribute)
				{
					if (nodeType != XmlNodeType.EndElement)
					{
						return;
					}
					this._state = XmlSubtreeReader.State.PopNamespaceScope;
				}
				return;
			}
			this.ProcessNamespaces();
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x000AD9D8 File Offset: 0x000AC5D8
		private void CheckBuffer(Array buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x000ADA27 File Offset: 0x000AC627
		public override Task<string> GetValueAsync()
		{
			if (this._useCurNode)
			{
				return Task.FromResult<string>(this._curNode.value);
			}
			return this.reader.GetValueAsync();
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x000ADA50 File Offset: 0x000AC650
		public override Task<bool> ReadAsync()
		{
			XmlSubtreeReader.<ReadAsync>d__104 <ReadAsync>d__;
			<ReadAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ReadAsync>d__.<>4__this = this;
			<ReadAsync>d__.<>1__state = -1;
			<ReadAsync>d__.<>t__builder.Start<XmlSubtreeReader.<ReadAsync>d__104>(ref <ReadAsync>d__);
			return <ReadAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x000ADA94 File Offset: 0x000AC694
		public override Task SkipAsync()
		{
			XmlSubtreeReader.<SkipAsync>d__105 <SkipAsync>d__;
			<SkipAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SkipAsync>d__.<>4__this = this;
			<SkipAsync>d__.<>1__state = -1;
			<SkipAsync>d__.<>t__builder.Start<XmlSubtreeReader.<SkipAsync>d__105>(ref <SkipAsync>d__);
			return <SkipAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x000ADAD8 File Offset: 0x000AC6D8
		public override Task<object> ReadContentAsObjectAsync()
		{
			XmlSubtreeReader.<ReadContentAsObjectAsync>d__106 <ReadContentAsObjectAsync>d__;
			<ReadContentAsObjectAsync>d__.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
			<ReadContentAsObjectAsync>d__.<>4__this = this;
			<ReadContentAsObjectAsync>d__.<>1__state = -1;
			<ReadContentAsObjectAsync>d__.<>t__builder.Start<XmlSubtreeReader.<ReadContentAsObjectAsync>d__106>(ref <ReadContentAsObjectAsync>d__);
			return <ReadContentAsObjectAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x000ADB1C File Offset: 0x000AC71C
		public override Task<string> ReadContentAsStringAsync()
		{
			XmlSubtreeReader.<ReadContentAsStringAsync>d__107 <ReadContentAsStringAsync>d__;
			<ReadContentAsStringAsync>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
			<ReadContentAsStringAsync>d__.<>4__this = this;
			<ReadContentAsStringAsync>d__.<>1__state = -1;
			<ReadContentAsStringAsync>d__.<>t__builder.Start<XmlSubtreeReader.<ReadContentAsStringAsync>d__107>(ref <ReadContentAsStringAsync>d__);
			return <ReadContentAsStringAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x000ADB60 File Offset: 0x000AC760
		public override Task<object> ReadContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			XmlSubtreeReader.<ReadContentAsAsync>d__108 <ReadContentAsAsync>d__;
			<ReadContentAsAsync>d__.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
			<ReadContentAsAsync>d__.<>4__this = this;
			<ReadContentAsAsync>d__.returnType = returnType;
			<ReadContentAsAsync>d__.namespaceResolver = namespaceResolver;
			<ReadContentAsAsync>d__.<>1__state = -1;
			<ReadContentAsAsync>d__.<>t__builder.Start<XmlSubtreeReader.<ReadContentAsAsync>d__108>(ref <ReadContentAsAsync>d__);
			return <ReadContentAsAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x000ADBB4 File Offset: 0x000AC7B4
		public override Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			XmlSubtreeReader.<ReadContentAsBase64Async>d__109 <ReadContentAsBase64Async>d__;
			<ReadContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBase64Async>d__.<>4__this = this;
			<ReadContentAsBase64Async>d__.buffer = buffer;
			<ReadContentAsBase64Async>d__.index = index;
			<ReadContentAsBase64Async>d__.count = count;
			<ReadContentAsBase64Async>d__.<>1__state = -1;
			<ReadContentAsBase64Async>d__.<>t__builder.Start<XmlSubtreeReader.<ReadContentAsBase64Async>d__109>(ref <ReadContentAsBase64Async>d__);
			return <ReadContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x000ADC10 File Offset: 0x000AC810
		public override Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			XmlSubtreeReader.<ReadElementContentAsBase64Async>d__110 <ReadElementContentAsBase64Async>d__;
			<ReadElementContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBase64Async>d__.<>4__this = this;
			<ReadElementContentAsBase64Async>d__.buffer = buffer;
			<ReadElementContentAsBase64Async>d__.index = index;
			<ReadElementContentAsBase64Async>d__.count = count;
			<ReadElementContentAsBase64Async>d__.<>1__state = -1;
			<ReadElementContentAsBase64Async>d__.<>t__builder.Start<XmlSubtreeReader.<ReadElementContentAsBase64Async>d__110>(ref <ReadElementContentAsBase64Async>d__);
			return <ReadElementContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x000ADC6C File Offset: 0x000AC86C
		public override Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlSubtreeReader.<ReadContentAsBinHexAsync>d__111 <ReadContentAsBinHexAsync>d__;
			<ReadContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBinHexAsync>d__.<>4__this = this;
			<ReadContentAsBinHexAsync>d__.buffer = buffer;
			<ReadContentAsBinHexAsync>d__.index = index;
			<ReadContentAsBinHexAsync>d__.count = count;
			<ReadContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadContentAsBinHexAsync>d__.<>t__builder.Start<XmlSubtreeReader.<ReadContentAsBinHexAsync>d__111>(ref <ReadContentAsBinHexAsync>d__);
			return <ReadContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x000ADCC8 File Offset: 0x000AC8C8
		public override Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlSubtreeReader.<ReadElementContentAsBinHexAsync>d__112 <ReadElementContentAsBinHexAsync>d__;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBinHexAsync>d__.<>4__this = this;
			<ReadElementContentAsBinHexAsync>d__.buffer = buffer;
			<ReadElementContentAsBinHexAsync>d__.index = index;
			<ReadElementContentAsBinHexAsync>d__.count = count;
			<ReadElementContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder.Start<XmlSubtreeReader.<ReadElementContentAsBinHexAsync>d__112>(ref <ReadElementContentAsBinHexAsync>d__);
			return <ReadElementContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x000ADD24 File Offset: 0x000AC924
		public override Task<int> ReadValueChunkAsync(char[] buffer, int index, int count)
		{
			switch (this._state)
			{
			case XmlSubtreeReader.State.Initial:
			case XmlSubtreeReader.State.Error:
			case XmlSubtreeReader.State.EndOfFile:
			case XmlSubtreeReader.State.Closed:
				return AsyncHelper.DoneTaskZero;
			case XmlSubtreeReader.State.Interactive:
				break;
			case XmlSubtreeReader.State.PopNamespaceScope:
			case XmlSubtreeReader.State.ClearNsAttributes:
				if (this._curNsAttr != -1 && this.reader.CanReadValueChunk)
				{
					this.CheckBuffer(buffer, index, count);
					int num = this._curNode.value.Length - this._nsIncReadOffset;
					if (num > count)
					{
						num = count;
					}
					if (num > 0)
					{
						this._curNode.value.CopyTo(this._nsIncReadOffset, buffer, index, num);
					}
					this._nsIncReadOffset += num;
					return Task.FromResult<int>(num);
				}
				break;
			case XmlSubtreeReader.State.ReadElementContentAsBase64:
			case XmlSubtreeReader.State.ReadElementContentAsBinHex:
			case XmlSubtreeReader.State.ReadContentAsBase64:
			case XmlSubtreeReader.State.ReadContentAsBinHex:
				throw new InvalidOperationException(SR.Xml_MixingReadValueChunkWithBinary);
			default:
				return AsyncHelper.DoneTaskZero;
			}
			return this.reader.ReadValueChunkAsync(buffer, index, count);
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x000ADE04 File Offset: 0x000ACA04
		private Task<bool> InitReadElementContentAsBinaryAsync(XmlSubtreeReader.State binaryState)
		{
			XmlSubtreeReader.<InitReadElementContentAsBinaryAsync>d__114 <InitReadElementContentAsBinaryAsync>d__;
			<InitReadElementContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<InitReadElementContentAsBinaryAsync>d__.<>4__this = this;
			<InitReadElementContentAsBinaryAsync>d__.binaryState = binaryState;
			<InitReadElementContentAsBinaryAsync>d__.<>1__state = -1;
			<InitReadElementContentAsBinaryAsync>d__.<>t__builder.Start<XmlSubtreeReader.<InitReadElementContentAsBinaryAsync>d__114>(ref <InitReadElementContentAsBinaryAsync>d__);
			return <InitReadElementContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x000ADE50 File Offset: 0x000ACA50
		private Task<bool> FinishReadElementContentAsBinaryAsync()
		{
			XmlSubtreeReader.<FinishReadElementContentAsBinaryAsync>d__115 <FinishReadElementContentAsBinaryAsync>d__;
			<FinishReadElementContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<FinishReadElementContentAsBinaryAsync>d__.<>4__this = this;
			<FinishReadElementContentAsBinaryAsync>d__.<>1__state = -1;
			<FinishReadElementContentAsBinaryAsync>d__.<>t__builder.Start<XmlSubtreeReader.<FinishReadElementContentAsBinaryAsync>d__115>(ref <FinishReadElementContentAsBinaryAsync>d__);
			return <FinishReadElementContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x000ADE94 File Offset: 0x000ACA94
		private Task<bool> FinishReadContentAsBinaryAsync()
		{
			XmlSubtreeReader.<FinishReadContentAsBinaryAsync>d__116 <FinishReadContentAsBinaryAsync>d__;
			<FinishReadContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<FinishReadContentAsBinaryAsync>d__.<>4__this = this;
			<FinishReadContentAsBinaryAsync>d__.<>1__state = -1;
			<FinishReadContentAsBinaryAsync>d__.<>t__builder.Start<XmlSubtreeReader.<FinishReadContentAsBinaryAsync>d__116>(ref <FinishReadContentAsBinaryAsync>d__);
			return <FinishReadContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x040006B9 RID: 1721
		private readonly int _initialDepth;

		// Token: 0x040006BA RID: 1722
		private XmlSubtreeReader.State _state;

		// Token: 0x040006BB RID: 1723
		private readonly XmlNamespaceManager _nsManager;

		// Token: 0x040006BC RID: 1724
		private XmlSubtreeReader.NodeData[] _nsAttributes;

		// Token: 0x040006BD RID: 1725
		private int _nsAttrCount;

		// Token: 0x040006BE RID: 1726
		private int _curNsAttr = -1;

		// Token: 0x040006BF RID: 1727
		private readonly string _xmlns;

		// Token: 0x040006C0 RID: 1728
		private readonly string _xmlnsUri;

		// Token: 0x040006C1 RID: 1729
		private int _nsIncReadOffset;

		// Token: 0x040006C2 RID: 1730
		private IncrementalReadDecoder _binDecoder;

		// Token: 0x040006C3 RID: 1731
		private bool _useCurNode;

		// Token: 0x040006C4 RID: 1732
		private XmlSubtreeReader.NodeData _curNode;

		// Token: 0x040006C5 RID: 1733
		private readonly XmlSubtreeReader.NodeData _tmpNode;

		// Token: 0x040006C6 RID: 1734
		internal int InitialNamespaceAttributeCount = 4;

		// Token: 0x02000163 RID: 355
		private class NodeData
		{
			// Token: 0x060010E4 RID: 4324 RVA: 0x000ADED7 File Offset: 0x000ACAD7
			internal NodeData(XmlNodeType nodeType, string localName, string prefix, string name, string namespaceUri, string value)
			{
				this.type = nodeType;
				this.localName = localName;
				this.prefix = prefix;
				this.name = name;
				this.namespaceUri = namespaceUri;
				this.value = value;
			}

			// Token: 0x060010E5 RID: 4325 RVA: 0x000ADF0C File Offset: 0x000ACB0C
			internal void Set(XmlNodeType nodeType, string localName, string prefix, string name, string namespaceUri, string value)
			{
				this.type = nodeType;
				this.localName = localName;
				this.prefix = prefix;
				this.name = name;
				this.namespaceUri = namespaceUri;
				this.value = value;
			}

			// Token: 0x040006C7 RID: 1735
			internal XmlNodeType type;

			// Token: 0x040006C8 RID: 1736
			internal string localName;

			// Token: 0x040006C9 RID: 1737
			internal string prefix;

			// Token: 0x040006CA RID: 1738
			internal string name;

			// Token: 0x040006CB RID: 1739
			internal string namespaceUri;

			// Token: 0x040006CC RID: 1740
			internal string value;
		}

		// Token: 0x02000164 RID: 356
		private enum State
		{
			// Token: 0x040006CE RID: 1742
			Initial,
			// Token: 0x040006CF RID: 1743
			Interactive,
			// Token: 0x040006D0 RID: 1744
			Error,
			// Token: 0x040006D1 RID: 1745
			EndOfFile,
			// Token: 0x040006D2 RID: 1746
			Closed,
			// Token: 0x040006D3 RID: 1747
			PopNamespaceScope,
			// Token: 0x040006D4 RID: 1748
			ClearNsAttributes,
			// Token: 0x040006D5 RID: 1749
			ReadElementContentAsBase64,
			// Token: 0x040006D6 RID: 1750
			ReadElementContentAsBinHex,
			// Token: 0x040006D7 RID: 1751
			ReadContentAsBase64,
			// Token: 0x040006D8 RID: 1752
			ReadContentAsBinHex
		}
	}
}
