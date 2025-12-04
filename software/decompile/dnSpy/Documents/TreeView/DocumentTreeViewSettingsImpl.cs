using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000540 RID: 1344
	[Export]
	[Export(typeof(IDocumentTreeViewSettings))]
	internal sealed class DocumentTreeViewSettingsImpl : DocumentTreeViewSettings
	{
		// Token: 0x06002B1B RID: 11035 RVA: 0x000B18DC File Offset: 0x000AFADC
		[ImportingConstructor]
		private DocumentTreeViewSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(DocumentTreeViewSettingsImpl.SETTINGS_GUID);
			base.SyntaxHighlight = (sect.Attribute<bool?>("SyntaxHighlight") ?? base.SyntaxHighlight);
			base.SingleClickExpandsTreeViewChildren = (sect.Attribute<bool?>("SingleClickExpandsTreeViewChildren") ?? base.SingleClickExpandsTreeViewChildren);
			base.ShowAssemblyVersion = (sect.Attribute<bool?>("ShowAssemblyVersion") ?? base.ShowAssemblyVersion);
			base.ShowAssemblyPublicKeyToken = (sect.Attribute<bool?>("ShowAssemblyPublicKeyToken") ?? base.ShowAssemblyPublicKeyToken);
			base.ShowToken = (sect.Attribute<bool?>("ShowToken") ?? base.ShowToken);
			base.DeserializeResources = (sect.Attribute<bool?>("DeserializeResources") ?? base.DeserializeResources);
			base.FilterDraggedItems = (sect.Attribute<DocumentFilterType?>("FilterDraggedItems") ?? base.FilterDraggedItems);
			base.MemberKind0 = (sect.Attribute<MemberKind?>("MemberKind0") ?? base.MemberKind0);
			base.MemberKind1 = (sect.Attribute<MemberKind?>("MemberKind1") ?? base.MemberKind1);
			base.MemberKind2 = (sect.Attribute<MemberKind?>("MemberKind2") ?? base.MemberKind2);
			base.MemberKind3 = (sect.Attribute<MemberKind?>("MemberKind3") ?? base.MemberKind3);
			base.MemberKind4 = (sect.Attribute<MemberKind?>("MemberKind4") ?? base.MemberKind4);
			base.PropertyChanged += this.DocumentTreeViewSettingsImpl_PropertyChanged;
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000B1B0C File Offset: 0x000AFD0C
		private void DocumentTreeViewSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			ISettingsSection settingsSection = this.settingsService.RecreateSection(DocumentTreeViewSettingsImpl.SETTINGS_GUID);
			settingsSection.Attribute<bool>("SyntaxHighlight", base.SyntaxHighlight);
			settingsSection.Attribute<bool>("SingleClickExpandsTreeViewChildren", base.SingleClickExpandsTreeViewChildren);
			settingsSection.Attribute<bool>("ShowAssemblyVersion", base.ShowAssemblyVersion);
			settingsSection.Attribute<bool>("ShowAssemblyPublicKeyToken", base.ShowAssemblyPublicKeyToken);
			settingsSection.Attribute<bool>("ShowToken", base.ShowToken);
			settingsSection.Attribute<bool>("DeserializeResources", base.DeserializeResources);
			settingsSection.Attribute<DocumentFilterType>("FilterDraggedItems", base.FilterDraggedItems);
			settingsSection.Attribute<MemberKind>("MemberKind0", base.MemberKind0);
			settingsSection.Attribute<MemberKind>("MemberKind1", base.MemberKind1);
			settingsSection.Attribute<MemberKind>("MemberKind2", base.MemberKind2);
			settingsSection.Attribute<MemberKind>("MemberKind3", base.MemberKind3);
			settingsSection.Attribute<MemberKind>("MemberKind4", base.MemberKind4);
		}

		// Token: 0x040010BA RID: 4282
		private static readonly Guid SETTINGS_GUID = new Guid("3E04ABE0-FD5E-4938-B40C-F86AA0FA377D");

		// Token: 0x040010BB RID: 4283
		private readonly ISettingsService settingsService;
	}
}
