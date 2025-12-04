using System;
using System.ComponentModel.Composition;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000404 RID: 1028
	[Export(typeof(HexReferenceConverter))]
	internal sealed class HexReferenceConverterImpl : HexReferenceConverter
	{
		// Token: 0x0600227C RID: 8828 RVA: 0x0008DB86 File Offset: 0x0008BD86
		[ImportingConstructor]
		private HexReferenceConverterImpl(BufferToDocumentNodeService bufferToDocumentNodeService)
		{
			this.bufferToDocumentNodeService = bufferToDocumentNodeService;
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x0008DB98 File Offset: 0x0008BD98
		public override object Convert(HexView hexView, object reference)
		{
			HexMethodReference methodRef = reference as HexMethodReference;
			if (methodRef != null)
			{
				return this.ConvertMethodReference(methodRef);
			}
			return reference;
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x0008DBB8 File Offset: 0x0008BDB8
		private MethodStatementReference ConvertMethodReference(HexMethodReference methodRef)
		{
			DsDocumentNode docNode = this.bufferToDocumentNodeService.Find(methodRef.File);
			if (docNode == null)
			{
				return null;
			}
			ModuleDef module = docNode.Document.ModuleDef;
			if (module == null)
			{
				return null;
			}
			MethodDef method = module.ResolveToken(methodRef.Token) as MethodDef;
			if (method == null)
			{
				return null;
			}
			return new MethodStatementReference(method, methodRef.Offset);
		}

		// Token: 0x04000D62 RID: 3426
		private readonly BufferToDocumentNodeService bufferToDocumentNodeService;
	}
}
