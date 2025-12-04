using System;

namespace dnlib.DotNet
{
	// Token: 0x02000116 RID: 278
	public sealed class LinkedResource : Resource
	{
		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x00023D99 File Offset: 0x00021F99
		public override ResourceType ResourceType
		{
			get
			{
				return ResourceType.Linked;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00023D9C File Offset: 0x00021F9C
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x00023DA4 File Offset: 0x00021FA4
		public FileDef File
		{
			get
			{
				return this.file;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.file = value;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00023DBC File Offset: 0x00021FBC
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x00023DC9 File Offset: 0x00021FC9
		public byte[] Hash
		{
			get
			{
				return this.file.HashValue;
			}
			set
			{
				this.file.HashValue = value;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00023DD7 File Offset: 0x00021FD7
		public UTF8String FileName
		{
			get
			{
				if (this.file != null)
				{
					return this.file.Name;
				}
				return UTF8String.Empty;
			}
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00023DF2 File Offset: 0x00021FF2
		public LinkedResource(UTF8String name, FileDef file, ManifestResourceAttributes flags) : base(name, flags)
		{
			this.file = file;
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00023E03 File Offset: 0x00022003
		public override string ToString()
		{
			return UTF8String.ToSystemStringOrEmpty(base.Name) + " - file: " + UTF8String.ToSystemStringOrEmpty(this.FileName);
		}

		// Token: 0x0400046C RID: 1132
		private FileDef file;
	}
}
