using System;
using System.ComponentModel.Composition;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Decompiler.Utils;
using dnSpy.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005E0 RID: 1504
	[ExportReferenceDocumentTabContentProvider(Order = 10000.0)]
	internal sealed class TreeNodeReferenceDocumentTabContentProvider : IReferenceDocumentTabContentProvider
	{
		// Token: 0x06002E99 RID: 11929 RVA: 0x000BC972 File Offset: 0x000BAB72
		[ImportingConstructor]
		private TreeNodeReferenceDocumentTabContentProvider(DecompileDocumentTabContentFactory decompileDocumentTabContentFactory, IDocumentTabServiceSettings documentTabServiceSettings)
		{
			this.decompileDocumentTabContentFactory = decompileDocumentTabContentFactory;
			this.documentTabServiceSettings = documentTabServiceSettings;
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x000BC988 File Offset: 0x000BAB88
		private static object ResolveMemberDef(object @ref)
		{
			MethodStatementReference stmtRef = @ref as MethodStatementReference;
			if (stmtRef != null)
			{
				return stmtRef.Method;
			}
			if (@ref is ParamDef)
			{
				return @ref;
			}
			if (@ref is ITypeDefOrRef)
			{
				return ((ITypeDefOrRef)@ref).ResolveTypeDef();
			}
			if (@ref is IMethod && ((IMethod)@ref).MethodSig != null)
			{
				IMethod i = (IMethod)@ref;
				if (i is MethodSpec)
				{
					i = ((MethodSpec)i).Method;
				}
				if (i is MemberRef)
				{
					return ((MemberRef)i).ResolveMethod();
				}
				return i as MethodDef;
			}
			else
			{
				IField f = @ref as IField;
				if (f != null)
				{
					if (f is MemberRef)
					{
						return ((MemberRef)f).ResolveField();
					}
					return f as FieldDef;
				}
				else
				{
					if (@ref is PropertyDef)
					{
						return (PropertyDef)@ref;
					}
					if (@ref is EventDef)
					{
						return (EventDef)@ref;
					}
					return null;
				}
			}
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x000BCA54 File Offset: 0x000BAC54
		private object GetReference(object @ref)
		{
			object ref2 = TreeNodeReferenceDocumentTabContentProvider.ResolveMemberDef(@ref);
			IMemberDef memberDef;
			if ((memberDef = (ref2 as IMemberDef)) == null)
			{
				ParamDef paramDef = ref2 as ParamDef;
				memberDef = ((paramDef != null) ? paramDef.DeclaringMethod : null);
			}
			IMemberDef def = memberDef;
			if (!this.documentTabServiceSettings.DecompileFullType || ref2 == null || def == null)
			{
				return ref2 ?? @ref;
			}
			int i = 0;
			while (i < 100 && def.DeclaringType != null)
			{
				def = def.DeclaringType;
				i++;
			}
			return def;
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x000BCABC File Offset: 0x000BACBC
		public DocumentTabReferenceResult Create(IDocumentTabService documentTabService, DocumentTabContent sourceContent, object @ref)
		{
			TextReference textRef = @ref as TextReference;
			if (textRef == null)
			{
				return this.CreateMemberRefResult(documentTabService, @ref);
			}
			if (textRef.Reference is IAssembly || textRef.Reference is ModuleDef || textRef.Reference is ModuleRef || textRef.Reference is NamespaceReference)
			{
				return null;
			}
			DocumentTabReferenceResult result = this.CreateMemberRefResult(documentTabService, textRef.Reference);
			if (result != null)
			{
				return result;
			}
			return this.CreateLocalRefResult(sourceContent, textRef);
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x000BCB30 File Offset: 0x000BAD30
		private DocumentTabReferenceResult CreateLocalRefResult(DocumentTabContent sourceContent, TextReference textRef)
		{
			if (sourceContent == null)
			{
				return null;
			}
			if (!sourceContent.CanClone)
			{
				return null;
			}
			DocumentTabContent content = sourceContent.Clone();
			return new DocumentTabReferenceResult(content, null, delegate(ShowTabContentEventArgs a)
			{
				if (a.Success && !a.HasMovedCaret)
				{
					this.GoToReference(content, textRef, false);
					a.HasMovedCaret = true;
				}
			});
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x000BCB84 File Offset: 0x000BAD84
		private DocumentTabReferenceResult CreateMemberRefResult(IDocumentTabService documentTabService, object @ref)
		{
			object resolvedRef = TreeNodeReferenceDocumentTabContentProvider.ResolveMemberDef(@ref);
			if (!TreeNodeReferenceDocumentTabContentProvider.IsSupportedReference(resolvedRef))
			{
				return null;
			}
			MethodDef method = resolvedRef as MethodDef;
			MethodDef kickoffMethod;
			if (method != null && StateMachineHelpers.TryGetKickoffMethod(method, out kickoffMethod))
			{
				@ref = kickoffMethod;
				resolvedRef = kickoffMethod;
			}
			object newRef = this.GetReference(@ref);
			DocumentTreeNodeData node = documentTabService.DocumentTreeView.FindNode(newRef);
			if (node == null)
			{
				IMemberDef memberDef;
				if ((memberDef = (@ref as IMemberDef)) == null)
				{
					ParamDef paramDef = @ref as ParamDef;
					memberDef = ((paramDef != null) ? paramDef.DeclaringMethod : null);
				}
				IMemberDef def = memberDef;
				if (def != null)
				{
					DsDocument document = null;
					ModuleDef mod = def.Module;
					if (mod != null && mod.Assembly != null)
					{
						document = DsDotNetDocument.CreateAssembly(DsDocumentInfo.CreateDocument(mod.Location), mod, false);
					}
					else if (mod != null)
					{
						document = DsDotNetDocument.CreateModule(DsDocumentInfo.CreateDocument(mod.Location), mod, false);
					}
					if (document != null && documentTabService.DocumentTreeView.DocumentService.GetOrAdd(document) != document)
					{
						documentTabService.DocumentTreeView.DocumentService.ForceAdd(document, true, null);
					}
				}
				return null;
			}
			DecompileDocumentTabContent content = this.decompileDocumentTabContentFactory.Create(new DocumentTreeNodeData[]
			{
				node
			});
			MethodStatementReference statementRef = @ref as MethodStatementReference;
			if (statementRef != null && statementRef.Offset != null)
			{
				return new DocumentTabReferenceResult(content, null, delegate(ShowTabContentEventArgs a)
				{
					if (a.Success && !a.HasMovedCaret)
					{
						this.GoToReference(content, resolvedRef, statementRef.Method, statementRef.Offset.Value, content.WasNewContent);
						a.HasMovedCaret = true;
					}
				});
			}
			return new DocumentTabReferenceResult(content, null, delegate(ShowTabContentEventArgs a)
			{
				if (a.Success && !a.HasMovedCaret)
				{
					this.GoToReference(content, resolvedRef, content.WasNewContent);
					a.HasMovedCaret = true;
				}
			});
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x000BCD0E File Offset: 0x000BAF0E
		private static bool IsSupportedReference(object @ref)
		{
			return @ref is TextReference || @ref is IMemberDef || @ref is ParamDef;
		}

		// Token: 0x06002EA0 RID: 11936 RVA: 0x000BCD2C File Offset: 0x000BAF2C
		private void GoToReference(DocumentTabContent content, object @ref, bool center)
		{
			IDocumentTab documentTab = content.DocumentTab;
			IDocumentViewer uiCtx = ((documentTab != null) ? documentTab.UIContext : null) as IDocumentViewer;
			if (uiCtx == null)
			{
				return;
			}
			MoveCaretOptions options = MoveCaretOptions.Select | MoveCaretOptions.Focus;
			if (center)
			{
				options |= MoveCaretOptions.Center;
			}
			uiCtx.MoveCaretToReference(@ref, options);
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x000BCD66 File Offset: 0x000BAF66
		private void GoToReference(DocumentTabContent content, object @ref, MethodDef method, uint ilOffset, bool center)
		{
			if (!this.GoToReferenceCore(content, method, ilOffset, center))
			{
				this.GoToReference(content, @ref, center);
			}
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x000BCD80 File Offset: 0x000BAF80
		private bool GoToReferenceCore(DocumentTabContent content, MethodDef method, uint ilOffset, bool center)
		{
			IDocumentTab documentTab = content.DocumentTab;
			IDocumentViewer uiCtx = ((documentTab != null) ? documentTab.UIContext : null) as IDocumentViewer;
			if (uiCtx == null)
			{
				return false;
			}
			IMethodDebugService methodDebugService = uiCtx.GetMethodDebugService();
			if (methodDebugService == null)
			{
				return false;
			}
			MethodDebugInfo info = methodDebugService.TryGetMethodDebugInfo(method);
			if (info == null)
			{
				return false;
			}
			SourceStatement? sourceStatement = info.GetSourceStatementByCodeOffset(ilOffset);
			if (sourceStatement == null)
			{
				return false;
			}
			MoveCaretOptions options = MoveCaretOptions.Select | MoveCaretOptions.Focus;
			if (center)
			{
				options |= MoveCaretOptions.Center;
			}
			uiCtx.MoveCaretToPosition(sourceStatement.Value.TextSpan.Start, options);
			return true;
		}

		// Token: 0x040011DA RID: 4570
		private readonly DecompileDocumentTabContentFactory decompileDocumentTabContentFactory;

		// Token: 0x040011DB RID: 4571
		private readonly IDocumentTabServiceSettings documentTabServiceSettings;
	}
}
