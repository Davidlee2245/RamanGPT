using System;
using System.Collections.Generic;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x0200020F RID: 527
	internal readonly struct ImportScopeBlobReader
	{
		// Token: 0x06001A46 RID: 6726 RVA: 0x00051BC3 File Offset: 0x0004FDC3
		public ImportScopeBlobReader(ModuleDef module, BlobStream blobStream)
		{
			this.module = module;
			this.blobStream = blobStream;
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x00051BD4 File Offset: 0x0004FDD4
		public void Read(uint imports, IList<PdbImport> result)
		{
			if (imports == 0U)
			{
				return;
			}
			DataReader dataReader;
			if (!this.blobStream.TryCreateReader(imports, out dataReader))
			{
				return;
			}
			while (dataReader.Position < dataReader.Length)
			{
				PdbImport pdbImport;
				switch (ImportDefinitionKindUtils.ToPdbImportDefinitionKind(dataReader.ReadCompressedUInt32()))
				{
				case (PdbImportDefinitionKind)(-1):
					pdbImport = null;
					break;
				case PdbImportDefinitionKind.ImportNamespace:
				{
					string targetNamespace = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					pdbImport = new PdbImportNamespace(targetNamespace);
					break;
				}
				case PdbImportDefinitionKind.ImportAssemblyNamespace:
				{
					AssemblyRef targetAssembly = this.TryReadAssemblyRef(dataReader.ReadCompressedUInt32());
					string targetNamespace = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					pdbImport = new PdbImportAssemblyNamespace(targetAssembly, targetNamespace);
					break;
				}
				case PdbImportDefinitionKind.ImportType:
				{
					ITypeDefOrRef targetType = this.TryReadType(dataReader.ReadCompressedUInt32());
					pdbImport = new PdbImportType(targetType);
					break;
				}
				case PdbImportDefinitionKind.ImportXmlNamespace:
				{
					string alias = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					string targetNamespace = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					pdbImport = new PdbImportXmlNamespace(alias, targetNamespace);
					break;
				}
				case PdbImportDefinitionKind.ImportAssemblyReferenceAlias:
					pdbImport = new PdbImportAssemblyReferenceAlias(this.ReadUTF8(dataReader.ReadCompressedUInt32()));
					break;
				case PdbImportDefinitionKind.AliasAssemblyReference:
				{
					string alias2 = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					AssemblyRef targetAssembly = this.TryReadAssemblyRef(dataReader.ReadCompressedUInt32());
					pdbImport = new PdbAliasAssemblyReference(alias2, targetAssembly);
					break;
				}
				case PdbImportDefinitionKind.AliasNamespace:
				{
					string alias3 = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					string targetNamespace = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					pdbImport = new PdbAliasNamespace(alias3, targetNamespace);
					break;
				}
				case PdbImportDefinitionKind.AliasAssemblyNamespace:
				{
					string alias4 = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					AssemblyRef targetAssembly = this.TryReadAssemblyRef(dataReader.ReadCompressedUInt32());
					string targetNamespace = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					pdbImport = new PdbAliasAssemblyNamespace(alias4, targetAssembly, targetNamespace);
					break;
				}
				case PdbImportDefinitionKind.AliasType:
				{
					string alias5 = this.ReadUTF8(dataReader.ReadCompressedUInt32());
					ITypeDefOrRef targetType = this.TryReadType(dataReader.ReadCompressedUInt32());
					pdbImport = new PdbAliasType(alias5, targetType);
					break;
				}
				default:
					pdbImport = null;
					break;
				}
				if (pdbImport != null)
				{
					result.Add(pdbImport);
				}
			}
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00051DB0 File Offset: 0x0004FFB0
		private ITypeDefOrRef TryReadType(uint codedToken)
		{
			uint token;
			if (!CodedToken.TypeDefOrRef.Decode(codedToken, out token))
			{
				return null;
			}
			return this.module.ResolveToken(token) as ITypeDefOrRef;
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x00051DDF File Offset: 0x0004FFDF
		private AssemblyRef TryReadAssemblyRef(uint rid)
		{
			return this.module.ResolveToken(587202560U + rid) as AssemblyRef;
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x00051DF8 File Offset: 0x0004FFF8
		private string ReadUTF8(uint offset)
		{
			DataReader dataReader;
			if (!this.blobStream.TryCreateReader(offset, out dataReader))
			{
				return string.Empty;
			}
			return dataReader.ReadUtf8String((int)dataReader.BytesLeft);
		}

		// Token: 0x04000980 RID: 2432
		private readonly ModuleDef module;

		// Token: 0x04000981 RID: 2433
		private readonly BlobStream blobStream;
	}
}
