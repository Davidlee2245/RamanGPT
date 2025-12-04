using System;
using System.Diagnostics;

namespace System.Xaml
{
	// Token: 0x02000029 RID: 41
	[DebuggerDisplay("Prefix={Prefix} Namespace={Namespace}")]
	public class NamespaceDeclaration
	{
		// Token: 0x06000164 RID: 356 RVA: 0x0001F20D File Offset: 0x0001E00D
		public NamespaceDeclaration(string ns, string prefix)
		{
			this.ns = ns;
			this.prefix = prefix;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0001F223 File Offset: 0x0001E023
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0001F22B File Offset: 0x0001E02B
		public string Namespace
		{
			get
			{
				return this.ns;
			}
		}

		// Token: 0x040001AD RID: 429
		private string prefix;

		// Token: 0x040001AE RID: 430
		private string ns;
	}
}
