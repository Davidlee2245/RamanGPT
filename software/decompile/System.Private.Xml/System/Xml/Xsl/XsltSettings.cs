using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Xsl
{
	// Token: 0x020003E4 RID: 996
	[Nullable(0)]
	[NullableContext(1)]
	public sealed class XsltSettings
	{
		// Token: 0x06002921 RID: 10529 RVA: 0x00140743 File Offset: 0x0013F343
		public XsltSettings()
		{
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x00140752 File Offset: 0x0013F352
		public XsltSettings(bool enableDocumentFunction, bool enableScript)
		{
			this._enableDocumentFunction = enableDocumentFunction;
			this._enableScript = enableScript;
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06002923 RID: 10531 RVA: 0x0014076F File Offset: 0x0013F36F
		public static XsltSettings Default
		{
			get
			{
				return new XsltSettings(false, false);
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06002924 RID: 10532 RVA: 0x00140778 File Offset: 0x0013F378
		public static XsltSettings TrustedXslt
		{
			get
			{
				return new XsltSettings(true, true);
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06002925 RID: 10533 RVA: 0x00140781 File Offset: 0x0013F381
		// (set) Token: 0x06002926 RID: 10534 RVA: 0x00140789 File Offset: 0x0013F389
		public bool EnableDocumentFunction
		{
			get
			{
				return this._enableDocumentFunction;
			}
			set
			{
				this._enableDocumentFunction = value;
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06002927 RID: 10535 RVA: 0x00140792 File Offset: 0x0013F392
		// (set) Token: 0x06002928 RID: 10536 RVA: 0x0014079A File Offset: 0x0013F39A
		public bool EnableScript
		{
			get
			{
				return this._enableScript;
			}
			set
			{
				this._enableScript = value;
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06002929 RID: 10537 RVA: 0x001407A3 File Offset: 0x0013F3A3
		internal bool CheckOnly
		{
			get
			{
				return this._checkOnly;
			}
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x0600292A RID: 10538 RVA: 0x001407AB File Offset: 0x0013F3AB
		internal bool IncludeDebugInformation
		{
			get
			{
				return this._includeDebugInformation;
			}
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x0600292B RID: 10539 RVA: 0x001407B3 File Offset: 0x0013F3B3
		internal int WarningLevel
		{
			get
			{
				return this._warningLevel;
			}
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x0600292C RID: 10540 RVA: 0x001407BB File Offset: 0x0013F3BB
		internal bool TreatWarningsAsErrors
		{
			get
			{
				return this._treatWarningsAsErrors;
			}
		}

		// Token: 0x0400168E RID: 5774
		private bool _enableDocumentFunction;

		// Token: 0x0400168F RID: 5775
		private bool _enableScript;

		// Token: 0x04001690 RID: 5776
		private bool _checkOnly;

		// Token: 0x04001691 RID: 5777
		private bool _includeDebugInformation;

		// Token: 0x04001692 RID: 5778
		private int _warningLevel = -1;

		// Token: 0x04001693 RID: 5779
		private bool _treatWarningsAsErrors;
	}
}
