using System;
using dnlib.IO;

namespace dnlib.DotNet
{
	// Token: 0x020000D3 RID: 211
	public struct MarshalBlobReader
	{
		// Token: 0x06000907 RID: 2311 RVA: 0x00018198 File Offset: 0x00016398
		public static MarshalType Read(ModuleDefMD module, uint sig)
		{
			return MarshalBlobReader.Read(module, module.BlobStream.CreateReader(sig), default(GenericParamContext));
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x000181C0 File Offset: 0x000163C0
		public static MarshalType Read(ModuleDefMD module, uint sig, GenericParamContext gpContext)
		{
			return MarshalBlobReader.Read(module, module.BlobStream.CreateReader(sig), gpContext);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x000181D8 File Offset: 0x000163D8
		public static MarshalType Read(ModuleDef module, byte[] data)
		{
			return MarshalBlobReader.Read(module, ByteArrayDataReaderFactory.CreateReader(data), default(GenericParamContext));
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000181FA File Offset: 0x000163FA
		public static MarshalType Read(ModuleDef module, byte[] data, GenericParamContext gpContext)
		{
			return MarshalBlobReader.Read(module, ByteArrayDataReaderFactory.CreateReader(data), gpContext);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0001820C File Offset: 0x0001640C
		public static MarshalType Read(ModuleDef module, DataReader reader)
		{
			return MarshalBlobReader.Read(module, reader, default(GenericParamContext));
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0001822C File Offset: 0x0001642C
		public static MarshalType Read(ModuleDef module, DataReader reader, GenericParamContext gpContext)
		{
			return new MarshalBlobReader(module, ref reader, gpContext).Read();
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0001824A File Offset: 0x0001644A
		private MarshalBlobReader(ModuleDef module, ref DataReader reader, GenericParamContext gpContext)
		{
			this.module = module;
			this.reader = reader;
			this.gpContext = gpContext;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00018268 File Offset: 0x00016468
		private MarshalType Read()
		{
			MarshalType result;
			try
			{
				NativeType nativeType = (NativeType)this.reader.ReadByte();
				switch (nativeType)
				{
				case NativeType.FixedSysString:
				{
					int num = (int)(this.CanRead() ? this.reader.ReadCompressedUInt32() : uint.MaxValue);
					result = new FixedSysStringMarshalType(num);
					goto IL_1F9;
				}
				case NativeType.ObjectRef:
				case NativeType.Struct:
					break;
				case NativeType.IUnknown:
				case NativeType.IDispatch:
				case NativeType.IntF:
				{
					int iidParamIndex = (int)(this.CanRead() ? this.reader.ReadCompressedUInt32() : uint.MaxValue);
					return new InterfaceMarshalType(nativeType, iidParamIndex);
				}
				case NativeType.SafeArray:
				{
					VariantType vt = (VariantType)(this.CanRead() ? this.reader.ReadCompressedUInt32() : uint.MaxValue);
					UTF8String utf8String = this.CanRead() ? this.ReadUTF8String() : null;
					ITypeDefOrRef userDefinedSubType = (utf8String == null) ? null : TypeNameParser.ParseReflection(this.module, UTF8String.ToSystemStringOrEmpty(utf8String), null, this.gpContext);
					result = new SafeArrayMarshalType(vt, userDefinedSubType);
					goto IL_1F9;
				}
				case NativeType.FixedArray:
				{
					int num = (int)(this.CanRead() ? this.reader.ReadCompressedUInt32() : uint.MaxValue);
					NativeType elementType = (NativeType)(this.CanRead() ? this.reader.ReadCompressedUInt32() : 4294967294U);
					result = new FixedArrayMarshalType(num, elementType);
					goto IL_1F9;
				}
				default:
					if (nativeType == NativeType.Array)
					{
						NativeType elementType = (NativeType)(this.CanRead() ? this.reader.ReadCompressedUInt32() : 4294967294U);
						int paramNum = (int)(this.CanRead() ? this.reader.ReadCompressedUInt32() : uint.MaxValue);
						int num = (int)(this.CanRead() ? this.reader.ReadCompressedUInt32() : uint.MaxValue);
						int flags = (int)(this.CanRead() ? this.reader.ReadCompressedUInt32() : uint.MaxValue);
						result = new ArrayMarshalType(elementType, paramNum, num, flags);
						goto IL_1F9;
					}
					if (nativeType == NativeType.CustomMarshaler)
					{
						UTF8String guid = this.ReadUTF8String();
						UTF8String nativeTypeName = this.ReadUTF8String();
						UTF8String utf8String2 = this.ReadUTF8String();
						ITypeDefOrRef custMarshaler = (utf8String2.DataLength == 0) ? null : TypeNameParser.ParseReflection(this.module, UTF8String.ToSystemStringOrEmpty(utf8String2), new CAAssemblyRefFinder(this.module), this.gpContext);
						UTF8String cookie = this.ReadUTF8String();
						result = new CustomMarshalType(guid, nativeTypeName, custMarshaler, cookie);
						goto IL_1F9;
					}
					break;
				}
				result = new MarshalType(nativeType);
				IL_1F9:;
			}
			catch
			{
				result = new RawMarshalType(this.reader.ToArray());
			}
			return result;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x000184A4 File Offset: 0x000166A4
		private bool CanRead()
		{
			return this.reader.Position < this.reader.Length;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x000184C0 File Offset: 0x000166C0
		private UTF8String ReadUTF8String()
		{
			uint num = this.reader.ReadCompressedUInt32();
			if (num != 0U)
			{
				return new UTF8String(this.reader.ReadBytes((int)num));
			}
			return UTF8String.Empty;
		}

		// Token: 0x040002D7 RID: 727
		private readonly ModuleDef module;

		// Token: 0x040002D8 RID: 728
		private DataReader reader;

		// Token: 0x040002D9 RID: 729
		private readonly GenericParamContext gpContext;
	}
}
