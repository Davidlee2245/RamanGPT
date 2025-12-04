using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Text;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000489 RID: 1161
	internal sealed class ReaderOutput : XmlReader, IRecordOutput
	{
		// Token: 0x06002F4C RID: 12108 RVA: 0x00163345 File Offset: 0x00161F45
		internal ReaderOutput(Processor processor)
		{
			this._processor = processor;
			this._nameTable = processor.NameTable;
			this.Reset();
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06002F4D RID: 12109 RVA: 0x0016337C File Offset: 0x00161F7C
		public override XmlNodeType NodeType
		{
			get
			{
				return this._currentInfo.NodeType;
			}
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06002F4E RID: 12110 RVA: 0x0016338C File Offset: 0x00161F8C
		public override string Name
		{
			get
			{
				string prefix = this.Prefix;
				string localName = this.LocalName;
				if (prefix == null || prefix.Length <= 0)
				{
					return localName;
				}
				if (localName.Length > 0)
				{
					return this._nameTable.Add(prefix + ":" + localName);
				}
				return prefix;
			}
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06002F4F RID: 12111 RVA: 0x001633D7 File Offset: 0x00161FD7
		public override string LocalName
		{
			get
			{
				return this._currentInfo.LocalName;
			}
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06002F50 RID: 12112 RVA: 0x001633E4 File Offset: 0x00161FE4
		public override string NamespaceURI
		{
			get
			{
				return this._currentInfo.NamespaceURI;
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06002F51 RID: 12113 RVA: 0x001633F1 File Offset: 0x00161FF1
		public override string Prefix
		{
			get
			{
				return this._currentInfo.Prefix;
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06002F52 RID: 12114 RVA: 0x000A8195 File Offset: 0x000A6D95
		public override bool HasValue
		{
			get
			{
				return XmlReader.HasValueInternal(this.NodeType);
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06002F53 RID: 12115 RVA: 0x001633FE File Offset: 0x00161FFE
		public override string Value
		{
			get
			{
				return this._currentInfo.Value;
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06002F54 RID: 12116 RVA: 0x0016340B File Offset: 0x0016200B
		public override int Depth
		{
			get
			{
				return this._currentInfo.Depth;
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06002F55 RID: 12117 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06002F56 RID: 12118 RVA: 0x00163418 File Offset: 0x00162018
		public override bool IsEmptyElement
		{
			get
			{
				return this._currentInfo.IsEmptyTag;
			}
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06002F57 RID: 12119 RVA: 0x00163425 File Offset: 0x00162025
		public override char QuoteChar
		{
			get
			{
				return this._encoder.QuoteChar;
			}
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06002F58 RID: 12120 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool IsDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06002F59 RID: 12121 RVA: 0x00163432 File Offset: 0x00162032
		public override XmlSpace XmlSpace
		{
			get
			{
				if (this._manager == null)
				{
					return XmlSpace.None;
				}
				return this._manager.XmlSpace;
			}
		}

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06002F5A RID: 12122 RVA: 0x00163449 File Offset: 0x00162049
		public override string XmlLang
		{
			get
			{
				if (this._manager == null)
				{
					return string.Empty;
				}
				return this._manager.XmlLang;
			}
		}

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x00163464 File Offset: 0x00162064
		public override int AttributeCount
		{
			get
			{
				return this._attributeCount;
			}
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x0016346C File Offset: 0x0016206C
		public override string GetAttribute(string name)
		{
			int index;
			if (this.FindAttribute(name, out index))
			{
				return ((BuilderInfo)this._attributeList[index]).Value;
			}
			return null;
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x0016349C File Offset: 0x0016209C
		public override string GetAttribute(string localName, string namespaceURI)
		{
			int index;
			if (this.FindAttribute(localName, namespaceURI, out index))
			{
				return ((BuilderInfo)this._attributeList[index]).Value;
			}
			return null;
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x001634D0 File Offset: 0x001620D0
		public override string GetAttribute(int i)
		{
			BuilderInfo builderInfo = this.GetBuilderInfo(i);
			return builderInfo.Value;
		}

		// Token: 0x17000D05 RID: 3333
		public override string this[int i]
		{
			get
			{
				return this.GetAttribute(i);
			}
		}

		// Token: 0x17000D06 RID: 3334
		public override string this[string name, string namespaceURI]
		{
			get
			{
				return this.GetAttribute(name, namespaceURI);
			}
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x001634EC File Offset: 0x001620EC
		public override bool MoveToAttribute(string name)
		{
			int attribute;
			if (this.FindAttribute(name, out attribute))
			{
				this.SetAttribute(attribute);
				return true;
			}
			return false;
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x00163510 File Offset: 0x00162110
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			int attribute;
			if (this.FindAttribute(localName, namespaceURI, out attribute))
			{
				this.SetAttribute(attribute);
				return true;
			}
			return false;
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x00163533 File Offset: 0x00162133
		public override void MoveToAttribute(int i)
		{
			if (i < 0 || this._attributeCount <= i)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			this.SetAttribute(i);
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x00163554 File Offset: 0x00162154
		public override bool MoveToFirstAttribute()
		{
			if (this._attributeCount <= 0)
			{
				return false;
			}
			this.SetAttribute(0);
			return true;
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x00163569 File Offset: 0x00162169
		public override bool MoveToNextAttribute()
		{
			if (this._currentIndex + 1 < this._attributeCount)
			{
				this.SetAttribute(this._currentIndex + 1);
				return true;
			}
			return false;
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x0016358C File Offset: 0x0016218C
		public override bool MoveToElement()
		{
			if (this.NodeType == XmlNodeType.Attribute || this._currentInfo == this._attributeValue)
			{
				this.SetMainNode();
				return true;
			}
			return false;
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x001635B0 File Offset: 0x001621B0
		public override bool Read()
		{
			if (this._state != ReadState.Interactive)
			{
				if (this._state != ReadState.Initial)
				{
					return false;
				}
				this._state = ReadState.Interactive;
			}
			for (;;)
			{
				if (this._haveRecord)
				{
					this._processor.ResetOutput();
					this._haveRecord = false;
				}
				this._processor.Execute();
				if (!this._haveRecord)
				{
					goto IL_A0;
				}
				XmlNodeType nodeType = this.NodeType;
				if (nodeType != XmlNodeType.Text)
				{
					if (nodeType != XmlNodeType.Whitespace)
					{
						break;
					}
				}
				else
				{
					if (!this._xmlCharType.IsOnlyWhitespace(this.Value))
					{
						break;
					}
					this._currentInfo.NodeType = XmlNodeType.Whitespace;
				}
				if (this.Value.Length != 0)
				{
					goto Block_8;
				}
			}
			goto IL_AD;
			Block_8:
			if (this.XmlSpace == XmlSpace.Preserve)
			{
				this._currentInfo.NodeType = XmlNodeType.SignificantWhitespace;
				goto IL_AD;
			}
			goto IL_AD;
			IL_A0:
			this._state = ReadState.EndOfFile;
			this.Reset();
			IL_AD:
			return this._haveRecord;
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06002F68 RID: 12136 RVA: 0x00163670 File Offset: 0x00162270
		public override bool EOF
		{
			get
			{
				return this._state == ReadState.EndOfFile;
			}
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x0016367B File Offset: 0x0016227B
		public override void Close()
		{
			this._processor = null;
			this._state = ReadState.Closed;
			this.Reset();
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06002F6A RID: 12138 RVA: 0x00163691 File Offset: 0x00162291
		public override ReadState ReadState
		{
			get
			{
				return this._state;
			}
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x0016369C File Offset: 0x0016229C
		public override string ReadString()
		{
			string text = string.Empty;
			if (this.NodeType == XmlNodeType.Element || this.NodeType == XmlNodeType.Attribute || this._currentInfo == this._attributeValue)
			{
				if (this._mainNode.IsEmptyTag)
				{
					return text;
				}
				if (!this.Read())
				{
					throw new InvalidOperationException(SR.Xml_InvalidOperation);
				}
			}
			StringBuilder stringBuilder = null;
			bool flag = true;
			do
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType != XmlNodeType.Text && nodeType - XmlNodeType.Whitespace > 1)
				{
					goto IL_96;
				}
				if (flag)
				{
					text = this.Value;
					flag = false;
				}
				else
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(text);
					}
					stringBuilder.Append(this.Value);
				}
			}
			while (this.Read());
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
			IL_96:
			if (stringBuilder != null)
			{
				return stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x06002F6C RID: 12140 RVA: 0x0016374C File Offset: 0x0016234C
		public override string ReadInnerXml()
		{
			if (this.ReadState == ReadState.Interactive)
			{
				if (this.NodeType == XmlNodeType.Element && !this.IsEmptyElement)
				{
					StringOutput stringOutput = new StringOutput(this._processor);
					stringOutput.OmitXmlDecl();
					int i = this.Depth;
					this.Read();
					while (i < this.Depth)
					{
						stringOutput.RecordDone(this._builder);
						this.Read();
					}
					this.Read();
					stringOutput.TheEnd();
					return stringOutput.Result;
				}
				if (this.NodeType == XmlNodeType.Attribute)
				{
					return this._encoder.AttributeInnerXml(this.Value);
				}
				this.Read();
			}
			return string.Empty;
		}

		// Token: 0x06002F6D RID: 12141 RVA: 0x001637F0 File Offset: 0x001623F0
		public override string ReadOuterXml()
		{
			if (this.ReadState == ReadState.Interactive)
			{
				if (this.NodeType == XmlNodeType.Element)
				{
					StringOutput stringOutput = new StringOutput(this._processor);
					stringOutput.OmitXmlDecl();
					bool isEmptyElement = this.IsEmptyElement;
					int i = this.Depth;
					stringOutput.RecordDone(this._builder);
					this.Read();
					while (i < this.Depth)
					{
						stringOutput.RecordDone(this._builder);
						this.Read();
					}
					if (!isEmptyElement)
					{
						stringOutput.RecordDone(this._builder);
						this.Read();
					}
					stringOutput.TheEnd();
					return stringOutput.Result;
				}
				if (this.NodeType == XmlNodeType.Attribute)
				{
					return this._encoder.AttributeOuterXml(this.Name, this.Value);
				}
				this.Read();
			}
			return string.Empty;
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x001638B6 File Offset: 0x001624B6
		public override XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x001638C0 File Offset: 0x001624C0
		public override string LookupNamespace(string prefix)
		{
			string text = this._nameTable.Get(prefix);
			if (this._manager != null && text != null)
			{
				return this._manager.ResolveNamespace(text);
			}
			return null;
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x001638F3 File Offset: 0x001624F3
		public override void ResolveEntity()
		{
			if (this.NodeType != XmlNodeType.EntityReference)
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x0016390C File Offset: 0x0016250C
		public override bool ReadAttributeValue()
		{
			if (this.ReadState != ReadState.Interactive || this.NodeType != XmlNodeType.Attribute)
			{
				return false;
			}
			if (this._attributeValue == null)
			{
				this._attributeValue = new BuilderInfo();
				this._attributeValue.NodeType = XmlNodeType.Text;
			}
			if (this._currentInfo == this._attributeValue)
			{
				return false;
			}
			this._attributeValue.Value = this._currentInfo.Value;
			this._attributeValue.Depth = this._currentInfo.Depth + 1;
			this._currentInfo = this._attributeValue;
			return true;
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x00163998 File Offset: 0x00162598
		[MemberNotNull("_builder")]
		[MemberNotNull("_attributeList")]
		public Processor.OutputResult RecordDone(RecordBuilder record)
		{
			this._builder = record;
			this._mainNode = record.MainNode;
			this._attributeList = record.AttributeList;
			this._attributeCount = record.AttributeCount;
			this._manager = record.Manager;
			this._haveRecord = true;
			this.SetMainNode();
			return Processor.OutputResult.Interrupt;
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x00070D8A File Offset: 0x0006F98A
		public void TheEnd()
		{
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x001639EA File Offset: 0x001625EA
		private void SetMainNode()
		{
			this._currentIndex = -1;
			this._currentInfo = this._mainNode;
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x001639FF File Offset: 0x001625FF
		private void SetAttribute(int attrib)
		{
			this._currentIndex = attrib;
			this._currentInfo = (BuilderInfo)this._attributeList[attrib];
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x00163A1F File Offset: 0x0016261F
		private BuilderInfo GetBuilderInfo(int attrib)
		{
			if (attrib < 0 || this._attributeCount <= attrib)
			{
				throw new ArgumentOutOfRangeException("attrib");
			}
			return (BuilderInfo)this._attributeList[attrib];
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x00163A4C File Offset: 0x0016264C
		private bool FindAttribute(string localName, string namespaceURI, out int attrIndex)
		{
			if (namespaceURI == null)
			{
				namespaceURI = string.Empty;
			}
			if (localName == null)
			{
				localName = string.Empty;
			}
			for (int i = 0; i < this._attributeCount; i++)
			{
				BuilderInfo builderInfo = (BuilderInfo)this._attributeList[i];
				if (builderInfo.NamespaceURI == namespaceURI && builderInfo.LocalName == localName)
				{
					attrIndex = i;
					return true;
				}
			}
			attrIndex = -1;
			return false;
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x00163AB8 File Offset: 0x001626B8
		private bool FindAttribute(string name, out int attrIndex)
		{
			if (name == null)
			{
				name = string.Empty;
			}
			for (int i = 0; i < this._attributeCount; i++)
			{
				BuilderInfo builderInfo = (BuilderInfo)this._attributeList[i];
				if (builderInfo.Name == name)
				{
					attrIndex = i;
					return true;
				}
			}
			attrIndex = -1;
			return false;
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x00163B09 File Offset: 0x00162709
		[MemberNotNull("_currentInfo")]
		[MemberNotNull("_mainNode")]
		private void Reset()
		{
			this._currentIndex = -1;
			this._currentInfo = ReaderOutput.s_DefaultInfo;
			this._mainNode = ReaderOutput.s_DefaultInfo;
			this._manager = null;
		}

		// Token: 0x04001A54 RID: 6740
		private Processor _processor;

		// Token: 0x04001A55 RID: 6741
		private readonly XmlNameTable _nameTable;

		// Token: 0x04001A56 RID: 6742
		private RecordBuilder _builder;

		// Token: 0x04001A57 RID: 6743
		private BuilderInfo _mainNode;

		// Token: 0x04001A58 RID: 6744
		private ArrayList _attributeList;

		// Token: 0x04001A59 RID: 6745
		private int _attributeCount;

		// Token: 0x04001A5A RID: 6746
		private BuilderInfo _attributeValue;

		// Token: 0x04001A5B RID: 6747
		private OutputScopeManager _manager;

		// Token: 0x04001A5C RID: 6748
		private int _currentIndex;

		// Token: 0x04001A5D RID: 6749
		private BuilderInfo _currentInfo;

		// Token: 0x04001A5E RID: 6750
		private ReadState _state;

		// Token: 0x04001A5F RID: 6751
		private bool _haveRecord;

		// Token: 0x04001A60 RID: 6752
		private static readonly BuilderInfo s_DefaultInfo = new BuilderInfo();

		// Token: 0x04001A61 RID: 6753
		private readonly ReaderOutput.XmlEncoder _encoder = new ReaderOutput.XmlEncoder();

		// Token: 0x04001A62 RID: 6754
		private XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x0200048A RID: 1162
		private class XmlEncoder
		{
			// Token: 0x06002F7B RID: 12155 RVA: 0x00163B3B File Offset: 0x0016273B
			[MemberNotNull("_encoder")]
			[MemberNotNull("_buffer")]
			private void Init()
			{
				this._buffer = new StringBuilder();
				this._encoder = new XmlTextEncoder(new StringWriter(this._buffer, CultureInfo.InvariantCulture));
			}

			// Token: 0x06002F7C RID: 12156 RVA: 0x00163B64 File Offset: 0x00162764
			public string AttributeInnerXml(string value)
			{
				if (this._encoder == null)
				{
					this.Init();
				}
				this._buffer.Length = 0;
				this._encoder.StartAttribute(false);
				this._encoder.Write(value);
				this._encoder.EndAttribute();
				return this._buffer.ToString();
			}

			// Token: 0x06002F7D RID: 12157 RVA: 0x00163BBC File Offset: 0x001627BC
			public string AttributeOuterXml(string name, string value)
			{
				if (this._encoder == null)
				{
					this.Init();
				}
				this._buffer.Length = 0;
				this._buffer.Append(name);
				this._buffer.Append('=');
				this._buffer.Append(this.QuoteChar);
				this._encoder.StartAttribute(false);
				this._encoder.Write(value);
				this._encoder.EndAttribute();
				this._buffer.Append(this.QuoteChar);
				return this._buffer.ToString();
			}

			// Token: 0x17000D0A RID: 3338
			// (get) Token: 0x06002F7E RID: 12158 RVA: 0x000A81A2 File Offset: 0x000A6DA2
			public char QuoteChar
			{
				get
				{
					return '"';
				}
			}

			// Token: 0x04001A63 RID: 6755
			private StringBuilder _buffer;

			// Token: 0x04001A64 RID: 6756
			private XmlTextEncoder _encoder;
		}
	}
}
