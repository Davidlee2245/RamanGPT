using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet
{
	// Token: 0x02000113 RID: 275
	public abstract class Resource : IMDTokenProvider
	{
		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x00023C07 File Offset: 0x00021E07
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.ManifestResource, this.rid);
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00023C16 File Offset: 0x00021E16
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x00023C1E File Offset: 0x00021E1E
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00023C27 File Offset: 0x00021E27
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x00023C2F File Offset: 0x00021E2F
		public uint? Offset
		{
			get
			{
				return this.offset;
			}
			set
			{
				this.offset = value;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x00023C38 File Offset: 0x00021E38
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x00023C40 File Offset: 0x00021E40
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x00023C49 File Offset: 0x00021E49
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x00023C51 File Offset: 0x00021E51
		public ManifestResourceAttributes Attributes
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000E46 RID: 3654
		public abstract ResourceType ResourceType { get; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00023C5A File Offset: 0x00021E5A
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x00023C64 File Offset: 0x00021E64
		public ManifestResourceAttributes Visibility
		{
			get
			{
				return this.flags & ManifestResourceAttributes.VisibilityMask;
			}
			set
			{
				this.flags = ((this.flags & ~ManifestResourceAttributes.VisibilityMask) | (value & ManifestResourceAttributes.VisibilityMask));
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00023C79 File Offset: 0x00021E79
		public bool IsPublic
		{
			get
			{
				return (this.flags & ManifestResourceAttributes.VisibilityMask) == ManifestResourceAttributes.Public;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00023C86 File Offset: 0x00021E86
		public bool IsPrivate
		{
			get
			{
				return (this.flags & ManifestResourceAttributes.VisibilityMask) == ManifestResourceAttributes.Private;
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00023C93 File Offset: 0x00021E93
		protected Resource(UTF8String name, ManifestResourceAttributes flags)
		{
			this.name = name;
			this.flags = flags;
		}

		// Token: 0x04000464 RID: 1124
		private uint rid;

		// Token: 0x04000465 RID: 1125
		private uint? offset;

		// Token: 0x04000466 RID: 1126
		private UTF8String name;

		// Token: 0x04000467 RID: 1127
		private ManifestResourceAttributes flags;
	}
}
