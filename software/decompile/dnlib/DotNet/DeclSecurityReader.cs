using System;
using System.Collections.Generic;
using dnlib.IO;

namespace dnlib.DotNet
{
	// Token: 0x02000077 RID: 119
	public struct DeclSecurityReader
	{
		// Token: 0x0600054E RID: 1358 RVA: 0x0000E378 File Offset: 0x0000C578
		public static IList<SecurityAttribute> Read(ModuleDefMD module, uint sig)
		{
			return DeclSecurityReader.Read(module, module.BlobStream.CreateReader(sig), default(GenericParamContext));
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0000E3A0 File Offset: 0x0000C5A0
		public static IList<SecurityAttribute> Read(ModuleDefMD module, uint sig, GenericParamContext gpContext)
		{
			return DeclSecurityReader.Read(module, module.BlobStream.CreateReader(sig), gpContext);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0000E3B8 File Offset: 0x0000C5B8
		public static IList<SecurityAttribute> Read(ModuleDef module, byte[] blob)
		{
			return DeclSecurityReader.Read(module, ByteArrayDataReaderFactory.CreateReader(blob), default(GenericParamContext));
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0000E3DA File Offset: 0x0000C5DA
		public static IList<SecurityAttribute> Read(ModuleDef module, byte[] blob, GenericParamContext gpContext)
		{
			return DeclSecurityReader.Read(module, ByteArrayDataReaderFactory.CreateReader(blob), gpContext);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0000E3EC File Offset: 0x0000C5EC
		public static IList<SecurityAttribute> Read(ModuleDef module, DataReader signature)
		{
			return DeclSecurityReader.Read(module, signature, default(GenericParamContext));
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0000E40C File Offset: 0x0000C60C
		public static IList<SecurityAttribute> Read(ModuleDef module, DataReader signature, GenericParamContext gpContext)
		{
			DeclSecurityReader declSecurityReader = new DeclSecurityReader(module, signature, gpContext);
			return declSecurityReader.Read();
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0000E42A File Offset: 0x0000C62A
		private DeclSecurityReader(ModuleDef module, DataReader reader, GenericParamContext gpContext)
		{
			this.reader = reader;
			this.module = module;
			this.gpContext = gpContext;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0000E444 File Offset: 0x0000C644
		private IList<SecurityAttribute> Read()
		{
			IList<SecurityAttribute> result;
			try
			{
				if (this.reader.Position >= this.reader.Length)
				{
					result = new List<SecurityAttribute>();
				}
				else if (this.reader.ReadByte() == 46)
				{
					result = this.ReadBinaryFormat();
				}
				else
				{
					uint position = this.reader.Position;
					this.reader.Position = position - 1U;
					result = this.ReadXmlFormat();
				}
			}
			catch
			{
				result = new List<SecurityAttribute>();
			}
			return result;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0000E4C4 File Offset: 0x0000C6C4
		private IList<SecurityAttribute> ReadBinaryFormat()
		{
			int num = (int)this.reader.ReadCompressedUInt32();
			List<SecurityAttribute> list = new List<SecurityAttribute>(num);
			for (int i = 0; i < num; i++)
			{
				UTF8String utf = this.ReadUTF8String();
				ITypeDefOrRef attrType = TypeNameParser.ParseReflection(this.module, UTF8String.ToSystemStringOrEmpty(utf), new CAAssemblyRefFinder(this.module), this.gpContext);
				this.reader.ReadCompressedUInt32();
				int numNamedArgs = (int)this.reader.ReadCompressedUInt32();
				List<CANamedArgument> list2 = CustomAttributeReader.ReadNamedArguments(this.module, ref this.reader, numNamedArgs, this.gpContext);
				if (list2 == null)
				{
					throw new ApplicationException("Could not read named arguments");
				}
				list.Add(new SecurityAttribute(attrType, list2));
			}
			return list;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0000E574 File Offset: 0x0000C774
		private IList<SecurityAttribute> ReadXmlFormat()
		{
			string xml = this.reader.ReadUtf16String((int)(this.reader.Length / 2U));
			SecurityAttribute item = SecurityAttribute.CreateFromXml(this.module, xml);
			return new List<SecurityAttribute>
			{
				item
			};
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0000E5B4 File Offset: 0x0000C7B4
		private UTF8String ReadUTF8String()
		{
			uint num = this.reader.ReadCompressedUInt32();
			if (num != 0U)
			{
				return new UTF8String(this.reader.ReadBytes((int)num));
			}
			return UTF8String.Empty;
		}

		// Token: 0x040001F6 RID: 502
		private DataReader reader;

		// Token: 0x040001F7 RID: 503
		private readonly ModuleDef module;

		// Token: 0x040001F8 RID: 504
		private readonly GenericParamContext gpContext;
	}
}
