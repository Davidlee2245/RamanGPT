using System;
using System.Collections.Generic;
using System.Text;
using dnlib.DotNet.MD;
using dnlib.DotNet.Writer;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x02000210 RID: 528
	internal readonly struct ImportScopeBlobWriter
	{
		// Token: 0x06001A4B RID: 6731 RVA: 0x00051E29 File Offset: 0x00050029
		private ImportScopeBlobWriter(IWriterError helper, dnlib.DotNet.Writer.Metadata systemMetadata, BlobHeap blobHeap)
		{
			this.helper = helper;
			this.systemMetadata = systemMetadata;
			this.blobHeap = blobHeap;
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x00051E40 File Offset: 0x00050040
		public static void Write(IWriterError helper, dnlib.DotNet.Writer.Metadata systemMetadata, DataWriter writer, BlobHeap blobHeap, IList<PdbImport> imports)
		{
			ImportScopeBlobWriter importScopeBlobWriter = new ImportScopeBlobWriter(helper, systemMetadata, blobHeap);
			importScopeBlobWriter.Write(writer, imports);
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x00051E64 File Offset: 0x00050064
		private uint WriteUTF8(string s)
		{
			if (s == null)
			{
				this.helper.Error("String is null");
				s = string.Empty;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			return this.blobHeap.Add(bytes);
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x00051EA4 File Offset: 0x000500A4
		private void Write(DataWriter writer, IList<PdbImport> imports)
		{
			int count = imports.Count;
			for (int i = 0; i < count; i++)
			{
				PdbImport pdbImport = imports[i];
				uint value;
				if (!ImportDefinitionKindUtils.ToImportDefinitionKind(pdbImport.Kind, out value))
				{
					this.helper.Error("Unknown import definition kind: " + pdbImport.Kind.ToString());
					return;
				}
				writer.WriteCompressedUInt32(value);
				switch (pdbImport.Kind)
				{
				case PdbImportDefinitionKind.ImportNamespace:
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbImportNamespace)pdbImport).TargetNamespace));
					break;
				case PdbImportDefinitionKind.ImportAssemblyNamespace:
					writer.WriteCompressedUInt32(this.systemMetadata.GetToken(((PdbImportAssemblyNamespace)pdbImport).TargetAssembly).Rid);
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbImportAssemblyNamespace)pdbImport).TargetNamespace));
					break;
				case PdbImportDefinitionKind.ImportType:
					writer.WriteCompressedUInt32(this.GetTypeDefOrRefEncodedToken(((PdbImportType)pdbImport).TargetType));
					break;
				case PdbImportDefinitionKind.ImportXmlNamespace:
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbImportXmlNamespace)pdbImport).Alias));
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbImportXmlNamespace)pdbImport).TargetNamespace));
					break;
				case PdbImportDefinitionKind.ImportAssemblyReferenceAlias:
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbImportAssemblyReferenceAlias)pdbImport).Alias));
					break;
				case PdbImportDefinitionKind.AliasAssemblyReference:
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbAliasAssemblyReference)pdbImport).Alias));
					writer.WriteCompressedUInt32(this.systemMetadata.GetToken(((PdbAliasAssemblyReference)pdbImport).TargetAssembly).Rid);
					break;
				case PdbImportDefinitionKind.AliasNamespace:
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbAliasNamespace)pdbImport).Alias));
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbAliasNamespace)pdbImport).TargetNamespace));
					break;
				case PdbImportDefinitionKind.AliasAssemblyNamespace:
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbAliasAssemblyNamespace)pdbImport).Alias));
					writer.WriteCompressedUInt32(this.systemMetadata.GetToken(((PdbAliasAssemblyNamespace)pdbImport).TargetAssembly).Rid);
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbAliasAssemblyNamespace)pdbImport).TargetNamespace));
					break;
				case PdbImportDefinitionKind.AliasType:
					writer.WriteCompressedUInt32(this.WriteUTF8(((PdbAliasType)pdbImport).Alias));
					writer.WriteCompressedUInt32(this.GetTypeDefOrRefEncodedToken(((PdbAliasType)pdbImport).TargetType));
					break;
				default:
					this.helper.Error("Unknown import definition kind: " + pdbImport.Kind.ToString());
					return;
				}
			}
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x00052138 File Offset: 0x00050338
		private uint GetTypeDefOrRefEncodedToken(ITypeDefOrRef tdr)
		{
			if (tdr == null)
			{
				this.helper.Error("ITypeDefOrRef is null");
				return 0U;
			}
			MDToken token = this.systemMetadata.GetToken(tdr);
			uint result;
			if (CodedToken.TypeDefOrRef.Encode(token, out result))
			{
				return result;
			}
			this.helper.Error(string.Format("Could not encode token 0x{0:X8}", token.Raw));
			return 0U;
		}

		// Token: 0x04000982 RID: 2434
		private readonly IWriterError helper;

		// Token: 0x04000983 RID: 2435
		private readonly dnlib.DotNet.Writer.Metadata systemMetadata;

		// Token: 0x04000984 RID: 2436
		private readonly BlobHeap blobHeap;
	}
}
