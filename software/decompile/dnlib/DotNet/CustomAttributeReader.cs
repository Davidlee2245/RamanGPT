using System;
using System.Collections.Generic;
using System.IO;
using dnlib.IO;

namespace dnlib.DotNet
{
	// Token: 0x02000073 RID: 115
	public struct CustomAttributeReader
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
		public static CustomAttribute Read(ModuleDefMD readerModule, ICustomAttributeType ctor, uint offset)
		{
			return CustomAttributeReader.Read(readerModule, ctor, offset, default(GenericParamContext));
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0000D2F4 File Offset: 0x0000B4F4
		public static CustomAttribute Read(ModuleDefMD readerModule, ICustomAttributeType ctor, uint offset, GenericParamContext gpContext)
		{
			CustomAttributeReader customAttributeReader = new CustomAttributeReader(readerModule, offset, gpContext);
			CustomAttribute result;
			try
			{
				if (ctor == null)
				{
					result = customAttributeReader.CreateRaw(ctor);
				}
				else
				{
					result = customAttributeReader.Read(ctor);
				}
			}
			catch (CABlobParserException)
			{
				result = customAttributeReader.CreateRaw(ctor);
			}
			catch (IOException)
			{
				result = customAttributeReader.CreateRaw(ctor);
			}
			return result;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0000D35C File Offset: 0x0000B55C
		private CustomAttribute CreateRaw(ICustomAttributeType ctor)
		{
			return new CustomAttribute(ctor, this.GetRawBlob());
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0000D36C File Offset: 0x0000B56C
		public static CustomAttribute Read(ModuleDef module, byte[] caBlob, ICustomAttributeType ctor)
		{
			return CustomAttributeReader.Read(module, ByteArrayDataReaderFactory.CreateReader(caBlob), ctor, default(GenericParamContext));
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0000D390 File Offset: 0x0000B590
		public static CustomAttribute Read(ModuleDef module, DataReader reader, ICustomAttributeType ctor)
		{
			return CustomAttributeReader.Read(module, ref reader, ctor, default(GenericParamContext));
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000D3AF File Offset: 0x0000B5AF
		public static CustomAttribute Read(ModuleDef module, byte[] caBlob, ICustomAttributeType ctor, GenericParamContext gpContext)
		{
			return CustomAttributeReader.Read(module, ByteArrayDataReaderFactory.CreateReader(caBlob), ctor, gpContext);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0000D3BF File Offset: 0x0000B5BF
		public static CustomAttribute Read(ModuleDef module, DataReader reader, ICustomAttributeType ctor, GenericParamContext gpContext)
		{
			return CustomAttributeReader.Read(module, ref reader, ctor, gpContext);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0000D3CC File Offset: 0x0000B5CC
		private static CustomAttribute Read(ModuleDef module, ref DataReader reader, ICustomAttributeType ctor, GenericParamContext gpContext)
		{
			CustomAttributeReader customAttributeReader = new CustomAttributeReader(module, ref reader, gpContext);
			CustomAttribute result;
			try
			{
				if (ctor == null)
				{
					result = customAttributeReader.CreateRaw(ctor);
				}
				else
				{
					result = customAttributeReader.Read(ctor);
				}
			}
			catch (CABlobParserException)
			{
				result = customAttributeReader.CreateRaw(ctor);
			}
			catch (IOException)
			{
				result = customAttributeReader.CreateRaw(ctor);
			}
			return result;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0000D430 File Offset: 0x0000B630
		internal static List<CANamedArgument> ReadNamedArguments(ModuleDef module, ref DataReader reader, int numNamedArgs, GenericParamContext gpContext)
		{
			List<CANamedArgument> result;
			try
			{
				CustomAttributeReader customAttributeReader = new CustomAttributeReader(module, ref reader, gpContext);
				List<CANamedArgument> list = customAttributeReader.ReadNamedArguments(numNamedArgs);
				reader.CurrentOffset = customAttributeReader.reader.CurrentOffset;
				result = list;
			}
			catch (CABlobParserException)
			{
				result = null;
			}
			catch (IOException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0000D48C File Offset: 0x0000B68C
		private CustomAttributeReader(ModuleDefMD readerModule, uint offset, GenericParamContext gpContext)
		{
			this.module = readerModule;
			this.caBlobOffset = offset;
			this.reader = readerModule.BlobStream.CreateReader(offset);
			this.genericArguments = null;
			this.recursionCounter = default(RecursionCounter);
			this.verifyReadAllBytes = false;
			this.gpContext = gpContext;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0000D4DA File Offset: 0x0000B6DA
		private CustomAttributeReader(ModuleDef module, ref DataReader reader, GenericParamContext gpContext)
		{
			this.module = module;
			this.caBlobOffset = 0U;
			this.reader = reader;
			this.genericArguments = null;
			this.recursionCounter = default(RecursionCounter);
			this.verifyReadAllBytes = false;
			this.gpContext = gpContext;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0000D517 File Offset: 0x0000B717
		private byte[] GetRawBlob()
		{
			return this.reader.ToArray();
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0000D524 File Offset: 0x0000B724
		private CustomAttribute Read(ICustomAttributeType ctor)
		{
			MethodSig methodSig = (ctor != null) ? ctor.MethodSig : null;
			if (methodSig == null)
			{
				throw new CABlobParserException("ctor is null or not a method");
			}
			MemberRef memberRef = ctor as MemberRef;
			if (memberRef != null)
			{
				TypeSpec typeSpec = memberRef.Class as TypeSpec;
				if (typeSpec != null)
				{
					GenericInstSig genericInstSig = typeSpec.TypeSig as GenericInstSig;
					if (genericInstSig != null)
					{
						this.genericArguments = new GenericArguments();
						this.genericArguments.PushTypeArgs(genericInstSig.GenericArguments);
					}
				}
			}
			IList<TypeSig> @params = methodSig.Params;
			if ((@params.Count != 0 || this.reader.Position != this.reader.Length) && this.reader.ReadUInt16() != 1)
			{
				throw new CABlobParserException("Invalid CA blob prolog");
			}
			List<CAArgument> list = new List<CAArgument>(@params.Count);
			int count = @params.Count;
			for (int i = 0; i < count; i++)
			{
				list.Add(this.ReadFixedArg(this.FixTypeSig(@params[i])));
			}
			int numNamedArgs = (int)((this.reader.Position == this.reader.Length) ? 0 : this.reader.ReadUInt16());
			List<CANamedArgument> namedArguments = this.ReadNamedArguments(numNamedArgs);
			if (this.verifyReadAllBytes && this.reader.Position != this.reader.Length)
			{
				throw new CABlobParserException("Not all CA blob bytes were read");
			}
			return new CustomAttribute(ctor, list, namedArguments, this.caBlobOffset);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0000D684 File Offset: 0x0000B884
		private List<CANamedArgument> ReadNamedArguments(int numNamedArgs)
		{
			List<CANamedArgument> list = new List<CANamedArgument>(numNamedArgs);
			int num = 0;
			while (num < numNamedArgs && this.reader.Position != this.reader.Length)
			{
				list.Add(this.ReadNamedArgument());
				num++;
			}
			return list;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0000D6C9 File Offset: 0x0000B8C9
		private TypeSig FixTypeSig(TypeSig type)
		{
			return this.SubstituteGenericParameter(type.RemoveModifiers()).RemoveModifiers();
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0000D6DC File Offset: 0x0000B8DC
		private TypeSig SubstituteGenericParameter(TypeSig type)
		{
			if (this.genericArguments == null)
			{
				return type;
			}
			return this.genericArguments.Resolve(type);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0000D6F4 File Offset: 0x0000B8F4
		private CAArgument ReadFixedArg(TypeSig argType)
		{
			if (!this.recursionCounter.Increment())
			{
				throw new CABlobParserException("Too much recursion");
			}
			if (argType == null)
			{
				throw new CABlobParserException("null argType");
			}
			SZArraySig szarraySig = argType as SZArraySig;
			CAArgument result;
			if (szarraySig != null)
			{
				result = this.ReadArrayArgument(szarraySig);
			}
			else
			{
				result = this.ReadElem(argType);
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0000D750 File Offset: 0x0000B950
		private CAArgument ReadElem(TypeSig argType)
		{
			if (argType == null)
			{
				throw new CABlobParserException("null argType");
			}
			TypeSig typeSig;
			object obj = this.ReadValue((SerializationType)argType.ElementType, argType, out typeSig);
			if (typeSig == null)
			{
				throw new CABlobParserException("Invalid arg type");
			}
			if (obj is CAArgument)
			{
				return (CAArgument)obj;
			}
			return new CAArgument(typeSig, obj);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0000D7A0 File Offset: 0x0000B9A0
		private object ReadValue(SerializationType etype, TypeSig argType, out TypeSig realArgType)
		{
			if (!this.recursionCounter.Increment())
			{
				throw new CABlobParserException("Too much recursion");
			}
			object result;
			if (etype <= SerializationType.Type)
			{
				switch (etype)
				{
				case SerializationType.Boolean:
					realArgType = this.module.CorLibTypes.Boolean;
					result = (this.reader.ReadByte() > 0);
					goto IL_3DA;
				case SerializationType.Char:
					realArgType = this.module.CorLibTypes.Char;
					result = this.reader.ReadChar();
					goto IL_3DA;
				case SerializationType.I1:
					realArgType = this.module.CorLibTypes.SByte;
					result = this.reader.ReadSByte();
					goto IL_3DA;
				case SerializationType.U1:
					realArgType = this.module.CorLibTypes.Byte;
					result = this.reader.ReadByte();
					goto IL_3DA;
				case SerializationType.I2:
					realArgType = this.module.CorLibTypes.Int16;
					result = this.reader.ReadInt16();
					goto IL_3DA;
				case SerializationType.U2:
					realArgType = this.module.CorLibTypes.UInt16;
					result = this.reader.ReadUInt16();
					goto IL_3DA;
				case SerializationType.I4:
					realArgType = this.module.CorLibTypes.Int32;
					result = this.reader.ReadInt32();
					goto IL_3DA;
				case SerializationType.U4:
					realArgType = this.module.CorLibTypes.UInt32;
					result = this.reader.ReadUInt32();
					goto IL_3DA;
				case SerializationType.I8:
					realArgType = this.module.CorLibTypes.Int64;
					result = this.reader.ReadInt64();
					goto IL_3DA;
				case SerializationType.U8:
					realArgType = this.module.CorLibTypes.UInt64;
					result = this.reader.ReadUInt64();
					goto IL_3DA;
				case SerializationType.R4:
					realArgType = this.module.CorLibTypes.Single;
					result = this.reader.ReadSingle();
					goto IL_3DA;
				case SerializationType.R8:
					realArgType = this.module.CorLibTypes.Double;
					result = this.reader.ReadDouble();
					goto IL_3DA;
				case SerializationType.String:
					realArgType = this.module.CorLibTypes.String;
					result = this.ReadUTF8String();
					goto IL_3DA;
				case (SerializationType)15:
				case (SerializationType)16:
				case (SerializationType)19:
				case (SerializationType)20:
				case (SerializationType)21:
				case (SerializationType)22:
				case (SerializationType)23:
				case (SerializationType)24:
				case (SerializationType)25:
				case (SerializationType)26:
				case (SerializationType)27:
					goto IL_3CF;
				case (SerializationType)17:
					if (argType == null)
					{
						throw new CABlobParserException("Invalid element type");
					}
					realArgType = argType;
					result = this.ReadEnumValue(CustomAttributeReader.GetEnumUnderlyingType(argType));
					goto IL_3DA;
				case (SerializationType)18:
				{
					TypeDefOrRefSig typeDefOrRefSig = argType as TypeDefOrRefSig;
					if (typeDefOrRefSig != null && typeDefOrRefSig.DefinitionAssembly.IsCorLib() && typeDefOrRefSig.Namespace == "System")
					{
						if (typeDefOrRefSig.TypeName == "Type")
						{
							result = this.ReadValue(SerializationType.Type, typeDefOrRefSig, out realArgType);
							goto IL_3DA;
						}
						if (typeDefOrRefSig.TypeName == "String")
						{
							result = this.ReadValue(SerializationType.String, typeDefOrRefSig, out realArgType);
							goto IL_3DA;
						}
						if (typeDefOrRefSig.TypeName == "Object")
						{
							result = this.ReadValue(SerializationType.TaggedObject, typeDefOrRefSig, out realArgType);
							goto IL_3DA;
						}
					}
					realArgType = argType;
					result = this.ReadEnumValue(null);
					goto IL_3DA;
				}
				case (SerializationType)28:
					break;
				default:
					if (etype != SerializationType.Type)
					{
						goto IL_3CF;
					}
					realArgType = argType;
					result = this.ReadType(true);
					goto IL_3DA;
				}
			}
			else if (etype != SerializationType.TaggedObject)
			{
				if (etype != SerializationType.Enum)
				{
					goto IL_3CF;
				}
				realArgType = this.ReadType(false);
				result = this.ReadEnumValue(CustomAttributeReader.GetEnumUnderlyingType(realArgType));
				goto IL_3DA;
			}
			realArgType = this.ReadFieldOrPropType();
			SZArraySig szarraySig = realArgType as SZArraySig;
			if (szarraySig != null)
			{
				result = this.ReadArrayArgument(szarraySig);
				goto IL_3DA;
			}
			TypeSig typeSig;
			result = this.ReadValue((SerializationType)realArgType.ElementType, realArgType, out typeSig);
			goto IL_3DA;
			IL_3CF:
			throw new CABlobParserException("Invalid element type");
			IL_3DA:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0000DB94 File Offset: 0x0000BD94
		private object ReadEnumValue(TypeSig underlyingType)
		{
			if (underlyingType == null)
			{
				this.verifyReadAllBytes = true;
				return this.reader.ReadInt32();
			}
			if (underlyingType.ElementType < ElementType.Boolean || underlyingType.ElementType > ElementType.U8)
			{
				throw new CABlobParserException("Invalid enum underlying type");
			}
			TypeSig typeSig;
			return this.ReadValue((SerializationType)underlyingType.ElementType, underlyingType, out typeSig);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0000DBEC File Offset: 0x0000BDEC
		private TypeSig ReadType(bool canReturnNull)
		{
			UTF8String utf8String = this.ReadUTF8String();
			if (canReturnNull && utf8String == null)
			{
				return null;
			}
			CAAssemblyRefFinder typeNameParserHelper = new CAAssemblyRefFinder(this.module);
			TypeSig typeSig = TypeNameParser.ParseAsTypeSigReflection(this.module, UTF8String.ToSystemStringOrEmpty(utf8String), typeNameParserHelper, this.gpContext);
			if (typeSig == null)
			{
				throw new CABlobParserException("Could not parse type");
			}
			return typeSig;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0000DC3C File Offset: 0x0000BE3C
		private static TypeSig GetEnumUnderlyingType(TypeSig type)
		{
			if (type == null)
			{
				throw new CABlobParserException("null enum type");
			}
			TypeDef typeDef = CustomAttributeReader.GetTypeDef(type);
			if (typeDef == null)
			{
				return null;
			}
			if (!typeDef.IsEnum)
			{
				throw new CABlobParserException("Not an enum");
			}
			return typeDef.GetEnumUnderlyingType().RemoveModifiers();
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0000DC84 File Offset: 0x0000BE84
		private static TypeDef GetTypeDef(TypeSig type)
		{
			TypeDefOrRefSig typeDefOrRefSig = type as TypeDefOrRefSig;
			if (typeDefOrRefSig != null)
			{
				TypeDef typeDef = typeDefOrRefSig.TypeDef;
				if (typeDef != null)
				{
					return typeDef;
				}
				TypeRef typeRef = typeDefOrRefSig.TypeRef;
				if (typeRef != null)
				{
					return typeRef.Resolve();
				}
			}
			return null;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0000DCBC File Offset: 0x0000BEBC
		private CAArgument ReadArrayArgument(SZArraySig arrayType)
		{
			if (!this.recursionCounter.Increment())
			{
				throw new CABlobParserException("Too much recursion");
			}
			CAArgument result = new CAArgument(arrayType);
			int num = this.reader.ReadInt32();
			if (num != -1)
			{
				if (num < 0)
				{
					throw new CABlobParserException("Array is too big");
				}
				List<CAArgument> list = new List<CAArgument>(num);
				result.Value = list;
				for (int i = 0; i < num; i++)
				{
					list.Add(this.ReadFixedArg(this.FixTypeSig(arrayType.Next)));
				}
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0000DD48 File Offset: 0x0000BF48
		private CANamedArgument ReadNamedArgument()
		{
			SerializationType serializationType = (SerializationType)this.reader.ReadByte();
			bool flag;
			if (serializationType != SerializationType.Field)
			{
				if (serializationType != SerializationType.Property)
				{
					throw new CABlobParserException("Named argument is not a field/property");
				}
				flag = false;
			}
			else
			{
				flag = true;
			}
			bool isField = flag;
			TypeSig typeSig = this.ReadFieldOrPropType();
			UTF8String name = this.ReadUTF8String();
			CAArgument argument = this.ReadFixedArg(typeSig);
			return new CANamedArgument(isField, typeSig, name, argument);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
		private TypeSig ReadFieldOrPropType()
		{
			if (!this.recursionCounter.Increment())
			{
				throw new CABlobParserException("Too much recursion");
			}
			SerializationType serializationType = (SerializationType)this.reader.ReadByte();
			TypeSig typeSig;
			if (serializationType <= SerializationType.SZArray)
			{
				switch (serializationType)
				{
				case SerializationType.Boolean:
					typeSig = this.module.CorLibTypes.Boolean;
					goto IL_1FC;
				case SerializationType.Char:
					typeSig = this.module.CorLibTypes.Char;
					goto IL_1FC;
				case SerializationType.I1:
					typeSig = this.module.CorLibTypes.SByte;
					goto IL_1FC;
				case SerializationType.U1:
					typeSig = this.module.CorLibTypes.Byte;
					goto IL_1FC;
				case SerializationType.I2:
					typeSig = this.module.CorLibTypes.Int16;
					goto IL_1FC;
				case SerializationType.U2:
					typeSig = this.module.CorLibTypes.UInt16;
					goto IL_1FC;
				case SerializationType.I4:
					typeSig = this.module.CorLibTypes.Int32;
					goto IL_1FC;
				case SerializationType.U4:
					typeSig = this.module.CorLibTypes.UInt32;
					goto IL_1FC;
				case SerializationType.I8:
					typeSig = this.module.CorLibTypes.Int64;
					goto IL_1FC;
				case SerializationType.U8:
					typeSig = this.module.CorLibTypes.UInt64;
					goto IL_1FC;
				case SerializationType.R4:
					typeSig = this.module.CorLibTypes.Single;
					goto IL_1FC;
				case SerializationType.R8:
					typeSig = this.module.CorLibTypes.Double;
					goto IL_1FC;
				case SerializationType.String:
					typeSig = this.module.CorLibTypes.String;
					goto IL_1FC;
				default:
					if (serializationType == SerializationType.SZArray)
					{
						typeSig = new SZArraySig(this.ReadFieldOrPropType());
						goto IL_1FC;
					}
					break;
				}
			}
			else
			{
				if (serializationType == SerializationType.Type)
				{
					typeSig = new ClassSig(this.module.CorLibTypes.GetTypeRef("System", "Type"));
					goto IL_1FC;
				}
				if (serializationType == SerializationType.TaggedObject)
				{
					typeSig = this.module.CorLibTypes.Object;
					goto IL_1FC;
				}
				if (serializationType == SerializationType.Enum)
				{
					typeSig = this.ReadType(false);
					goto IL_1FC;
				}
			}
			throw new CABlobParserException("Invalid type");
			IL_1FC:
			TypeSig result = typeSig;
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0000DFB8 File Offset: 0x0000C1B8
		private UTF8String ReadUTF8String()
		{
			if (this.reader.ReadByte() == 255)
			{
				return null;
			}
			uint position = this.reader.Position;
			this.reader.Position = position - 1U;
			uint num;
			if (!this.reader.TryReadCompressedUInt32(out num))
			{
				throw new CABlobParserException("Could not read compressed UInt32");
			}
			if (num == 0U)
			{
				return UTF8String.Empty;
			}
			return new UTF8String(this.reader.ReadBytes((int)num));
		}

		// Token: 0x040001E7 RID: 487
		private readonly ModuleDef module;

		// Token: 0x040001E8 RID: 488
		private DataReader reader;

		// Token: 0x040001E9 RID: 489
		private readonly uint caBlobOffset;

		// Token: 0x040001EA RID: 490
		private readonly GenericParamContext gpContext;

		// Token: 0x040001EB RID: 491
		private GenericArguments genericArguments;

		// Token: 0x040001EC RID: 492
		private RecursionCounter recursionCounter;

		// Token: 0x040001ED RID: 493
		private bool verifyReadAllBytes;
	}
}
