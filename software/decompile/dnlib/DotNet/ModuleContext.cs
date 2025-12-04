using System;
using System.Threading;

namespace dnlib.DotNet
{
	// Token: 0x020000EF RID: 239
	public class ModuleContext
	{
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x0001C2ED File Offset: 0x0001A4ED
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x0001C30F File Offset: 0x0001A50F
		public IAssemblyResolver AssemblyResolver
		{
			get
			{
				if (this.assemblyResolver == null)
				{
					Interlocked.CompareExchange<IAssemblyResolver>(ref this.assemblyResolver, NullResolver.Instance, null);
				}
				return this.assemblyResolver;
			}
			set
			{
				this.assemblyResolver = value;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x0001C318 File Offset: 0x0001A518
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x0001C33A File Offset: 0x0001A53A
		public IResolver Resolver
		{
			get
			{
				if (this.resolver == null)
				{
					Interlocked.CompareExchange<IResolver>(ref this.resolver, NullResolver.Instance, null);
				}
				return this.resolver;
			}
			set
			{
				this.resolver = value;
			}
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0001C343 File Offset: 0x0001A543
		public ModuleContext()
		{
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0001C34B File Offset: 0x0001A54B
		public ModuleContext(IAssemblyResolver assemblyResolver) : this(assemblyResolver, new Resolver(assemblyResolver))
		{
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0001C35A File Offset: 0x0001A55A
		public ModuleContext(IResolver resolver) : this(null, resolver)
		{
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0001C364 File Offset: 0x0001A564
		public ModuleContext(IAssemblyResolver assemblyResolver, IResolver resolver)
		{
			this.assemblyResolver = assemblyResolver;
			this.resolver = resolver;
			if (resolver == null && assemblyResolver != null)
			{
				this.resolver = new Resolver(assemblyResolver);
			}
		}

		// Token: 0x0400036C RID: 876
		private IAssemblyResolver assemblyResolver;

		// Token: 0x0400036D RID: 877
		private IResolver resolver;
	}
}
