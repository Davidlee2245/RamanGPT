using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004FA RID: 1274
	internal class WhitespaceRuleReader : XmlWrappingReader
	{
		// Token: 0x060031FD RID: 12797 RVA: 0x0016F438 File Offset: 0x0016E038
		public static XmlReader CreateReader(XmlReader baseReader, WhitespaceRuleLookup wsRules)
		{
			if (wsRules == null)
			{
				return baseReader;
			}
			XmlReaderSettings settings = baseReader.Settings;
			if (settings != null)
			{
				if (settings.IgnoreWhitespace)
				{
					return baseReader;
				}
			}
			else
			{
				XmlTextReader xmlTextReader = baseReader as XmlTextReader;
				if (xmlTextReader != null && xmlTextReader.WhitespaceHandling == WhitespaceHandling.None)
				{
					return baseReader;
				}
				XmlTextReaderImpl xmlTextReaderImpl = baseReader as XmlTextReaderImpl;
				if (xmlTextReaderImpl != null && xmlTextReaderImpl.WhitespaceHandling == WhitespaceHandling.None)
				{
					return baseReader;
				}
			}
			return new WhitespaceRuleReader(baseReader, wsRules);
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x0016F490 File Offset: 0x0016E090
		private WhitespaceRuleReader(XmlReader baseReader, WhitespaceRuleLookup wsRules) : base(baseReader)
		{
			this._val = null;
			this._stkStrip = new BitStack();
			this._shouldStrip = false;
			this._preserveAdjacent = false;
			this._wsRules = wsRules;
			this._wsRules.Atomize(baseReader.NameTable);
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x060031FF RID: 12799 RVA: 0x0016F4DC File Offset: 0x0016E0DC
		public override string Value
		{
			get
			{
				if (this._val != null)
				{
					return this._val;
				}
				return base.Value;
			}
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x0016F4F4 File Offset: 0x0016E0F4
		public override bool Read()
		{
			XmlCharType instance = XmlCharType.Instance;
			string text = null;
			this._val = null;
			while (base.Read())
			{
				XmlNodeType nodeType = base.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType - XmlNodeType.Text > 1)
					{
						switch (nodeType)
						{
						case XmlNodeType.Whitespace:
						case XmlNodeType.SignificantWhitespace:
							break;
						case XmlNodeType.EndElement:
							this._shouldStrip = this._stkStrip.PopBit();
							goto IL_10E;
						case XmlNodeType.EndEntity:
							continue;
						default:
							goto IL_10E;
						}
					}
					else
					{
						if (this._preserveAdjacent)
						{
							return true;
						}
						if (!this._shouldStrip)
						{
							goto IL_10E;
						}
						if (!instance.IsOnlyWhitespace(base.Value))
						{
							if (text != null)
							{
								this._val = text + base.Value;
							}
							this._preserveAdjacent = true;
							return true;
						}
					}
					if (this._preserveAdjacent)
					{
						return true;
					}
					if (this._shouldStrip)
					{
						if (text == null)
						{
							text = base.Value;
							continue;
						}
						text += base.Value;
						continue;
					}
				}
				else if (!base.IsEmptyElement)
				{
					this._stkStrip.PushBit(this._shouldStrip);
					this._shouldStrip = (this._wsRules.ShouldStripSpace(base.LocalName, base.NamespaceURI) && base.XmlSpace != XmlSpace.Preserve);
				}
				IL_10E:
				this._preserveAdjacent = false;
				return true;
			}
			return false;
		}

		// Token: 0x04001C89 RID: 7305
		private readonly WhitespaceRuleLookup _wsRules;

		// Token: 0x04001C8A RID: 7306
		private readonly BitStack _stkStrip;

		// Token: 0x04001C8B RID: 7307
		private bool _shouldStrip;

		// Token: 0x04001C8C RID: 7308
		private bool _preserveAdjacent;

		// Token: 0x04001C8D RID: 7309
		private string _val;
	}
}
