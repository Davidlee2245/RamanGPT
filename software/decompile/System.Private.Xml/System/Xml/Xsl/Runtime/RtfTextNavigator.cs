using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004DA RID: 1242
	internal sealed class RtfTextNavigator : RtfNavigator
	{
		// Token: 0x060031A1 RID: 12705 RVA: 0x0016E0AA File Offset: 0x0016CCAA
		public RtfTextNavigator(string text, string baseUri)
		{
			this._text = text;
			this._baseUri = baseUri;
			this._constr = new NavigatorConstructor();
		}

		// Token: 0x060031A2 RID: 12706 RVA: 0x0016E0CB File Offset: 0x0016CCCB
		public RtfTextNavigator(RtfTextNavigator that)
		{
			this._text = that._text;
			this._baseUri = that._baseUri;
			this._constr = that._constr;
		}

		// Token: 0x060031A3 RID: 12707 RVA: 0x0016E0F7 File Offset: 0x0016CCF7
		public override void CopyToWriter(XmlWriter writer)
		{
			writer.WriteString(this.Value);
		}

		// Token: 0x060031A4 RID: 12708 RVA: 0x0016E105 File Offset: 0x0016CD05
		public override XPathNavigator ToNavigator()
		{
			return this._constr.GetNavigator(this._text, this._baseUri, new NameTable());
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x0016E123 File Offset: 0x0016CD23
		public override string Value
		{
			get
			{
				return this._text;
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x060031A6 RID: 12710 RVA: 0x0016E12B File Offset: 0x0016CD2B
		public override string BaseURI
		{
			get
			{
				return this._baseUri;
			}
		}

		// Token: 0x060031A7 RID: 12711 RVA: 0x0016E133 File Offset: 0x0016CD33
		public override XPathNavigator Clone()
		{
			return new RtfTextNavigator(this);
		}

		// Token: 0x060031A8 RID: 12712 RVA: 0x0016E13C File Offset: 0x0016CD3C
		public override bool MoveTo(XPathNavigator other)
		{
			RtfTextNavigator rtfTextNavigator = other as RtfTextNavigator;
			if (rtfTextNavigator != null)
			{
				this._text = rtfTextNavigator._text;
				this._baseUri = rtfTextNavigator._baseUri;
				this._constr = rtfTextNavigator._constr;
				return true;
			}
			return false;
		}

		// Token: 0x04001C0E RID: 7182
		private string _text;

		// Token: 0x04001C0F RID: 7183
		private string _baseUri;

		// Token: 0x04001C10 RID: 7184
		private NavigatorConstructor _constr;
	}
}
