using System;
using System.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200017F RID: 383
	public readonly struct MarshalBlobWriter : IDisposable, IFullNameFactoryHelper
	{
		// Token: 0x06001438 RID: 5176 RVA: 0x0003715F File Offset: 0x0003535F
		public static byte[] Write(ModuleDef module, MarshalType marshalType, IWriterError helper)
		{
			return MarshalBlobWriter.Write(module, marshalType, helper, false);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x0003716C File Offset: 0x0003536C
		public static byte[] Write(ModuleDef module, MarshalType marshalType, IWriterError helper, bool optimizeCustomAttributeSerializedTypeNames)
		{
			byte[] result;
			using (MarshalBlobWriter marshalBlobWriter = new MarshalBlobWriter(module, helper, optimizeCustomAttributeSerializedTypeNames))
			{
				result = marshalBlobWriter.Write(marshalType);
			}
			return result;
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x000371B0 File Offset: 0x000353B0
		private MarshalBlobWriter(ModuleDef module, IWriterError helper, bool optimizeCustomAttributeSerializedTypeNames)
		{
			this.module = module;
			this.outStream = new MemoryStream();
			this.writer = new DataWriter(this.outStream);
			this.helper = helper;
			this.optimizeCustomAttributeSerializedTypeNames = optimizeCustomAttributeSerializedTypeNames;
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x000371E4 File Offset: 0x000353E4
		private byte[] Write(MarshalType marshalType)
		{
			if (marshalType == null)
			{
				return null;
			}
			NativeType nativeType = marshalType.NativeType;
			if (nativeType != (NativeType)4294967295U)
			{
				if (nativeType > (NativeType)255U)
				{
					this.helper.Error("Invalid MarshalType.NativeType");
				}
				this.writer.WriteByte((byte)nativeType);
			}
			bool flag = true;
			if (nativeType <= NativeType.Array)
			{
				switch (nativeType)
				{
				case NativeType.FixedSysString:
				{
					FixedSysStringMarshalType fixedSysStringMarshalType = (FixedSysStringMarshalType)marshalType;
					if (fixedSysStringMarshalType.IsSizeValid)
					{
						this.WriteCompressedUInt32((uint)fixedSysStringMarshalType.Size);
					}
					break;
				}
				case NativeType.ObjectRef:
				case NativeType.Struct:
					break;
				case NativeType.IUnknown:
				case NativeType.IDispatch:
				case NativeType.IntF:
				{
					InterfaceMarshalType interfaceMarshalType = (InterfaceMarshalType)marshalType;
					if (interfaceMarshalType.IsIidParamIndexValid)
					{
						this.WriteCompressedUInt32((uint)interfaceMarshalType.IidParamIndex);
					}
					break;
				}
				case NativeType.SafeArray:
				{
					SafeArrayMarshalType safeArrayMarshalType = (SafeArrayMarshalType)marshalType;
					if (this.UpdateCanWrite(safeArrayMarshalType.IsVariantTypeValid, "VariantType", ref flag))
					{
						this.WriteCompressedUInt32((uint)safeArrayMarshalType.VariantType);
					}
					if (this.UpdateCanWrite(safeArrayMarshalType.IsUserDefinedSubTypeValid, "UserDefinedSubType", ref flag))
					{
						this.Write(safeArrayMarshalType.UserDefinedSubType.AssemblyQualifiedName);
					}
					break;
				}
				case NativeType.FixedArray:
				{
					FixedArrayMarshalType fixedArrayMarshalType = (FixedArrayMarshalType)marshalType;
					if (this.UpdateCanWrite(fixedArrayMarshalType.IsSizeValid, "Size", ref flag))
					{
						this.WriteCompressedUInt32((uint)fixedArrayMarshalType.Size);
					}
					if (this.UpdateCanWrite(fixedArrayMarshalType.IsElementTypeValid, "ElementType", ref flag))
					{
						this.WriteCompressedUInt32((uint)fixedArrayMarshalType.ElementType);
					}
					break;
				}
				default:
					if (nativeType == NativeType.Array)
					{
						ArrayMarshalType arrayMarshalType = (ArrayMarshalType)marshalType;
						if (this.UpdateCanWrite(arrayMarshalType.IsElementTypeValid, "ElementType", ref flag))
						{
							this.WriteCompressedUInt32((uint)arrayMarshalType.ElementType);
						}
						if (this.UpdateCanWrite(arrayMarshalType.IsParamNumberValid, "ParamNumber", ref flag))
						{
							this.WriteCompressedUInt32((uint)arrayMarshalType.ParamNumber);
						}
						if (this.UpdateCanWrite(arrayMarshalType.IsSizeValid, "Size", ref flag))
						{
							this.WriteCompressedUInt32((uint)arrayMarshalType.Size);
						}
						if (this.UpdateCanWrite(arrayMarshalType.IsFlagsValid, "Flags", ref flag))
						{
							this.WriteCompressedUInt32((uint)arrayMarshalType.Flags);
						}
					}
					break;
				}
			}
			else if (nativeType != NativeType.CustomMarshaler)
			{
				if (nativeType == (NativeType)4294967295U)
				{
					byte[] data = ((RawMarshalType)marshalType).Data;
					if (data != null)
					{
						this.writer.WriteBytes(data);
					}
				}
			}
			else
			{
				CustomMarshalType customMarshalType = (CustomMarshalType)marshalType;
				this.Write(customMarshalType.Guid);
				this.Write(customMarshalType.NativeTypeName);
				ITypeDefOrRef customMarshaler = customMarshalType.CustomMarshaler;
				string s = (customMarshaler == null) ? string.Empty : FullNameFactory.AssemblyQualifiedName(customMarshaler, this, null);
				this.Write(s);
				this.Write(customMarshalType.Cookie);
			}
			return this.outStream.ToArray();
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x000374A0 File Offset: 0x000356A0
		private bool UpdateCanWrite(bool isValid, string field, ref bool canWriteMore)
		{
			if (!canWriteMore)
			{
				if (isValid)
				{
					this.helper.Error("MarshalType field " + field + " is valid even though a previous field was invalid");
				}
				return canWriteMore;
			}
			if (!isValid)
			{
				canWriteMore = false;
			}
			return canWriteMore;
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x000374CF File Offset: 0x000356CF
		private uint WriteCompressedUInt32(uint value)
		{
			return this.writer.WriteCompressedUInt32(this.helper, value);
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000374E3 File Offset: 0x000356E3
		private void Write(UTF8String s)
		{
			this.writer.Write(this.helper, s);
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x000374F7 File Offset: 0x000356F7
		public void Dispose()
		{
			MemoryStream memoryStream = this.outStream;
			if (memoryStream == null)
			{
				return;
			}
			memoryStream.Dispose();
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00037509 File Offset: 0x00035709
		bool IFullNameFactoryHelper.MustUseAssemblyName(IType type)
		{
			return FullNameFactory.MustUseAssemblyName(this.module, type, this.optimizeCustomAttributeSerializedTypeNames);
		}

		// Token: 0x0400064E RID: 1614
		private readonly ModuleDef module;

		// Token: 0x0400064F RID: 1615
		private readonly MemoryStream outStream;

		// Token: 0x04000650 RID: 1616
		private readonly DataWriter writer;

		// Token: 0x04000651 RID: 1617
		private readonly IWriterError helper;

		// Token: 0x04000652 RID: 1618
		private readonly bool optimizeCustomAttributeSerializedTypeNames;
	}
}
