using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200026D RID: 621
	public static class MetadataFactory
	{
		// Token: 0x06001E2D RID: 7725 RVA: 0x0005D110 File Offset: 0x0005B310
		internal static MetadataBase Load(string fileName, CLRRuntimeReaderKind runtime)
		{
			IPEImage ipeimage = null;
			MetadataBase result;
			try
			{
				result = MetadataFactory.Load(ipeimage = new PEImage(fileName), runtime);
			}
			catch
			{
				if (ipeimage != null)
				{
					ipeimage.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x0005D150 File Offset: 0x0005B350
		internal static MetadataBase Load(byte[] data, CLRRuntimeReaderKind runtime)
		{
			IPEImage ipeimage = null;
			MetadataBase result;
			try
			{
				result = MetadataFactory.Load(ipeimage = new PEImage(data), runtime);
			}
			catch
			{
				if (ipeimage != null)
				{
					ipeimage.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x0005D190 File Offset: 0x0005B390
		internal static MetadataBase Load(IntPtr addr, CLRRuntimeReaderKind runtime)
		{
			IPEImage ipeimage = null;
			try
			{
				return MetadataFactory.Load(ipeimage = new PEImage(addr, ImageLayout.Memory, true), runtime);
			}
			catch
			{
				if (ipeimage != null)
				{
					ipeimage.Dispose();
				}
				ipeimage = null;
			}
			MetadataBase result;
			try
			{
				result = MetadataFactory.Load(ipeimage = new PEImage(addr, ImageLayout.File, true), runtime);
			}
			catch
			{
				if (ipeimage != null)
				{
					ipeimage.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x0005D200 File Offset: 0x0005B400
		internal static MetadataBase Load(IntPtr addr, ImageLayout imageLayout, CLRRuntimeReaderKind runtime)
		{
			IPEImage ipeimage = null;
			MetadataBase result;
			try
			{
				result = MetadataFactory.Load(ipeimage = new PEImage(addr, imageLayout, true), runtime);
			}
			catch
			{
				if (ipeimage != null)
				{
					ipeimage.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x0005D240 File Offset: 0x0005B440
		internal static MetadataBase Load(IPEImage peImage, CLRRuntimeReaderKind runtime)
		{
			return MetadataFactory.Create(peImage, runtime, true);
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x0005D24A File Offset: 0x0005B44A
		public static Metadata CreateMetadata(IPEImage peImage)
		{
			return MetadataFactory.CreateMetadata(peImage, CLRRuntimeReaderKind.CLR);
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x0005D253 File Offset: 0x0005B453
		public static Metadata CreateMetadata(IPEImage peImage, CLRRuntimeReaderKind runtime)
		{
			return MetadataFactory.Create(peImage, runtime, true);
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x0005D25D File Offset: 0x0005B45D
		public static Metadata CreateMetadata(IPEImage peImage, bool verify)
		{
			return MetadataFactory.CreateMetadata(peImage, CLRRuntimeReaderKind.CLR, verify);
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x0005D267 File Offset: 0x0005B467
		public static Metadata CreateMetadata(IPEImage peImage, CLRRuntimeReaderKind runtime, bool verify)
		{
			return MetadataFactory.Create(peImage, runtime, verify);
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x0005D274 File Offset: 0x0005B474
		private static MetadataBase Create(IPEImage peImage, CLRRuntimeReaderKind runtime, bool verify)
		{
			MetadataBase metadataBase = null;
			MetadataBase metadataBase2;
			try
			{
				ImageDataDirectory imageDataDirectory = peImage.ImageNTHeaders.OptionalHeader.DataDirectories[14];
				if (imageDataDirectory.VirtualAddress == (RVA)0U)
				{
					throw new BadImageFormatException(".NET data directory RVA is 0");
				}
				DataReader dataReader = peImage.CreateReader(imageDataDirectory.VirtualAddress, 72U);
				ImageCor20Header imageCor20Header = new ImageCor20Header(ref dataReader, verify && runtime == CLRRuntimeReaderKind.CLR);
				if (imageCor20Header.Metadata.VirtualAddress == (RVA)0U)
				{
					throw new BadImageFormatException(".NET metadata RVA is 0");
				}
				RVA virtualAddress = imageCor20Header.Metadata.VirtualAddress;
				DataReader dataReader2 = peImage.CreateReader(virtualAddress);
				MetadataHeader metadataHeader = new MetadataHeader(ref dataReader2, runtime, verify);
				if (verify)
				{
					foreach (StreamHeader streamHeader in metadataHeader.StreamHeaders)
					{
						if ((ulong)streamHeader.Offset + (ulong)streamHeader.StreamSize > (ulong)dataReader2.EndOffset)
						{
							throw new BadImageFormatException("Invalid stream header");
						}
					}
				}
				MetadataFactory.MetadataType metadataType = MetadataFactory.GetMetadataType(metadataHeader.StreamHeaders, runtime);
				if (metadataType != MetadataFactory.MetadataType.Compressed)
				{
					if (metadataType != MetadataFactory.MetadataType.ENC)
					{
						throw new BadImageFormatException("No #~ or #- stream found");
					}
					metadataBase2 = new ENCMetadata(peImage, imageCor20Header, metadataHeader, runtime);
				}
				else
				{
					metadataBase2 = new CompressedMetadata(peImage, imageCor20Header, metadataHeader, runtime);
				}
				metadataBase = metadataBase2;
				metadataBase.Initialize(null);
				metadataBase2 = metadataBase;
			}
			catch
			{
				if (metadataBase != null)
				{
					metadataBase.Dispose();
				}
				throw;
			}
			return metadataBase2;
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x0005D3F4 File Offset: 0x0005B5F4
		internal static MetadataBase CreateStandalonePortablePDB(DataReaderFactory mdReaderFactory, bool verify)
		{
			MetadataBase metadataBase = null;
			MetadataBase metadataBase2;
			try
			{
				DataReader dataReader = mdReaderFactory.CreateReader();
				MetadataHeader metadataHeader = new MetadataHeader(ref dataReader, CLRRuntimeReaderKind.CLR, verify);
				if (verify)
				{
					foreach (StreamHeader streamHeader in metadataHeader.StreamHeaders)
					{
						if (streamHeader.Offset + streamHeader.StreamSize < streamHeader.Offset || streamHeader.Offset + streamHeader.StreamSize > dataReader.Length)
						{
							throw new BadImageFormatException("Invalid stream header");
						}
					}
				}
				MetadataFactory.MetadataType metadataType = MetadataFactory.GetMetadataType(metadataHeader.StreamHeaders, CLRRuntimeReaderKind.CLR);
				if (metadataType != MetadataFactory.MetadataType.Compressed)
				{
					if (metadataType != MetadataFactory.MetadataType.ENC)
					{
						throw new BadImageFormatException("No #~ or #- stream found");
					}
					metadataBase2 = new ENCMetadata(metadataHeader, true, CLRRuntimeReaderKind.CLR);
				}
				else
				{
					metadataBase2 = new CompressedMetadata(metadataHeader, true, CLRRuntimeReaderKind.CLR);
				}
				metadataBase = metadataBase2;
				metadataBase.Initialize(mdReaderFactory);
				metadataBase2 = metadataBase;
			}
			catch
			{
				if (metadataBase != null)
				{
					metadataBase.Dispose();
				}
				throw;
			}
			return metadataBase2;
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x0005D4F4 File Offset: 0x0005B6F4
		private static MetadataFactory.MetadataType GetMetadataType(IList<StreamHeader> streamHeaders, CLRRuntimeReaderKind runtime)
		{
			MetadataFactory.MetadataType? metadataType = null;
			if (runtime == CLRRuntimeReaderKind.CLR)
			{
				using (IEnumerator<StreamHeader> enumerator = streamHeaders.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						StreamHeader streamHeader = enumerator.Current;
						if (metadataType == null)
						{
							if (streamHeader.Name == "#~")
							{
								metadataType = new MetadataFactory.MetadataType?(MetadataFactory.MetadataType.Compressed);
							}
							else if (streamHeader.Name == "#-")
							{
								metadataType = new MetadataFactory.MetadataType?(MetadataFactory.MetadataType.ENC);
							}
						}
						if (streamHeader.Name == "#Schema")
						{
							metadataType = new MetadataFactory.MetadataType?(MetadataFactory.MetadataType.ENC);
						}
					}
					goto IL_EE;
				}
			}
			if (runtime == CLRRuntimeReaderKind.Mono)
			{
				using (IEnumerator<StreamHeader> enumerator = streamHeaders.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						StreamHeader streamHeader2 = enumerator.Current;
						if (streamHeader2.Name == "#~")
						{
							metadataType = new MetadataFactory.MetadataType?(MetadataFactory.MetadataType.Compressed);
						}
						else if (streamHeader2.Name == "#-")
						{
							metadataType = new MetadataFactory.MetadataType?(MetadataFactory.MetadataType.ENC);
							break;
						}
					}
					goto IL_EE;
				}
			}
			throw new ArgumentOutOfRangeException("runtime");
			IL_EE:
			if (metadataType == null)
			{
				return MetadataFactory.MetadataType.Unknown;
			}
			return metadataType.Value;
		}

		// Token: 0x0200034C RID: 844
		private enum MetadataType
		{
			// Token: 0x040011DD RID: 4573
			Unknown,
			// Token: 0x040011DE RID: 4574
			Compressed,
			// Token: 0x040011DF RID: 4575
			ENC
		}
	}
}
