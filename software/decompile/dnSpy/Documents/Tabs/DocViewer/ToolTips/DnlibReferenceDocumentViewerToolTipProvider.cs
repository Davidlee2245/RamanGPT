using System;
using System.Linq;
using System.Text;
using System.Xml;
using dnlib.DotNet;
using dnlib.DotNet.Emit;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Decompiler.XmlDoc;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Text;
using dnSpy.Decompiler.IL;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000641 RID: 1601
	[ExportDocumentViewerToolTipProvider(1.7976931348623157E+308)]
	internal sealed class DnlibReferenceDocumentViewerToolTipProvider : IDocumentViewerToolTipProvider
	{
		// Token: 0x060030C7 RID: 12487 RVA: 0x000C5914 File Offset: 0x000C3B14
		public object Create(IDocumentViewerToolTipProviderContext context, object @ref)
		{
			GenericParam gp = @ref as GenericParam;
			if (gp != null)
			{
				return this.Create(context, gp);
			}
			IMemberRef mr = @ref as IMemberRef;
			if (mr != null)
			{
				return this.Create(context, mr);
			}
			Parameter pd = @ref as Parameter;
			if (pd != null)
			{
				return this.Create(context, new SourceParameter(pd, pd.Name, pd.Type, SourceVariableFlags.None));
			}
			SourceParameter p = @ref as SourceParameter;
			if (p != null)
			{
				return this.Create(context, p);
			}
			SourceLocal i = @ref as SourceLocal;
			if (i != null)
			{
				return this.Create(context, i);
			}
			OpCode opc = @ref as OpCode;
			if (opc != null)
			{
				return this.Create(context, opc);
			}
			NamespaceReference nsr = @ref as NamespaceReference;
			if (nsr == null)
			{
				return null;
			}
			return this.Create(context, nsr);
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x000C59C4 File Offset: 0x000C3BC4
		private string GetDocumentation(XmlDocumentationProvider docProvider, IMemberRef mr)
		{
			StringBuilder sb = new StringBuilder();
			string doc = docProvider.GetDocumentation(XmlDocKeyProvider.GetKey(mr, sb));
			if (doc != null)
			{
				return doc;
			}
			IMethod method = mr as IMethod;
			if (method == null)
			{
				return null;
			}
			string name = method.Name;
			if (name.StartsWith("set_") || name.StartsWith("get_"))
			{
				MethodDef md = DnlibReferenceDocumentViewerToolTipProvider.Resolve(method) as MethodDef;
				if (md == null)
				{
					return null;
				}
				PropertyDef mr2 = md.DeclaringType.Properties.FirstOrDefault((PropertyDef p) => p.GetMethod == md || p.SetMethod == md);
				return docProvider.GetDocumentation(XmlDocKeyProvider.GetKey(mr2, sb));
			}
			else if (name.StartsWith("add_"))
			{
				MethodDef md = DnlibReferenceDocumentViewerToolTipProvider.Resolve(method) as MethodDef;
				if (md == null)
				{
					return null;
				}
				EventDef mr3 = md.DeclaringType.Events.FirstOrDefault((EventDef p) => p.AddMethod == md);
				return docProvider.GetDocumentation(XmlDocKeyProvider.GetKey(mr3, sb));
			}
			else
			{
				if (!name.StartsWith("remove_"))
				{
					return null;
				}
				MethodDef md = DnlibReferenceDocumentViewerToolTipProvider.Resolve(method) as MethodDef;
				if (md == null)
				{
					return null;
				}
				EventDef mr4 = md.DeclaringType.Events.FirstOrDefault((EventDef p) => p.RemoveMethod == md);
				return docProvider.GetDocumentation(XmlDocKeyProvider.GetKey(mr4, sb));
			}
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x000C5B40 File Offset: 0x000C3D40
		private static IMemberRef Resolve(IMemberRef mr)
		{
			if (mr is ITypeDefOrRef)
			{
				return ((ITypeDefOrRef)mr).ResolveTypeDef();
			}
			if (mr is IMethod && ((IMethod)mr).IsMethod)
			{
				return ((IMethod)mr).ResolveMethodDef();
			}
			if (mr is IField)
			{
				return ((IField)mr).ResolveFieldDef();
			}
			return null;
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x000C5B98 File Offset: 0x000C3D98
		private object Create(IDocumentViewerToolTipProviderContext context, GenericParam gp)
		{
			ICodeToolTipProvider provider = context.Create();
			provider.SetImage(gp);
			context.Decompiler.WriteToolTip(provider.Output, gp, null);
			provider.CreateNewOutput();
			try
			{
				XmlDocumentationProvider docProvider = XmlDocLoader.LoadDocumentation(gp.Module);
				if (docProvider != null && !provider.Output.WriteXmlDocGeneric(this.GetDocumentation(docProvider, gp.Owner), gp.Name) && gp.Owner is TypeDef)
				{
					TypeDef owner = ((TypeDef)gp.Owner).DeclaringType;
					while (owner != null && !provider.Output.WriteXmlDocGeneric(this.GetDocumentation(docProvider, owner), gp.Name))
					{
						owner = owner.DeclaringType;
					}
				}
			}
			catch (XmlException)
			{
			}
			return provider.Create();
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x000C5C68 File Offset: 0x000C3E68
		private object Create(IDocumentViewerToolTipProviderContext context, NamespaceReference nsRef)
		{
			ICodeToolTipProvider provider = context.Create();
			provider.SetImage(nsRef);
			context.Decompiler.WriteNamespaceToolTip(provider.Output, nsRef.Namespace);
			return provider.Create();
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x000C5CA0 File Offset: 0x000C3EA0
		private object Create(IDocumentViewerToolTipProviderContext context, IMemberRef @ref)
		{
			ICodeToolTipProvider provider = context.Create();
			IMemberRef resolvedRef = DnlibReferenceDocumentViewerToolTipProvider.Resolve(@ref) ?? @ref;
			provider.SetImage(resolvedRef);
			context.Decompiler.WriteToolTip(provider.Output, @ref, null);
			provider.CreateNewOutput();
			try
			{
				if (resolvedRef is IMemberDef)
				{
					XmlDocumentationProvider docProvider = XmlDocLoader.LoadDocumentation(resolvedRef.Module);
					if (docProvider != null)
					{
						provider.Output.WriteXmlDoc(this.GetDocumentation(docProvider, resolvedRef));
					}
				}
			}
			catch (XmlException)
			{
			}
			return provider.Create();
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x000C5D28 File Offset: 0x000C3F28
		private object Create(IDocumentViewerToolTipProviderContext context, SourceLocal local)
		{
			ICodeToolTipProvider provider = context.Create();
			provider.SetImage(local);
			context.Decompiler.WriteToolTip(provider.Output, local);
			return provider.Create();
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x000C5D5C File Offset: 0x000C3F5C
		private object Create(IDocumentViewerToolTipProviderContext context, SourceParameter parameter)
		{
			ICodeToolTipProvider provider = context.Create();
			provider.SetImage(parameter);
			context.Decompiler.WriteToolTip(provider.Output, parameter);
			provider.CreateNewOutput();
			MethodDef method = parameter.Parameter.Method;
			try
			{
				XmlDocumentationProvider docProvider = XmlDocLoader.LoadDocumentation(method.Module);
				if (docProvider != null && !provider.Output.WriteXmlDocParameter(this.GetDocumentation(docProvider, method), parameter.Name))
				{
					TypeDef owner = method.DeclaringType;
					while (owner != null && !provider.Output.WriteXmlDocParameter(this.GetDocumentation(docProvider, owner), parameter.Name))
					{
						owner = owner.DeclaringType;
					}
				}
			}
			catch (XmlException)
			{
			}
			return provider.Create();
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x000C5E10 File Offset: 0x000C4010
		private object Create(IDocumentViewerToolTipProviderContext context, OpCode opCode)
		{
			ICodeToolTipProvider provider = context.Create();
			string s = ILLanguageHelper.GetOpCodeDocumentation(opCode);
			string opCodeHex = (opCode.Size > 1) ? string.Format("0x{0:X4}", opCode.Value) : string.Format("0x{0:X2}", opCode.Value);
			provider.Output.Write(BoxedTextColor.OpCode, opCode.Name);
			provider.Output.WriteSpace<ICodeToolTipWriter>();
			provider.Output.Write(BoxedTextColor.Punctuation, "(");
			provider.Output.Write(BoxedTextColor.Number, opCodeHex);
			provider.Output.Write(BoxedTextColor.Punctuation, ")");
			if (s != null)
			{
				provider.Output.Write(BoxedTextColor.Text, " - ");
				provider.Output.Write(BoxedTextColor.Text, s);
			}
			return provider.Create();
		}
	}
}
