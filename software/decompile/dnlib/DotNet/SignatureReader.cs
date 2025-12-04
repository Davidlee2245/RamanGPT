using System;
using System.Collections.Generic;
using System.IO;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet
{
	// Token: 0x02000124 RID: 292
	public struct SignatureReader
	{
		// Token: 0x06000F9D RID: 3997 RVA: 0x0002A2CC File Offset: 0x000284CC
		public static CallingConventionSig ReadSig(ModuleDefMD readerModule, uint sig)
		{
			return SignatureReader.ReadSig(readerModule, sig, default(GenericParamContext));
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0002A2EC File Offset: 0x000284EC
		public static CallingConventionSig ReadSig(ModuleDefMD readerModule, uint sig, GenericParamContext gpContext)
		{
			CallingConventionSig result;
			try
			{
				SignatureReader signatureReader = new SignatureReader(readerModule, sig, gpContext);
				if (signatureReader.reader.Length == 0U)
				{
					result = null;
				}
				else
				{
					CallingConventionSig callingConventionSig = signatureReader.ReadSig();
					if (callingConventionSig != null)
					{
						callingConventionSig.ExtraData = signatureReader.GetExtraData();
					}
					result = callingConventionSig;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0002A348 File Offset: 0x00028548
		public static CallingConventionSig ReadSig(ModuleDefMD module, byte[] signature)
		{
			return SignatureReader.ReadSig(module, module.CorLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), default(GenericParamContext));
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0002A370 File Offset: 0x00028570
		public static CallingConventionSig ReadSig(ModuleDefMD module, byte[] signature, GenericParamContext gpContext)
		{
			return SignatureReader.ReadSig(module, module.CorLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), gpContext);
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0002A388 File Offset: 0x00028588
		public static CallingConventionSig ReadSig(ModuleDefMD module, DataReader signature)
		{
			return SignatureReader.ReadSig(module, module.CorLibTypes, signature, default(GenericParamContext));
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0002A3AB File Offset: 0x000285AB
		public static CallingConventionSig ReadSig(ModuleDefMD module, DataReader signature, GenericParamContext gpContext)
		{
			return SignatureReader.ReadSig(module, module.CorLibTypes, signature, gpContext);
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0002A3BC File Offset: 0x000285BC
		public static CallingConventionSig ReadSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, byte[] signature)
		{
			return SignatureReader.ReadSig(helper, corLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), default(GenericParamContext));
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x0002A3DF File Offset: 0x000285DF
		public static CallingConventionSig ReadSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, byte[] signature, GenericParamContext gpContext)
		{
			return SignatureReader.ReadSig(helper, corLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), gpContext);
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0002A3F0 File Offset: 0x000285F0
		public static CallingConventionSig ReadSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, DataReader signature)
		{
			return SignatureReader.ReadSig(helper, corLibTypes, signature, default(GenericParamContext));
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0002A410 File Offset: 0x00028610
		public static CallingConventionSig ReadSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, DataReader signature, GenericParamContext gpContext)
		{
			CallingConventionSig result;
			try
			{
				SignatureReader signatureReader = new SignatureReader(helper, corLibTypes, ref signature, gpContext);
				if (signatureReader.reader.Length == 0U)
				{
					result = null;
				}
				else
				{
					result = signatureReader.ReadSig();
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0002A45C File Offset: 0x0002865C
		public static TypeSig ReadTypeSig(ModuleDefMD readerModule, uint sig)
		{
			return SignatureReader.ReadTypeSig(readerModule, sig, default(GenericParamContext));
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0002A47C File Offset: 0x0002867C
		public static TypeSig ReadTypeSig(ModuleDefMD readerModule, uint sig, GenericParamContext gpContext)
		{
			TypeSig result;
			try
			{
				SignatureReader signatureReader = new SignatureReader(readerModule, sig, gpContext);
				result = signatureReader.ReadType();
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0002A4B4 File Offset: 0x000286B4
		public static TypeSig ReadTypeSig(ModuleDefMD readerModule, uint sig, out byte[] extraData)
		{
			return SignatureReader.ReadTypeSig(readerModule, sig, default(GenericParamContext), out extraData);
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0002A4D4 File Offset: 0x000286D4
		public static TypeSig ReadTypeSig(ModuleDefMD readerModule, uint sig, GenericParamContext gpContext, out byte[] extraData)
		{
			TypeSig result;
			try
			{
				SignatureReader signatureReader = new SignatureReader(readerModule, sig, gpContext);
				TypeSig typeSig;
				try
				{
					typeSig = signatureReader.ReadType();
				}
				catch (IOException)
				{
					signatureReader.reader.Position = 0U;
					typeSig = null;
				}
				extraData = signatureReader.GetExtraData();
				result = typeSig;
			}
			catch
			{
				extraData = null;
				result = null;
			}
			return result;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0002A53C File Offset: 0x0002873C
		public static TypeSig ReadTypeSig(ModuleDefMD module, byte[] signature)
		{
			return SignatureReader.ReadTypeSig(module, module.CorLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), default(GenericParamContext));
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0002A564 File Offset: 0x00028764
		public static TypeSig ReadTypeSig(ModuleDefMD module, byte[] signature, GenericParamContext gpContext)
		{
			return SignatureReader.ReadTypeSig(module, module.CorLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), gpContext);
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0002A57C File Offset: 0x0002877C
		public static TypeSig ReadTypeSig(ModuleDefMD module, DataReader signature)
		{
			return SignatureReader.ReadTypeSig(module, module.CorLibTypes, signature, default(GenericParamContext));
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0002A59F File Offset: 0x0002879F
		public static TypeSig ReadTypeSig(ModuleDefMD module, DataReader signature, GenericParamContext gpContext)
		{
			return SignatureReader.ReadTypeSig(module, module.CorLibTypes, signature, gpContext);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0002A5B0 File Offset: 0x000287B0
		public static TypeSig ReadTypeSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, byte[] signature)
		{
			return SignatureReader.ReadTypeSig(helper, corLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), default(GenericParamContext));
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0002A5D3 File Offset: 0x000287D3
		public static TypeSig ReadTypeSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, byte[] signature, GenericParamContext gpContext)
		{
			return SignatureReader.ReadTypeSig(helper, corLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), gpContext);
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0002A5E4 File Offset: 0x000287E4
		public static TypeSig ReadTypeSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, DataReader signature)
		{
			return SignatureReader.ReadTypeSig(helper, corLibTypes, signature, default(GenericParamContext));
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0002A604 File Offset: 0x00028804
		public static TypeSig ReadTypeSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, DataReader signature, GenericParamContext gpContext)
		{
			byte[] array;
			return SignatureReader.ReadTypeSig(helper, corLibTypes, signature, gpContext, out array);
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0002A61C File Offset: 0x0002881C
		public static TypeSig ReadTypeSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, byte[] signature, GenericParamContext gpContext, out byte[] extraData)
		{
			return SignatureReader.ReadTypeSig(helper, corLibTypes, ByteArrayDataReaderFactory.CreateReader(signature), gpContext, out extraData);
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0002A630 File Offset: 0x00028830
		public static TypeSig ReadTypeSig(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, DataReader signature, GenericParamContext gpContext, out byte[] extraData)
		{
			TypeSig result;
			try
			{
				SignatureReader signatureReader = new SignatureReader(helper, corLibTypes, ref signature, gpContext);
				TypeSig typeSig;
				try
				{
					typeSig = signatureReader.ReadType();
				}
				catch (IOException)
				{
					signatureReader.reader.Position = 0U;
					typeSig = null;
				}
				extraData = signatureReader.GetExtraData();
				result = typeSig;
			}
			catch
			{
				extraData = null;
				result = null;
			}
			return result;
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0002A698 File Offset: 0x00028898
		private SignatureReader(ModuleDefMD readerModule, uint sig, GenericParamContext gpContext)
		{
			this.helper = readerModule;
			this.corLibTypes = readerModule.CorLibTypes;
			this.reader = readerModule.BlobStream.CreateReader(sig);
			this.gpContext = gpContext;
			this.recursionCounter = default(RecursionCounter);
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0002A6D2 File Offset: 0x000288D2
		private SignatureReader(ISignatureReaderHelper helper, ICorLibTypes corLibTypes, ref DataReader reader, GenericParamContext gpContext)
		{
			this.helper = helper;
			this.corLibTypes = corLibTypes;
			this.reader = reader;
			this.gpContext = gpContext;
			this.recursionCounter = default(RecursionCounter);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0002A702 File Offset: 0x00028902
		private byte[] GetExtraData()
		{
			if (this.reader.Position == this.reader.Length)
			{
				return null;
			}
			return this.reader.ReadRemainingBytes();
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0002A72C File Offset: 0x0002892C
		private CallingConventionSig ReadSig()
		{
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			CallingConvention callingConvention = (CallingConvention)this.reader.ReadByte();
			CallingConventionSig result;
			switch (callingConvention & CallingConvention.Mask)
			{
			case CallingConvention.Default:
			case CallingConvention.C:
			case CallingConvention.StdCall:
			case CallingConvention.ThisCall:
			case CallingConvention.FastCall:
			case CallingConvention.VarArg:
			case CallingConvention.NativeVarArg:
				result = this.ReadMethod(callingConvention);
				goto IL_8C;
			case CallingConvention.Field:
				result = this.ReadField(callingConvention);
				goto IL_8C;
			case CallingConvention.LocalSig:
				result = this.ReadLocalSig(callingConvention);
				goto IL_8C;
			case CallingConvention.Property:
				result = this.ReadProperty(callingConvention);
				goto IL_8C;
			case CallingConvention.GenericInst:
				result = this.ReadGenericInstMethod(callingConvention);
				goto IL_8C;
			}
			result = null;
			IL_8C:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0002A7D1 File Offset: 0x000289D1
		private FieldSig ReadField(CallingConvention callingConvention)
		{
			return new FieldSig(callingConvention, this.ReadType());
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0002A7DF File Offset: 0x000289DF
		private MethodSig ReadMethod(CallingConvention callingConvention)
		{
			return this.ReadSig<MethodSig>(new MethodSig(callingConvention));
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0002A7ED File Offset: 0x000289ED
		private PropertySig ReadProperty(CallingConvention callingConvention)
		{
			return this.ReadSig<PropertySig>(new PropertySig(callingConvention));
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0002A7FC File Offset: 0x000289FC
		private T ReadSig<T>(T methodSig) where T : MethodBaseSig
		{
			if (methodSig.Generic)
			{
				uint genParamCount;
				if (!this.reader.TryReadCompressedUInt32(out genParamCount))
				{
					return default(T);
				}
				methodSig.GenParamCount = genParamCount;
			}
			uint num;
			if (!this.reader.TryReadCompressedUInt32(out num))
			{
				return default(T);
			}
			methodSig.RetType = this.ReadType();
			IList<TypeSig> list = methodSig.Params;
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				TypeSig typeSig = this.ReadType();
				if (typeSig is SentinelSig)
				{
					if (methodSig.ParamsAfterSentinel == null)
					{
						list = (methodSig.ParamsAfterSentinel = new List<TypeSig>((int)(num - num2)));
					}
					num2 -= 1U;
				}
				else
				{
					list.Add(typeSig);
				}
			}
			return methodSig;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0002A8C8 File Offset: 0x00028AC8
		private LocalSig ReadLocalSig(CallingConvention callingConvention)
		{
			uint num;
			if (!this.reader.TryReadCompressedUInt32(out num))
			{
				return null;
			}
			LocalSig localSig = new LocalSig(callingConvention, num);
			IList<TypeSig> locals = localSig.Locals;
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				locals.Add(this.ReadType());
			}
			return localSig;
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0002A910 File Offset: 0x00028B10
		private GenericInstMethodSig ReadGenericInstMethod(CallingConvention callingConvention)
		{
			uint num;
			if (!this.reader.TryReadCompressedUInt32(out num))
			{
				return null;
			}
			GenericInstMethodSig genericInstMethodSig = new GenericInstMethodSig(callingConvention, num);
			IList<TypeSig> genericArguments = genericInstMethodSig.GenericArguments;
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				genericArguments.Add(this.ReadType());
			}
			return genericInstMethodSig;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0002A958 File Offset: 0x00028B58
		private TypeSig ReadType()
		{
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			TypeSig result = null;
			switch (this.reader.ReadByte())
			{
			case 1:
				result = this.corLibTypes.Void;
				goto IL_524;
			case 2:
				result = this.corLibTypes.Boolean;
				goto IL_524;
			case 3:
				result = this.corLibTypes.Char;
				goto IL_524;
			case 4:
				result = this.corLibTypes.SByte;
				goto IL_524;
			case 5:
				result = this.corLibTypes.Byte;
				goto IL_524;
			case 6:
				result = this.corLibTypes.Int16;
				goto IL_524;
			case 7:
				result = this.corLibTypes.UInt16;
				goto IL_524;
			case 8:
				result = this.corLibTypes.Int32;
				goto IL_524;
			case 9:
				result = this.corLibTypes.UInt32;
				goto IL_524;
			case 10:
				result = this.corLibTypes.Int64;
				goto IL_524;
			case 11:
				result = this.corLibTypes.UInt64;
				goto IL_524;
			case 12:
				result = this.corLibTypes.Single;
				goto IL_524;
			case 13:
				result = this.corLibTypes.Double;
				goto IL_524;
			case 14:
				result = this.corLibTypes.String;
				goto IL_524;
			case 15:
				result = new PtrSig(this.ReadType());
				goto IL_524;
			case 16:
				result = new ByRefSig(this.ReadType());
				goto IL_524;
			case 17:
				result = new ValueTypeSig(this.ReadTypeDefOrRef(false));
				goto IL_524;
			case 18:
				result = new ClassSig(this.ReadTypeDefOrRef(false));
				goto IL_524;
			case 19:
			{
				uint num;
				if (this.reader.TryReadCompressedUInt32(out num))
				{
					result = new GenericVar(num, this.gpContext.Type);
					goto IL_524;
				}
				goto IL_524;
			}
			case 20:
			{
				TypeSig typeSig = this.ReadType();
				uint num2;
				if (!this.reader.TryReadCompressedUInt32(out num2) || num2 > 64U)
				{
					goto IL_524;
				}
				if (num2 == 0U)
				{
					result = new ArraySig(typeSig, num2);
					goto IL_524;
				}
				uint num;
				if (!this.reader.TryReadCompressedUInt32(out num) || num > 64U)
				{
					goto IL_524;
				}
				List<uint> list = new List<uint>((int)num);
				for (uint num3 = 0U; num3 < num; num3 += 1U)
				{
					uint item;
					if (!this.reader.TryReadCompressedUInt32(out item))
					{
						goto IL_524;
					}
					list.Add(item);
				}
				if (this.reader.TryReadCompressedUInt32(out num) && num <= 64U)
				{
					List<int> list2 = new List<int>((int)num);
					for (uint num3 = 0U; num3 < num; num3 += 1U)
					{
						int item2;
						if (!this.reader.TryReadCompressedInt32(out item2))
						{
							goto IL_524;
						}
						list2.Add(item2);
					}
					result = new ArraySig(typeSig, num2, list, list2);
					goto IL_524;
				}
				goto IL_524;
			}
			case 21:
			{
				TypeSig typeSig = this.ReadType();
				uint num;
				if (this.reader.TryReadCompressedUInt32(out num))
				{
					GenericInstSig genericInstSig = new GenericInstSig(typeSig as ClassOrValueTypeSig, num);
					IList<TypeSig> genericArguments = genericInstSig.GenericArguments;
					for (uint num3 = 0U; num3 < num; num3 += 1U)
					{
						genericArguments.Add(this.ReadType());
					}
					result = genericInstSig;
					goto IL_524;
				}
				goto IL_524;
			}
			case 22:
				result = this.corLibTypes.TypedReference;
				goto IL_524;
			case 23:
			{
				TypeSig typeSig = this.ReadType();
				uint num;
				if (this.reader.TryReadCompressedUInt32(out num))
				{
					result = new ValueArraySig(typeSig, num);
					goto IL_524;
				}
				goto IL_524;
			}
			case 24:
				result = this.corLibTypes.IntPtr;
				goto IL_524;
			case 25:
				result = this.corLibTypes.UIntPtr;
				goto IL_524;
			case 27:
				result = new FnPtrSig(this.ReadSig());
				goto IL_524;
			case 28:
				result = this.corLibTypes.Object;
				goto IL_524;
			case 29:
				result = new SZArraySig(this.ReadType());
				goto IL_524;
			case 30:
			{
				uint num;
				if (this.reader.TryReadCompressedUInt32(out num))
				{
					result = new GenericMVar(num, this.gpContext.Method);
					goto IL_524;
				}
				goto IL_524;
			}
			case 31:
				result = new CModReqdSig(this.ReadTypeDefOrRef(true), this.ReadType());
				goto IL_524;
			case 32:
				result = new CModOptSig(this.ReadTypeDefOrRef(true), this.ReadType());
				goto IL_524;
			case 33:
			{
				IntPtr address;
				if (IntPtr.Size == 4)
				{
					address = new IntPtr(this.reader.ReadInt32());
				}
				else
				{
					address = new IntPtr(this.reader.ReadInt64());
				}
				result = this.helper.ConvertRTInternalAddress(address);
				goto IL_524;
			}
			case 63:
			{
				uint num;
				if (this.reader.TryReadCompressedUInt32(out num))
				{
					result = new ModuleSig(num, this.ReadType());
					goto IL_524;
				}
				goto IL_524;
			}
			case 65:
				result = new SentinelSig();
				goto IL_524;
			case 69:
				result = new PinnedSig(this.ReadType());
				goto IL_524;
			}
			result = null;
			IL_524:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0002AE98 File Offset: 0x00029098
		private ITypeDefOrRef ReadTypeDefOrRef(bool allowTypeSpec)
		{
			uint codedToken;
			if (!this.reader.TryReadCompressedUInt32(out codedToken))
			{
				return null;
			}
			if (!allowTypeSpec && CodedToken.TypeDefOrRef.Decode2(codedToken).Table == Table.TypeSpec)
			{
				return null;
			}
			return this.helper.ResolveTypeDefOrRef(codedToken, default(GenericParamContext));
		}

		// Token: 0x040004E2 RID: 1250
		private const uint MaxArrayRank = 64U;

		// Token: 0x040004E3 RID: 1251
		private readonly ISignatureReaderHelper helper;

		// Token: 0x040004E4 RID: 1252
		private readonly ICorLibTypes corLibTypes;

		// Token: 0x040004E5 RID: 1253
		private DataReader reader;

		// Token: 0x040004E6 RID: 1254
		private readonly GenericParamContext gpContext;

		// Token: 0x040004E7 RID: 1255
		private RecursionCounter recursionCounter;
	}
}
