using System;
using System.IO;
using System.Runtime.Serialization;
using dnlib.IO;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001C3 RID: 451
	public abstract class UserResourceData : IResourceData, IFileSection
	{
		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001861 RID: 6241 RVA: 0x0004D564 File Offset: 0x0004B764
		public string TypeName
		{
			get
			{
				return this.type.Name;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x0004D571 File Offset: 0x0004B771
		public ResourceTypeCode Code
		{
			get
			{
				return this.type.Code;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001863 RID: 6243 RVA: 0x0004D57E File Offset: 0x0004B77E
		// (set) Token: 0x06001864 RID: 6244 RVA: 0x0004D586 File Offset: 0x0004B786
		public FileOffset StartOffset { get; set; }

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x0004D58F File Offset: 0x0004B78F
		// (set) Token: 0x06001866 RID: 6246 RVA: 0x0004D597 File Offset: 0x0004B797
		public FileOffset EndOffset { get; set; }

		// Token: 0x06001867 RID: 6247 RVA: 0x0004D5A0 File Offset: 0x0004B7A0
		public UserResourceData(UserResourceType type)
		{
			this.type = type;
		}

		// Token: 0x06001868 RID: 6248
		public abstract void WriteData(BinaryWriter writer, IFormatter formatter);

		// Token: 0x040008A2 RID: 2210
		private readonly UserResourceType type;
	}
}
