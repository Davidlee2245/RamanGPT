using System;
using System.Diagnostics;
using System.Reflection;

namespace System.Xaml.MS.Impl
{
	// Token: 0x02000064 RID: 100
	[DebuggerDisplay("{ClrNamespace} {Assembly.FullName}")]
	internal class AssemblyNamespacePair
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x0002AB9A File Offset: 0x0002999A
		public AssemblyNamespacePair(Assembly asm, string clrNamespace)
		{
			this._assembly = new WeakReference(asm);
			this._clrNamespace = clrNamespace;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0002ABB5 File Offset: 0x000299B5
		public Assembly Assembly
		{
			get
			{
				return (Assembly)this._assembly.Target;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0002ABC7 File Offset: 0x000299C7
		public string ClrNamespace
		{
			get
			{
				return this._clrNamespace;
			}
		}

		// Token: 0x040002CC RID: 716
		private WeakReference _assembly;

		// Token: 0x040002CD RID: 717
		private string _clrNamespace;
	}
}
