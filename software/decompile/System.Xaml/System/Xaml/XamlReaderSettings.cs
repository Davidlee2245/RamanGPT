using System;
using System.Diagnostics;
using System.Reflection;

namespace System.Xaml
{
	// Token: 0x0200001C RID: 28
	public class XamlReaderSettings
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0001E6E6 File Offset: 0x0001D4E6
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0001E6EE File Offset: 0x0001D4EE
		public bool AllowProtectedMembersOnRoot { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0001E6F7 File Offset: 0x0001D4F7
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0001E6FF File Offset: 0x0001D4FF
		public bool ProvideLineInfo { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0001E708 File Offset: 0x0001D508
		// (set) Token: 0x06000100 RID: 256 RVA: 0x0001E710 File Offset: 0x0001D510
		public Uri BaseUri { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0001E719 File Offset: 0x0001D519
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0001E721 File Offset: 0x0001D521
		public Assembly LocalAssembly { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0001E72A File Offset: 0x0001D52A
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0001E732 File Offset: 0x0001D532
		public bool IgnoreUidsOnPropertyElements { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0001E73B File Offset: 0x0001D53B
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0001E743 File Offset: 0x0001D543
		public bool ValuesMustBeString { get; set; }

		// Token: 0x06000107 RID: 263 RVA: 0x0001E74C File Offset: 0x0001D54C
		public XamlReaderSettings()
		{
			this.InitializeProvideLineInfo();
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0001E75C File Offset: 0x0001D55C
		public XamlReaderSettings(XamlReaderSettings settings) : this()
		{
			if (settings != null)
			{
				this.AllowProtectedMembersOnRoot = settings.AllowProtectedMembersOnRoot;
				this.ProvideLineInfo = settings.ProvideLineInfo;
				this.BaseUri = settings.BaseUri;
				this.LocalAssembly = settings.LocalAssembly;
				this.IgnoreUidsOnPropertyElements = settings.IgnoreUidsOnPropertyElements;
				this.ValuesMustBeString = settings.ValuesMustBeString;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0001E7BA File Offset: 0x0001D5BA
		private void InitializeProvideLineInfo()
		{
			if (Debugger.IsAttached)
			{
				this.ProvideLineInfo = true;
				return;
			}
			this.ProvideLineInfo = false;
		}
	}
}
