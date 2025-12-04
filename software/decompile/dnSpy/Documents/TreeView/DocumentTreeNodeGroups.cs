using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200051F RID: 1311
	internal sealed class DocumentTreeNodeGroups : IDocumentTreeNodeGroups
	{
		// Token: 0x06002A3E RID: 10814 RVA: 0x000AE53C File Offset: 0x000AC73C
		public ITreeNodeGroup GetGroup(DocumentTreeNodeGroupType type)
		{
			switch (type)
			{
			case DocumentTreeNodeGroupType.AssemblyRefTreeNodeGroupReferences:
				return this.AssemblyRefTreeNodeGroupReferences;
			case DocumentTreeNodeGroupType.AssemblyRefTreeNodeGroupAssemblyRef:
				return this.AssemblyRefTreeNodeGroupAssemblyRef;
			case DocumentTreeNodeGroupType.ModuleRefTreeNodeGroupReferences:
				return this.ModuleRefTreeNodeGroupReferences;
			case DocumentTreeNodeGroupType.ReferencesFolderTreeNodeGroupModule:
				return this.ReferencesFolderTreeNodeGroupModule;
			case DocumentTreeNodeGroupType.ResourcesFolderTreeNodeGroupModule:
				return this.ResourcesFolderTreeNodeGroupModule;
			case DocumentTreeNodeGroupType.NamespaceTreeNodeGroupModule:
				return this.NamespaceTreeNodeGroupModule;
			case DocumentTreeNodeGroupType.TypeTreeNodeGroupNamespace:
				return this.TypeTreeNodeGroupNamespace;
			case DocumentTreeNodeGroupType.TypeTreeNodeGroupType:
				return this.TypeTreeNodeGroupType;
			case DocumentTreeNodeGroupType.BaseTypeFolderTreeNodeGroupType:
				return this.BaseTypeFolderTreeNodeGroupType;
			case DocumentTreeNodeGroupType.BaseTypeTreeNodeGroupBaseType:
				return this.BaseTypeTreeNodeGroupBaseType;
			case DocumentTreeNodeGroupType.InterfaceBaseTypeTreeNodeGroupBaseType:
				return this.InterfaceBaseTypeTreeNodeGroupBaseType;
			case DocumentTreeNodeGroupType.DerivedTypesFolderTreeNodeGroupType:
				return this.DerivedTypesFolderTreeNodeGroupType;
			case DocumentTreeNodeGroupType.MessageTreeNodeGroupDerivedTypes:
				return this.MessageTreeNodeGroupDerivedTypes;
			case DocumentTreeNodeGroupType.DerivedTypeTreeNodeGroupDerivedTypes:
				return this.DerivedTypeTreeNodeGroupDerivedTypes;
			case DocumentTreeNodeGroupType.MethodTreeNodeGroupType:
				return this.MethodTreeNodeGroupType;
			case DocumentTreeNodeGroupType.MethodTreeNodeGroupProperty:
				return this.MethodTreeNodeGroupProperty;
			case DocumentTreeNodeGroupType.MethodTreeNodeGroupEvent:
				return this.MethodTreeNodeGroupEvent;
			case DocumentTreeNodeGroupType.FieldTreeNodeGroupType:
				return this.FieldTreeNodeGroupType;
			case DocumentTreeNodeGroupType.EventTreeNodeGroupType:
				return this.EventTreeNodeGroupType;
			case DocumentTreeNodeGroupType.PropertyTreeNodeGroupType:
				return this.PropertyTreeNodeGroupType;
			case DocumentTreeNodeGroupType.ResourceTreeNodeGroup:
				return this.ResourceTreeNodeGroup;
			case DocumentTreeNodeGroupType.ResourceElementTreeNodeGroup:
				return this.ResourceElementTreeNodeGroup;
			case DocumentTreeNodeGroupType.TypeReferenceTreeNodeGroupTypeReferences:
				return this.TypeReferenceTreeNodeGroupTypeReferences;
			case DocumentTreeNodeGroupType.TypeSpecsFolderTreeNodeGroupTypeReference:
				return this.TypeSpecsFolderTreeNodeGroupTypeReference;
			case DocumentTreeNodeGroupType.MethodReferencesFolderTreeNodeGroupTypeReference:
				return this.MethodReferencesFolderTreeNodeGroupTypeReference;
			case DocumentTreeNodeGroupType.PropertyReferencesFolderTreeNodeGroupTypeReference:
				return this.PropertyReferencesFolderTreeNodeGroupTypeReference;
			case DocumentTreeNodeGroupType.EventReferencesFolderTreeNodeGroupTypeReference:
				return this.EventReferencesFolderTreeNodeGroupTypeReference;
			case DocumentTreeNodeGroupType.FieldReferencesFolderTreeNodeGroupTypeReference:
				return this.FieldReferencesFolderTreeNodeGroupTypeReference;
			case DocumentTreeNodeGroupType.TypeSpecTreeNodeGroupTypeSpecsFolder:
				return this.TypeSpecTreeNodeGroupTypeSpecsFolder;
			case DocumentTreeNodeGroupType.MethodReferenceTreeNodeGroupMethodReferencesFolder:
				return this.MethodReferenceTreeNodeGroupMethodReferencesFolder;
			case DocumentTreeNodeGroupType.PropertyReferenceTreeNodeGroupPropertyReferencesFolder:
				return this.PropertyReferenceTreeNodeGroupPropertyReferencesFolder;
			case DocumentTreeNodeGroupType.EventReferenceTreeNodeGroupEventReferencesFolder:
				return this.EventReferenceTreeNodeGroupEventReferencesFolder;
			case DocumentTreeNodeGroupType.FieldReferenceTreeNodeGroupFieldReferencesFolder:
				return this.FieldReferenceTreeNodeGroupFieldReferencesFolder;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x000AE6C4 File Offset: 0x000AC8C4
		public void SetMemberOrder(MemberKind[] newOrders)
		{
			if (newOrders == null)
			{
				throw new ArgumentNullException("newOrders");
			}
			ValueTuple<double, MemberKind, ITreeNodeGroup2>[] infos = new ValueTuple<double, MemberKind, ITreeNodeGroup2>[]
			{
				new ValueTuple<double, MemberKind, ITreeNodeGroup2>(200.0, MemberKind.Methods, this.MethodTreeNodeGroupType),
				new ValueTuple<double, MemberKind, ITreeNodeGroup2>(300.0, MemberKind.Properties, this.PropertyTreeNodeGroupType),
				new ValueTuple<double, MemberKind, ITreeNodeGroup2>(400.0, MemberKind.Events, this.EventTreeNodeGroupType),
				new ValueTuple<double, MemberKind, ITreeNodeGroup2>(500.0, MemberKind.Fields, this.FieldTreeNodeGroupType),
				new ValueTuple<double, MemberKind, ITreeNodeGroup2>(600.0, MemberKind.NestedTypes, this.TypeTreeNodeGroupType)
			};
			if (infos.Length != newOrders.Length)
			{
				throw new ArgumentException();
			}
			Dictionary<MemberKind, ITreeNodeGroup2> dict = new Dictionary<MemberKind, ITreeNodeGroup2>(infos.Length);
			foreach (ValueTuple<double, MemberKind, ITreeNodeGroup2> info in infos)
			{
				dict[info.Item2] = info.Item3;
			}
			for (int i = 0; i < newOrders.Length; i++)
			{
				dict[newOrders[i]].Order = infos[i].Item1;
			}
		}

		// Token: 0x04001056 RID: 4182
		private readonly ITreeNodeGroup2 AssemblyRefTreeNodeGroupReferences = new AssemblyRefTreeNodeGroup(0.0);

		// Token: 0x04001057 RID: 4183
		private readonly ITreeNodeGroup2 AssemblyRefTreeNodeGroupAssemblyRef = new AssemblyRefTreeNodeGroup(0.0);

		// Token: 0x04001058 RID: 4184
		private readonly ITreeNodeGroup2 ModuleRefTreeNodeGroupReferences = new ModuleRefTreeNodeGroup(100.0);

		// Token: 0x04001059 RID: 4185
		private readonly ITreeNodeGroup2 ReferencesFolderTreeNodeGroupModule = new ReferencesFolderTreeNodeGroup(100.0);

		// Token: 0x0400105A RID: 4186
		private readonly ITreeNodeGroup2 ResourcesFolderTreeNodeGroupModule = new ResourcesFolderTreeNodeGroup(200.0);

		// Token: 0x0400105B RID: 4187
		private readonly ITreeNodeGroup2 NamespaceTreeNodeGroupModule = new NamespaceTreeNodeGroup(300.0);

		// Token: 0x0400105C RID: 4188
		private readonly ITreeNodeGroup2 TypeTreeNodeGroupNamespace = new TypeTreeNodeGroup(0.0);

		// Token: 0x0400105D RID: 4189
		private readonly ITreeNodeGroup2 TypeTreeNodeGroupType = new TypeTreeNodeGroup(600.0);

		// Token: 0x0400105E RID: 4190
		private readonly ITreeNodeGroup2 BaseTypeFolderTreeNodeGroupType = new BaseTypeFolderTreeNodeGroup(0.0);

		// Token: 0x0400105F RID: 4191
		private readonly ITreeNodeGroup2 BaseTypeTreeNodeGroupBaseType = new BaseTypeTreeNodeGroup(0.0);

		// Token: 0x04001060 RID: 4192
		private readonly ITreeNodeGroup2 InterfaceBaseTypeTreeNodeGroupBaseType = new BaseTypeTreeNodeGroup(100.0);

		// Token: 0x04001061 RID: 4193
		private readonly ITreeNodeGroup2 DerivedTypesFolderTreeNodeGroupType = new DerivedTypesFolderTreeNodeGroup(100.0);

		// Token: 0x04001062 RID: 4194
		private readonly ITreeNodeGroup2 MessageTreeNodeGroupDerivedTypes = new MessageTreeNodeGroup(0.0);

		// Token: 0x04001063 RID: 4195
		private readonly ITreeNodeGroup2 DerivedTypeTreeNodeGroupDerivedTypes = new DerivedTypeTreeNodeGroup(100.0);

		// Token: 0x04001064 RID: 4196
		private readonly ITreeNodeGroup2 MethodTreeNodeGroupType = new MethodTreeNodeGroup(200.0);

		// Token: 0x04001065 RID: 4197
		private readonly ITreeNodeGroup2 MethodTreeNodeGroupProperty = new MethodTreeNodeGroup(0.0);

		// Token: 0x04001066 RID: 4198
		private readonly ITreeNodeGroup2 MethodTreeNodeGroupEvent = new MethodTreeNodeGroup(0.0);

		// Token: 0x04001067 RID: 4199
		private readonly ITreeNodeGroup2 FieldTreeNodeGroupType = new FieldTreeNodeGroup(500.0);

		// Token: 0x04001068 RID: 4200
		private readonly ITreeNodeGroup2 EventTreeNodeGroupType = new EventTreeNodeGroup(400.0);

		// Token: 0x04001069 RID: 4201
		private readonly ITreeNodeGroup2 PropertyTreeNodeGroupType = new PropertyTreeNodeGroup(300.0);

		// Token: 0x0400106A RID: 4202
		private readonly ITreeNodeGroup2 ResourceTreeNodeGroup = new ResourceTreeNodeGroup(0.0);

		// Token: 0x0400106B RID: 4203
		private readonly ITreeNodeGroup2 ResourceElementTreeNodeGroup = new ResourceElementTreeNodeGroup(0.0);

		// Token: 0x0400106C RID: 4204
		private readonly ITreeNodeGroup2 TypeReferenceTreeNodeGroupTypeReferences = new TypeReferenceTreeNodeGroup(0.0);

		// Token: 0x0400106D RID: 4205
		private readonly ITreeNodeGroup2 TypeSpecsFolderTreeNodeGroupTypeReference = new TypeSpecsFolderTreeNodeGroup(0.0);

		// Token: 0x0400106E RID: 4206
		private readonly ITreeNodeGroup2 MethodReferencesFolderTreeNodeGroupTypeReference = new MethodReferencesFolderTreeNodeGroup(100.0);

		// Token: 0x0400106F RID: 4207
		private readonly ITreeNodeGroup2 PropertyReferencesFolderTreeNodeGroupTypeReference = new PropertyReferencesFolderTreeNodeGroup(200.0);

		// Token: 0x04001070 RID: 4208
		private readonly ITreeNodeGroup2 EventReferencesFolderTreeNodeGroupTypeReference = new EventReferencesFolderTreeNodeGroup(300.0);

		// Token: 0x04001071 RID: 4209
		private readonly ITreeNodeGroup2 FieldReferencesFolderTreeNodeGroupTypeReference = new FieldReferencesFolderTreeNodeGroup(400.0);

		// Token: 0x04001072 RID: 4210
		private readonly ITreeNodeGroup2 TypeSpecTreeNodeGroupTypeSpecsFolder = new TypeReferenceTreeNodeGroup(0.0);

		// Token: 0x04001073 RID: 4211
		private readonly ITreeNodeGroup2 MethodReferenceTreeNodeGroupMethodReferencesFolder = new MethodReferenceTreeNodeGroup(0.0);

		// Token: 0x04001074 RID: 4212
		private readonly ITreeNodeGroup2 PropertyReferenceTreeNodeGroupPropertyReferencesFolder = new PropertyReferenceTreeNodeGroup(0.0);

		// Token: 0x04001075 RID: 4213
		private readonly ITreeNodeGroup2 EventReferenceTreeNodeGroupEventReferencesFolder = new EventReferenceTreeNodeGroup(0.0);

		// Token: 0x04001076 RID: 4214
		private readonly ITreeNodeGroup2 FieldReferenceTreeNodeGroupFieldReferencesFolder = new FieldReferenceTreeNodeGroup(0.0);
	}
}
