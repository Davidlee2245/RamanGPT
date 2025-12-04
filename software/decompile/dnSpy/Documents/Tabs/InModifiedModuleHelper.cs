using System;
using System.Collections.Generic;
using System.Linq;
using dnlib.DotNet;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200057D RID: 1405
	internal static class InModifiedModuleHelper
	{
		// Token: 0x06002C81 RID: 11393 RVA: 0x000B52C0 File Offset: 0x000B34C0
		public static bool IsInModifiedModule(HashSet<IDsDocument> modules, IEnumerable<DocumentTreeNodeData> nodes)
		{
			foreach (DocumentTreeNodeData node in nodes)
			{
				DsDocumentNode modNode = node.GetModuleNode() ?? node.GetAssemblyNode();
				if (modNode == null || modules.Contains(modNode.Document))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000B532C File Offset: 0x000B352C
		public static bool IsInModifiedModule(IDsDocumentService documentService, HashSet<IDsDocument> modules, IEnumerable<object> references)
		{
			HashSet<IAssembly> checkedAsmRefs = new HashSet<IAssembly>(AssemblyNameComparer.CompareAll);
			foreach (object r in references.Distinct<object>())
			{
				IAssembly asmRef = null;
				IType t = r as IType;
				if (t != null)
				{
					asmRef = t.DefinitionAssembly;
				}
				if (asmRef == null && r is IMemberRef)
				{
					ITypeDefOrRef type = ((IMemberRef)r).DeclaringType;
					if (type != null)
					{
						asmRef = type.DefinitionAssembly;
					}
				}
				if (asmRef != null && !checkedAsmRefs.Contains(asmRef))
				{
					checkedAsmRefs.Add(asmRef);
					IDsDocument asm = documentService.FindAssembly(asmRef);
					if (asm != null && modules.Contains(asm))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
