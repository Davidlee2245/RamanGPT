using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;

namespace System.Xaml
{
	// Token: 0x0200005D RID: 93
	internal class XmlWrappingReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000479 RID: 1145 RVA: 0x0002A49E File Offset: 0x0002929E
		internal XmlWrappingReader(XmlReader baseReader)
		{
			this.Reader = baseReader;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0002A4AD File Offset: 0x000292AD
		public override XmlReaderSettings Settings
		{
			get
			{
				return this._reader.Settings;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0002A4BA File Offset: 0x000292BA
		public override XmlNodeType NodeType
		{
			get
			{
				return this._reader.NodeType;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0002A4C7 File Offset: 0x000292C7
		public override string Name
		{
			get
			{
				return this._reader.Name;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0002A4D4 File Offset: 0x000292D4
		public override string LocalName
		{
			get
			{
				return this._reader.LocalName;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0002A4E1 File Offset: 0x000292E1
		public override string NamespaceURI
		{
			get
			{
				return this._reader.NamespaceURI;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0002A4EE File Offset: 0x000292EE
		public override string Prefix
		{
			get
			{
				return this._reader.Prefix;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0002A4FB File Offset: 0x000292FB
		public override bool HasValue
		{
			get
			{
				return this._reader.HasValue;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0002A508 File Offset: 0x00029308
		public override string Value
		{
			get
			{
				return this._reader.Value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0002A515 File Offset: 0x00029315
		public override int Depth
		{
			get
			{
				return this._reader.Depth;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0002A522 File Offset: 0x00029322
		public override string BaseURI
		{
			get
			{
				return this._reader.BaseURI;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x0002A52F File Offset: 0x0002932F
		public override bool IsEmptyElement
		{
			get
			{
				return this._reader.IsEmptyElement;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0002A53C File Offset: 0x0002933C
		public override bool IsDefault
		{
			get
			{
				return this._reader.IsDefault;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x0002A549 File Offset: 0x00029349
		public override char QuoteChar
		{
			get
			{
				return this._reader.QuoteChar;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0002A556 File Offset: 0x00029356
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._reader.XmlSpace;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0002A563 File Offset: 0x00029363
		public override string XmlLang
		{
			get
			{
				return this._reader.XmlLang;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0002A570 File Offset: 0x00029370
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this._reader.SchemaInfo;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0002A57D File Offset: 0x0002937D
		public override Type ValueType
		{
			get
			{
				return this._reader.ValueType;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x0002A58A File Offset: 0x0002938A
		public override int AttributeCount
		{
			get
			{
				return this._reader.AttributeCount;
			}
		}

		// Token: 0x17000164 RID: 356
		public override string this[int i]
		{
			get
			{
				return this._reader[i];
			}
		}

		// Token: 0x17000165 RID: 357
		public override string this[string name]
		{
			get
			{
				return this._reader[name];
			}
		}

		// Token: 0x17000166 RID: 358
		public override string this[string name, string namespaceURI]
		{
			get
			{
				return this._reader[name, namespaceURI];
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0002A5C2 File Offset: 0x000293C2
		public override bool CanResolveEntity
		{
			get
			{
				return this._reader.CanResolveEntity;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0002A5CF File Offset: 0x000293CF
		public override bool EOF
		{
			get
			{
				return this._reader.EOF;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0002A5DC File Offset: 0x000293DC
		public override ReadState ReadState
		{
			get
			{
				return this._reader.ReadState;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0002A5E9 File Offset: 0x000293E9
		public override bool HasAttributes
		{
			get
			{
				return this._reader.HasAttributes;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0002A5F6 File Offset: 0x000293F6
		public override XmlNameTable NameTable
		{
			get
			{
				return this._reader.NameTable;
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0002A603 File Offset: 0x00029403
		public override string GetAttribute(string name)
		{
			return this._reader.GetAttribute(name);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0002A611 File Offset: 0x00029411
		public override string GetAttribute(string name, string namespaceURI)
		{
			return this._reader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0002A620 File Offset: 0x00029420
		public override string GetAttribute(int i)
		{
			return this._reader.GetAttribute(i);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0002A62E File Offset: 0x0002942E
		public override bool MoveToAttribute(string name)
		{
			return this._reader.MoveToAttribute(name);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0002A63C File Offset: 0x0002943C
		public override bool MoveToAttribute(string name, string ns)
		{
			return this._reader.MoveToAttribute(name, ns);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0002A64B File Offset: 0x0002944B
		public override void MoveToAttribute(int i)
		{
			this._reader.MoveToAttribute(i);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0002A659 File Offset: 0x00029459
		public override bool MoveToFirstAttribute()
		{
			return this._reader.MoveToFirstAttribute();
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0002A666 File Offset: 0x00029466
		public override bool MoveToNextAttribute()
		{
			return this._reader.MoveToNextAttribute();
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0002A673 File Offset: 0x00029473
		public override bool MoveToElement()
		{
			return this._reader.MoveToElement();
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0002A680 File Offset: 0x00029480
		public override bool Read()
		{
			return this._reader.Read();
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0002A68D File Offset: 0x0002948D
		public override void Close()
		{
			this._reader.Close();
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0002A69A File Offset: 0x0002949A
		public override void Skip()
		{
			this._reader.Skip();
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0002A6A7 File Offset: 0x000294A7
		public override string LookupNamespace(string prefix)
		{
			return this._reader.LookupNamespace(prefix);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0002A6B5 File Offset: 0x000294B5
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			if (this._readerAsResolver != null)
			{
				return this._readerAsResolver.LookupPrefix(namespaceName);
			}
			return null;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0002A6CD File Offset: 0x000294CD
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			if (this._readerAsResolver != null)
			{
				return this._readerAsResolver.GetNamespacesInScope(scope);
			}
			return null;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0002A6E5 File Offset: 0x000294E5
		public override void ResolveEntity()
		{
			this._reader.ResolveEntity();
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0002A6F2 File Offset: 0x000294F2
		public override bool ReadAttributeValue()
		{
			return this._reader.ReadAttributeValue();
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0002A700 File Offset: 0x00029500
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					((IDisposable)this._reader).Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0002A738 File Offset: 0x00029538
		public virtual bool HasLineInfo()
		{
			return this._readerAsIXmlLineInfo != null && this._readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0002A74F File Offset: 0x0002954F
		public virtual int LineNumber
		{
			get
			{
				if (this._readerAsIXmlLineInfo != null)
				{
					return this._readerAsIXmlLineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0002A766 File Offset: 0x00029566
		public virtual int LinePosition
		{
			get
			{
				if (this._readerAsIXmlLineInfo != null)
				{
					return this._readerAsIXmlLineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0002A77D File Offset: 0x0002957D
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0002A785 File Offset: 0x00029585
		protected XmlReader Reader
		{
			get
			{
				return this._reader;
			}
			set
			{
				this._reader = value;
				this._readerAsIXmlLineInfo = (value as IXmlLineInfo);
				this._readerAsResolver = (value as IXmlNamespaceResolver);
			}
		}

		// Token: 0x040002C6 RID: 710
		protected XmlReader _reader;

		// Token: 0x040002C7 RID: 711
		protected IXmlLineInfo _readerAsIXmlLineInfo;

		// Token: 0x040002C8 RID: 712
		protected IXmlNamespaceResolver _readerAsResolver;
	}
}
