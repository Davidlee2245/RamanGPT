using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using dnlib.DotNet;
using dnlib.PE;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Text;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A0 RID: 1440
	internal readonly struct NodeDecompiler
	{
		// Token: 0x06002D4C RID: 11596 RVA: 0x000B86E5 File Offset: 0x000B68E5
		public NodeDecompiler(Func<Func<object>, object> execInThread, IDecompilerOutput output, IDecompiler decompiler, DecompilationContext decompilationContext, IDecompileNodeContext decompileNodeContext = null)
		{
			this.execInThread = execInThread;
			this.output = output;
			this.decompiler = decompiler;
			this.decompilationContext = decompilationContext;
			this.decompileNodeContext = decompileNodeContext;
			if (this.decompileNodeContext != null)
			{
				this.decompileNodeContext.ContentTypeString = decompiler.ContentTypeString;
			}
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x000B8728 File Offset: 0x000B6928
		public void Decompile(DocumentTreeNodeData node)
		{
			switch (NodeDecompiler.GetNodeType(node))
			{
			default:
				this.DecompileUnknown(node);
				return;
			case NodeType.Assembly:
				this.decompiler.Decompile(((AssemblyDocumentNode)node).Document.AssemblyDef, this.output, this.decompilationContext);
				return;
			case NodeType.Module:
				this.decompiler.Decompile(((ModuleDocumentNode)node).Document.ModuleDef, this.output, this.decompilationContext);
				return;
			case NodeType.Type:
				this.decompiler.Decompile(((TypeNode)node).TypeDef, this.output, this.decompilationContext);
				return;
			case NodeType.Method:
				this.decompiler.Decompile(((MethodNode)node).MethodDef, this.output, this.decompilationContext);
				return;
			case NodeType.Field:
				this.decompiler.Decompile(((FieldNode)node).FieldDef, this.output, this.decompilationContext);
				return;
			case NodeType.Property:
				this.decompiler.Decompile(((PropertyNode)node).PropertyDef, this.output, this.decompilationContext);
				return;
			case NodeType.Event:
				this.decompiler.Decompile(((EventNode)node).EventDef, this.output, this.decompilationContext);
				return;
			case NodeType.AssemblyRef:
				this.Decompile((AssemblyReferenceNode)node);
				return;
			case NodeType.BaseTypeFolder:
				this.Decompile((BaseTypeFolderNode)node);
				return;
			case NodeType.BaseType:
				this.Decompile((BaseTypeNode)node);
				return;
			case NodeType.DerivedType:
				this.Decompile((DerivedTypeNode)node);
				return;
			case NodeType.DerivedTypesFolder:
				this.Decompile((DerivedTypesFolderNode)node);
				return;
			case NodeType.ModuleRef:
				this.Decompile((ModuleReferenceNode)node);
				return;
			case NodeType.Namespace:
				this.Decompile((NamespaceNode)node);
				return;
			case NodeType.PEFile:
				this.Decompile((PEDocumentNode)node);
				return;
			case NodeType.ReferencesFolder:
				this.Decompile((ReferencesFolderNode)node);
				return;
			case NodeType.ResourcesFolder:
				this.Decompile((ResourcesFolderNode)node);
				return;
			case NodeType.Resource:
				this.Decompile((ResourceNode)node);
				return;
			case NodeType.ResourceElement:
				this.Decompile((ResourceElementNode)node);
				return;
			case NodeType.ResourceElementSet:
				this.Decompile((ResourceElementSetNode)node);
				return;
			case NodeType.UnknownFile:
				this.Decompile((UnknownDocumentNode)node);
				return;
			case NodeType.Message:
				this.Decompile((MessageNode)node);
				return;
			}
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x000B8968 File Offset: 0x000B6B68
		private DocumentTreeNodeData[] GetChildren(DocumentTreeNodeData node)
		{
			return (DocumentTreeNodeData[])this.execInThread(delegate
			{
				node.TreeNode.EnsureChildrenLoaded();
				return node.TreeNode.DataChildren.OfType<DocumentTreeNodeData>().ToArray<DocumentTreeNodeData>();
			});
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x000B89A0 File Offset: 0x000B6BA0
		private void DecompileUnknown(DocumentTreeNodeData node)
		{
			IDecompileSelf decompileSelf = node as IDecompileSelf;
			if (decompileSelf != null && this.decompileNodeContext != null && decompileSelf.Decompile(this.decompileNodeContext))
			{
				return;
			}
			this.decompiler.WriteCommentLine(this.output, NameUtilities.CleanName(node.ToString(this.decompiler, DocumentNodeWriteOptions.None)));
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000B89F1 File Offset: 0x000B6BF1
		private void Decompile(AssemblyReferenceNode node)
		{
			this.decompiler.WriteCommentLine(this.output, NameUtilities.CleanName(node.AssemblyRef.ToString()));
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x000B8A14 File Offset: 0x000B6C14
		private void Decompile(BaseTypeFolderNode node)
		{
			foreach (BaseTypeNode child in this.GetChildren(node).OfType<BaseTypeNode>())
			{
				this.Decompile(child);
			}
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x000B8A68 File Offset: 0x000B6C68
		private void Decompile(BaseTypeNode node)
		{
			this.decompiler.WriteCommentLine(this.output, NameUtilities.CleanName(node.TypeDefOrRef.ReflectionFullName));
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x000B8A8B File Offset: 0x000B6C8B
		private void Decompile(DerivedTypeNode node)
		{
			this.decompiler.WriteCommentLine(this.output, NameUtilities.CleanName(node.TypeDef.ReflectionFullName));
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x000B8AB0 File Offset: 0x000B6CB0
		private void Decompile(DerivedTypesFolderNode node)
		{
			foreach (DerivedTypeNode child in this.GetChildren(node).OfType<DerivedTypeNode>())
			{
				this.Decompile(child);
			}
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x000B8B04 File Offset: 0x000B6D04
		private void Decompile(ModuleReferenceNode node)
		{
			this.decompiler.WriteCommentLine(this.output, NameUtilities.CleanName(node.ModuleRef.ToString()));
		}

		// Token: 0x06002D56 RID: 11606 RVA: 0x000B8B28 File Offset: 0x000B6D28
		private void Decompile(NamespaceNode node)
		{
			TypeDef[] children = (from a in this.GetChildren(node).OfType<TypeNode>()
			select a.TypeDef).ToArray<TypeDef>();
			this.decompiler.DecompileNamespace(node.Name, children, this.output, this.decompilationContext);
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x000B8B8C File Offset: 0x000B6D8C
		private void Decompile(PEDocumentNode node)
		{
			this.decompiler.WriteCommentLine(this.output, node.Document.Filename);
			IPEImage peImage = node.Document.PEImage;
			if (peImage != null)
			{
				string timestampLine = dnSpy_Resources.Decompile_Timestamp + " ";
				uint ts = peImage.ImageNTHeaders.FileHeader.TimeDateStamp;
				if (ts > 0U)
				{
					string dateString = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(ts).ToLocalTime().ToString(CultureInfo.CurrentUICulture.DateTimeFormat);
					timestampLine += string.Format("{0:X8} ({1})", ts, dateString);
				}
				else
				{
					timestampLine += string.Format("{0} ({1:X8})", dnSpy_Resources.UnknownValue, ts);
				}
				this.decompiler.WriteCommentLine(this.output, timestampLine);
			}
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x000B8C70 File Offset: 0x000B6E70
		private void Decompile(ReferencesFolderNode node)
		{
			foreach (DocumentTreeNodeData child in this.GetChildren(node))
			{
				if (child is AssemblyReferenceNode)
				{
					this.Decompile((AssemblyReferenceNode)child);
				}
				else if (child is ModuleReferenceNode)
				{
					this.Decompile((ModuleReferenceNode)child);
				}
				else
				{
					this.DecompileUnknown(child);
				}
			}
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000B8CCC File Offset: 0x000B6ECC
		private void Decompile(ResourcesFolderNode node)
		{
			foreach (DocumentTreeNodeData child in this.GetChildren(node))
			{
				if (child is ResourceNode)
				{
					this.Decompile((ResourceNode)child);
				}
				else
				{
					this.Decompile(child);
				}
			}
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x000B8D10 File Offset: 0x000B6F10
		private void Decompile(ResourceNode node)
		{
			if (node is ResourceElementSetNode)
			{
				this.Decompile((ResourceElementSetNode)node);
				return;
			}
			node.WriteShort(this.output, this.decompiler, this.decompiler.Settings.GetBoolean(DecompilerOptionConstants.ShowTokenAndRvaComments_GUID));
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x000B8D4E File Offset: 0x000B6F4E
		private void Decompile(ResourceElementNode node)
		{
			node.WriteShort(this.output, this.decompiler, this.decompiler.Settings.GetBoolean(DecompilerOptionConstants.ShowTokenAndRvaComments_GUID));
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x000B8D78 File Offset: 0x000B6F78
		private void Decompile(ResourceElementSetNode node)
		{
			node.WriteShort(this.output, this.decompiler, this.decompiler.Settings.GetBoolean(DecompilerOptionConstants.ShowTokenAndRvaComments_GUID));
			foreach (DocumentTreeNodeData child in this.GetChildren(node))
			{
				if (child is ResourceElementNode)
				{
					this.Decompile((ResourceElementNode)child);
				}
				else
				{
					this.Decompile(child);
				}
			}
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x000B8DE3 File Offset: 0x000B6FE3
		private void Decompile(UnknownDocumentNode node)
		{
			this.decompiler.WriteCommentLine(this.output, node.Document.Filename);
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x000B8E01 File Offset: 0x000B7001
		private void Decompile(MessageNode node)
		{
			this.decompiler.WriteCommentLine(this.output, node.Message);
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x000B8E1C File Offset: 0x000B701C
		private static NodeType GetNodeType(DocumentTreeNodeData node)
		{
			Type type = node.GetType();
			object obj = NodeDecompiler.lockObj;
			NodeType nodeType;
			lock (obj)
			{
				if (NodeDecompiler.toNodeType.TryGetValue(type, out nodeType))
				{
					return nodeType;
				}
				nodeType = NodeDecompiler.GetNodeTypeSlow(node);
				NodeDecompiler.toNodeType.Add(type, nodeType);
			}
			return nodeType;
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x000B8E88 File Offset: 0x000B7088
		private static NodeType GetNodeTypeSlow(DocumentTreeNodeData node)
		{
			if (node is AssemblyDocumentNode)
			{
				return NodeType.Assembly;
			}
			if (node is ModuleDocumentNode)
			{
				return NodeType.Module;
			}
			if (node is TypeNode)
			{
				return NodeType.Type;
			}
			if (node is MethodNode)
			{
				return NodeType.Method;
			}
			if (node is FieldNode)
			{
				return NodeType.Field;
			}
			if (node is PropertyNode)
			{
				return NodeType.Property;
			}
			if (node is EventNode)
			{
				return NodeType.Event;
			}
			if (node is AssemblyReferenceNode)
			{
				return NodeType.AssemblyRef;
			}
			if (node is BaseTypeFolderNode)
			{
				return NodeType.BaseTypeFolder;
			}
			if (node is BaseTypeNode)
			{
				return NodeType.BaseType;
			}
			if (node is DerivedTypeNode)
			{
				return NodeType.DerivedType;
			}
			if (node is DerivedTypesFolderNode)
			{
				return NodeType.DerivedTypesFolder;
			}
			if (node is ModuleReferenceNode)
			{
				return NodeType.ModuleRef;
			}
			if (node is NamespaceNode)
			{
				return NodeType.Namespace;
			}
			if (node is PEDocumentNode)
			{
				return NodeType.PEFile;
			}
			if (node is ReferencesFolderNode)
			{
				return NodeType.ReferencesFolder;
			}
			if (node is ResourcesFolderNode)
			{
				return NodeType.ResourcesFolder;
			}
			if (node is ResourceNode)
			{
				return NodeType.Resource;
			}
			if (node is ResourceElementNode)
			{
				return NodeType.ResourceElement;
			}
			if (node is ResourceElementSetNode)
			{
				return NodeType.ResourceElementSet;
			}
			if (node is UnknownDocumentNode)
			{
				return NodeType.UnknownFile;
			}
			if (node is MessageNode)
			{
				return NodeType.Message;
			}
			return NodeType.Unknown;
		}

		// Token: 0x0400117B RID: 4475
		private readonly Func<Func<object>, object> execInThread;

		// Token: 0x0400117C RID: 4476
		private readonly IDecompilerOutput output;

		// Token: 0x0400117D RID: 4477
		private readonly IDecompiler decompiler;

		// Token: 0x0400117E RID: 4478
		private readonly DecompilationContext decompilationContext;

		// Token: 0x0400117F RID: 4479
		private readonly IDecompileNodeContext decompileNodeContext;

		// Token: 0x04001180 RID: 4480
		private static readonly object lockObj = new object();

		// Token: 0x04001181 RID: 4481
		private static readonly Dictionary<Type, NodeType> toNodeType = new Dictionary<Type, NodeType>();
	}
}
