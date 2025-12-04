using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000170 RID: 368
	public readonly struct DeclSecurityWriter : ICustomAttributeWriterHelper, IWriterError, IFullNameFactoryHelper
	{
		// Token: 0x060013BF RID: 5055 RVA: 0x000357A2 File Offset: 0x000339A2
		public static byte[] Write(ModuleDef module, IList<SecurityAttribute> secAttrs, IWriterError helper)
		{
			return DeclSecurityWriter.Write(module, secAttrs, helper, false);
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x000357B0 File Offset: 0x000339B0
		public static byte[] Write(ModuleDef module, IList<SecurityAttribute> secAttrs, IWriterError helper, bool optimizeCustomAttributeSerializedTypeNames)
		{
			return new DeclSecurityWriter(module, helper, optimizeCustomAttributeSerializedTypeNames, null).Write(secAttrs);
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x000357D0 File Offset: 0x000339D0
		internal static byte[] Write(ModuleDef module, IList<SecurityAttribute> secAttrs, IWriterError helper, bool optimizeCustomAttributeSerializedTypeNames, DataWriterContext context)
		{
			return new DeclSecurityWriter(module, helper, optimizeCustomAttributeSerializedTypeNames, context).Write(secAttrs);
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x000357F0 File Offset: 0x000339F0
		private DeclSecurityWriter(ModuleDef module, IWriterError helper, bool optimizeCustomAttributeSerializedTypeNames, DataWriterContext context)
		{
			this.module = module;
			this.helper = helper;
			this.context = context;
			this.optimizeCustomAttributeSerializedTypeNames = optimizeCustomAttributeSerializedTypeNames;
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x00035810 File Offset: 0x00033A10
		private byte[] Write(IList<SecurityAttribute> secAttrs)
		{
			if (secAttrs == null)
			{
				secAttrs = Array2.Empty<SecurityAttribute>();
			}
			string net1xXmlStringInternal = DeclSecurity.GetNet1xXmlStringInternal(secAttrs);
			if (net1xXmlStringInternal != null)
			{
				return this.WriteFormat1(net1xXmlStringInternal);
			}
			return this.WriteFormat2(secAttrs);
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x00035840 File Offset: 0x00033A40
		private byte[] WriteFormat1(string xml)
		{
			return Encoding.Unicode.GetBytes(xml);
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00035850 File Offset: 0x00033A50
		private byte[] WriteFormat2(IList<SecurityAttribute> secAttrs)
		{
			MemoryStream memoryStream = new MemoryStream();
			DataWriter dataWriter = new DataWriter(memoryStream);
			dataWriter.WriteByte(46);
			this.WriteCompressedUInt32(dataWriter, (uint)secAttrs.Count);
			int count = secAttrs.Count;
			for (int i = 0; i < count; i++)
			{
				SecurityAttribute securityAttribute = secAttrs[i];
				if (securityAttribute == null)
				{
					this.helper.Error("SecurityAttribute is null");
					this.Write(dataWriter, UTF8String.Empty);
					this.WriteCompressedUInt32(dataWriter, 1U);
					this.WriteCompressedUInt32(dataWriter, 0U);
				}
				else
				{
					ITypeDefOrRef attributeType = securityAttribute.AttributeType;
					string s;
					if (attributeType == null)
					{
						this.helper.Error("SecurityAttribute attribute type is null");
						s = string.Empty;
					}
					else
					{
						s = attributeType.AssemblyQualifiedName;
					}
					this.Write(dataWriter, s);
					byte[] array = (this.context == null) ? CustomAttributeWriter.Write(this, securityAttribute.NamedArguments) : CustomAttributeWriter.Write(this, securityAttribute.NamedArguments, this.context);
					if (array.Length > 536870911)
					{
						this.helper.Error("Named arguments blob size doesn't fit in 29 bits");
						array = Array2.Empty<byte>();
					}
					this.WriteCompressedUInt32(dataWriter, (uint)array.Length);
					dataWriter.WriteBytes(array);
				}
			}
			return memoryStream.ToArray();
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00035992 File Offset: 0x00033B92
		private uint WriteCompressedUInt32(DataWriter writer, uint value)
		{
			return writer.WriteCompressedUInt32(this.helper, value);
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x000359A1 File Offset: 0x00033BA1
		private void Write(DataWriter writer, UTF8String s)
		{
			writer.Write(this.helper, s);
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x000359B0 File Offset: 0x00033BB0
		void IWriterError.Error(string message)
		{
			this.helper.Error(message);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x000359BE File Offset: 0x00033BBE
		bool IFullNameFactoryHelper.MustUseAssemblyName(IType type)
		{
			return FullNameFactory.MustUseAssemblyName(this.module, type, this.optimizeCustomAttributeSerializedTypeNames);
		}

		// Token: 0x04000610 RID: 1552
		private readonly ModuleDef module;

		// Token: 0x04000611 RID: 1553
		private readonly IWriterError helper;

		// Token: 0x04000612 RID: 1554
		private readonly DataWriterContext context;

		// Token: 0x04000613 RID: 1555
		private readonly bool optimizeCustomAttributeSerializedTypeNames;
	}
}
