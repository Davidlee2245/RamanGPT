using System;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003BF RID: 959
	internal sealed class DotNetHeadersImpl : DotNetHeaders
	{
		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x000828EE File Offset: 0x00080AEE
		public override PeHeaders PeHeaders { get; }

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x000828F6 File Offset: 0x00080AF6
		public override DotNetCor20Data Cor20 { get; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x000828FE File Offset: 0x00080AFE
		public override DotNetMetadataHeaders MetadataHeaders { get; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x00082906 File Offset: 0x00080B06
		public override VirtualArrayData<ByteData> StrongNameSignature { get; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x0008290E File Offset: 0x00080B0E
		public override DotNetMethodProvider MethodProvider { get; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x00082916 File Offset: 0x00080B16
		public override DotNetResourceProvider ResourceProvider { get; }

		// Token: 0x060020EA RID: 8426 RVA: 0x00082920 File Offset: 0x00080B20
		public DotNetHeadersImpl(PeHeaders peHeaders, DotNetCor20Data cor20, DotNetMetadataHeaders metadataHeaders, VirtualArrayData<ByteData> strongNameSignature, DotNetMethodProvider methodProvider, DotNetResourceProvider resourceProvider)
		{
			if (peHeaders == null)
			{
				throw new ArgumentNullException("peHeaders");
			}
			this.PeHeaders = peHeaders;
			if (cor20 == null)
			{
				throw new ArgumentNullException("cor20");
			}
			this.Cor20 = cor20;
			this.MetadataHeaders = metadataHeaders;
			this.StrongNameSignature = strongNameSignature;
			if (methodProvider == null)
			{
				throw new ArgumentNullException("methodProvider");
			}
			this.MethodProvider = methodProvider;
			if (resourceProvider == null)
			{
				throw new ArgumentNullException("resourceProvider");
			}
			this.ResourceProvider = resourceProvider;
		}
	}
}
