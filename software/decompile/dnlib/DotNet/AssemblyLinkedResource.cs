using System;

namespace dnlib.DotNet
{
	// Token: 0x02000115 RID: 277
	public sealed class AssemblyLinkedResource : Resource
	{
		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00023D34 File Offset: 0x00021F34
		public override ResourceType ResourceType
		{
			get
			{
				return ResourceType.AssemblyLinked;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x00023D37 File Offset: 0x00021F37
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x00023D3F File Offset: 0x00021F3F
		public AssemblyRef Assembly
		{
			get
			{
				return this.asmRef;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.asmRef = value;
			}
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00023D57 File Offset: 0x00021F57
		public AssemblyLinkedResource(UTF8String name, AssemblyRef asmRef, ManifestResourceAttributes flags) : base(name, flags)
		{
			if (asmRef == null)
			{
				throw new ArgumentNullException("asmRef");
			}
			this.asmRef = asmRef;
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x00023D77 File Offset: 0x00021F77
		public override string ToString()
		{
			return UTF8String.ToSystemStringOrEmpty(base.Name) + " - assembly: " + this.asmRef.FullName;
		}

		// Token: 0x0400046B RID: 1131
		private AssemblyRef asmRef;
	}
}
