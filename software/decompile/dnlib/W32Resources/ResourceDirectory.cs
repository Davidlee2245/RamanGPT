using System;
using System.Collections.Generic;
using dnlib.Utils;

namespace dnlib.W32Resources
{
	// Token: 0x02000007 RID: 7
	public abstract class ResourceDirectory : ResourceDirectoryEntry
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002108 File Offset: 0x00000308
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002110 File Offset: 0x00000310
		public uint Characteristics
		{
			get
			{
				return this.characteristics;
			}
			set
			{
				this.characteristics = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002119 File Offset: 0x00000319
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002121 File Offset: 0x00000321
		public uint TimeDateStamp
		{
			get
			{
				return this.timeDateStamp;
			}
			set
			{
				this.timeDateStamp = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000212A File Offset: 0x0000032A
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002132 File Offset: 0x00000332
		public ushort MajorVersion
		{
			get
			{
				return this.majorVersion;
			}
			set
			{
				this.majorVersion = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000213B File Offset: 0x0000033B
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002143 File Offset: 0x00000343
		public ushort MinorVersion
		{
			get
			{
				return this.minorVersion;
			}
			set
			{
				this.minorVersion = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000214C File Offset: 0x0000034C
		public IList<ResourceDirectory> Directories
		{
			get
			{
				return this.directories;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002154 File Offset: 0x00000354
		public IList<ResourceData> Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000215C File Offset: 0x0000035C
		protected ResourceDirectory(ResourceName name) : base(name)
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002168 File Offset: 0x00000368
		public ResourceDirectory FindDirectory(ResourceName name)
		{
			foreach (ResourceDirectory resourceDirectory in this.directories)
			{
				if (resourceDirectory.Name == name)
				{
					return resourceDirectory;
				}
			}
			return null;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000021CC File Offset: 0x000003CC
		public ResourceData FindData(ResourceName name)
		{
			foreach (ResourceData resourceData in this.data)
			{
				if (resourceData.Name == name)
				{
					return resourceData;
				}
			}
			return null;
		}

		// Token: 0x04000006 RID: 6
		protected uint characteristics;

		// Token: 0x04000007 RID: 7
		protected uint timeDateStamp;

		// Token: 0x04000008 RID: 8
		protected ushort majorVersion;

		// Token: 0x04000009 RID: 9
		protected ushort minorVersion;

		// Token: 0x0400000A RID: 10
		private protected LazyList<ResourceDirectory> directories;

		// Token: 0x0400000B RID: 11
		private protected LazyList<ResourceData> data;
	}
}
