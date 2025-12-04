using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000265 RID: 613
	public sealed class ImageCor20Header : FileSection
	{
		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x0005BDA3 File Offset: 0x00059FA3
		public bool HasNativeHeader
		{
			get
			{
				return (this.flags & ComImageFlags.ILLibrary) > (ComImageFlags)0U;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001D9E RID: 7582 RVA: 0x0005BDB0 File Offset: 0x00059FB0
		public uint CB
		{
			get
			{
				return this.cb;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x0005BDB8 File Offset: 0x00059FB8
		public ushort MajorRuntimeVersion
		{
			get
			{
				return this.majorRuntimeVersion;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x0005BDC0 File Offset: 0x00059FC0
		public ushort MinorRuntimeVersion
		{
			get
			{
				return this.minorRuntimeVersion;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x0005BDC8 File Offset: 0x00059FC8
		public ImageDataDirectory Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x0005BDD0 File Offset: 0x00059FD0
		public ComImageFlags Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x0005BDD8 File Offset: 0x00059FD8
		public uint EntryPointToken_or_RVA
		{
			get
			{
				return this.entryPointToken_or_RVA;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x0005BDE0 File Offset: 0x00059FE0
		public ImageDataDirectory Resources
		{
			get
			{
				return this.resources;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x0005BDE8 File Offset: 0x00059FE8
		public ImageDataDirectory StrongNameSignature
		{
			get
			{
				return this.strongNameSignature;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x0005BDF0 File Offset: 0x00059FF0
		public ImageDataDirectory CodeManagerTable
		{
			get
			{
				return this.codeManagerTable;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x0005BDF8 File Offset: 0x00059FF8
		public ImageDataDirectory VTableFixups
		{
			get
			{
				return this.vtableFixups;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x0005BE00 File Offset: 0x0005A000
		public ImageDataDirectory ExportAddressTableJumps
		{
			get
			{
				return this.exportAddressTableJumps;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x0005BE08 File Offset: 0x0005A008
		public ImageDataDirectory ManagedNativeHeader
		{
			get
			{
				return this.managedNativeHeader;
			}
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x0005BE10 File Offset: 0x0005A010
		public ImageCor20Header(ref DataReader reader, bool verify)
		{
			base.SetStartOffset(ref reader);
			this.cb = reader.ReadUInt32();
			if (verify && this.cb < 72U)
			{
				throw new BadImageFormatException("Invalid IMAGE_COR20_HEADER.cb value");
			}
			this.majorRuntimeVersion = reader.ReadUInt16();
			this.minorRuntimeVersion = reader.ReadUInt16();
			this.metadata = new ImageDataDirectory(ref reader, verify);
			this.flags = (ComImageFlags)reader.ReadUInt32();
			this.entryPointToken_or_RVA = reader.ReadUInt32();
			this.resources = new ImageDataDirectory(ref reader, verify);
			this.strongNameSignature = new ImageDataDirectory(ref reader, verify);
			this.codeManagerTable = new ImageDataDirectory(ref reader, verify);
			this.vtableFixups = new ImageDataDirectory(ref reader, verify);
			this.exportAddressTableJumps = new ImageDataDirectory(ref reader, verify);
			this.managedNativeHeader = new ImageDataDirectory(ref reader, verify);
			base.SetEndoffset(ref reader);
		}

		// Token: 0x04000B98 RID: 2968
		private readonly uint cb;

		// Token: 0x04000B99 RID: 2969
		private readonly ushort majorRuntimeVersion;

		// Token: 0x04000B9A RID: 2970
		private readonly ushort minorRuntimeVersion;

		// Token: 0x04000B9B RID: 2971
		private readonly ImageDataDirectory metadata;

		// Token: 0x04000B9C RID: 2972
		private readonly ComImageFlags flags;

		// Token: 0x04000B9D RID: 2973
		private readonly uint entryPointToken_or_RVA;

		// Token: 0x04000B9E RID: 2974
		private readonly ImageDataDirectory resources;

		// Token: 0x04000B9F RID: 2975
		private readonly ImageDataDirectory strongNameSignature;

		// Token: 0x04000BA0 RID: 2976
		private readonly ImageDataDirectory codeManagerTable;

		// Token: 0x04000BA1 RID: 2977
		private readonly ImageDataDirectory vtableFixups;

		// Token: 0x04000BA2 RID: 2978
		private readonly ImageDataDirectory exportAddressTableJumps;

		// Token: 0x04000BA3 RID: 2979
		private readonly ImageDataDirectory managedNativeHeader;
	}
}
