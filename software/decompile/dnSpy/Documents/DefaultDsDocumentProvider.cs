using System;
using System.ComponentModel.Composition;
using dnlib.DotNet;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents
{
	// Token: 0x02000500 RID: 1280
	[Export(typeof(IDsDocumentProvider))]
	internal sealed class DefaultDsDocumentProvider : IDsDocumentProvider
	{
		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x0600295F RID: 10591 RVA: 0x000AB950 File Offset: 0x000A9B50
		public double Order
		{
			get
			{
				return double.MaxValue;
			}
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x000AB95C File Offset: 0x000A9B5C
		public IDsDocument Create(IDsDocumentService documentService, DsDocumentInfo documentInfo)
		{
			if (documentInfo.Type == DocumentConstants.DOCUMENTTYPE_INMEMORY)
			{
				Func<ValueTuple<byte[], bool>> getFileData = documentInfo.Data as Func<ValueTuple<byte[], bool>>;
				if (getFileData != null)
				{
					ValueTuple<byte[], bool> info = getFileData();
					if (info.Item1 != null)
					{
						return documentService.CreateDocument(documentInfo, info.Item1, documentInfo.Name, info.Item2, false);
					}
				}
				return null;
			}
			string filename = DefaultDsDocumentProvider.GetFilename(documentInfo);
			if (filename != null)
			{
				return documentService.CreateDocument(documentInfo, filename, false);
			}
			return null;
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x000AB9D0 File Offset: 0x000A9BD0
		public IDsDocumentNameKey CreateKey(IDsDocumentService documentService, DsDocumentInfo documentInfo)
		{
			string filename = DefaultDsDocumentProvider.GetFilename(documentInfo);
			if (filename != null)
			{
				return new FilenameKey(filename);
			}
			return null;
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x000AB9F0 File Offset: 0x000A9BF0
		private static string GetFilename(DsDocumentInfo documentInfo)
		{
			if (documentInfo.Type == DocumentConstants.DOCUMENTTYPE_FILE)
			{
				return documentInfo.Name;
			}
			if (documentInfo.Type == DocumentConstants.DOCUMENTTYPE_GAC)
			{
				return DefaultDsDocumentProvider.GetGacFilename(documentInfo.Name);
			}
			if (documentInfo.Type == DocumentConstants.DOCUMENTTYPE_REFASM)
			{
				return DefaultDsDocumentProvider.GetRefFileFilename(documentInfo.Name);
			}
			if (documentInfo.Type == DocumentConstants.DOCUMENTTYPE_INMEMORY && !string.IsNullOrEmpty(documentInfo.Name))
			{
				return documentInfo.Name;
			}
			return null;
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x000ABA82 File Offset: 0x000A9C82
		private static string GetGacFilename(string asmFullName)
		{
			return GacInfo.FindInGac(new AssemblyNameInfo(asmFullName));
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x000ABA90 File Offset: 0x000A9C90
		private static string GetRefFileFilename(string s)
		{
			int index = s.LastIndexOf(DocumentConstants.REFERENCE_ASSEMBLY_SEPARATOR);
			if (index < 0)
			{
				return null;
			}
			string f = DefaultDsDocumentProvider.GetGacFilename(s.Substring(0, index));
			if (f != null)
			{
				return f;
			}
			return s.Substring(index + DocumentConstants.REFERENCE_ASSEMBLY_SEPARATOR.Length).Trim();
		}
	}
}
