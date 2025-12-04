using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Contracts.Settings;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x02000698 RID: 1688
	[Export(typeof(DisassemblyContentSettings))]
	[Export(typeof(DisassemblyContentSettingsImpl))]
	internal sealed class DisassemblyContentSettingsImpl : DisassemblyContentSettingsBase
	{
		// Token: 0x06003376 RID: 13174 RVA: 0x000CD248 File Offset: 0x000CB448
		[ImportingConstructor]
		private DisassemblyContentSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(DisassemblyContentSettingsImpl.SETTINGS_GUID);
			this.ShowInstructionAddress = (sect.Attribute<bool?>("ShowInstructionAddress") ?? this.ShowInstructionAddress);
			this.ShowInstructionBytes = (sect.Attribute<bool?>("ShowInstructionBytes") ?? this.ShowInstructionBytes);
			this.EmptyLineBetweenBasicBlocks = (sect.Attribute<bool?>("EmptyLineBetweenBasicBlocks") ?? this.EmptyLineBetweenBasicBlocks);
			this.AddLabels = (sect.Attribute<bool?>("AddLabels") ?? this.AddLabels);
			this.ShowILCode = (sect.Attribute<bool?>("ShowILCode") ?? this.ShowILCode);
			this.ShowCode = (sect.Attribute<bool?>("ShowCode") ?? this.ShowCode);
			this.X86Disassembler = (sect.Attribute<X86Disassembler?>("X86Disassembler") ?? this.X86Disassembler);
			base.PropertyChanged += this.OnPropertyChanged;
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x000CD3A6 File Offset: 0x000CB5A6
		private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.Save();
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x000CD3B0 File Offset: 0x000CB5B0
		private void Save()
		{
			ISettingsSection settingsSection = this.settingsService.RecreateSection(DisassemblyContentSettingsImpl.SETTINGS_GUID);
			settingsSection.Attribute<bool>("ShowInstructionAddress", this.ShowInstructionAddress);
			settingsSection.Attribute<bool>("ShowInstructionBytes", this.ShowInstructionBytes);
			settingsSection.Attribute<bool>("EmptyLineBetweenBasicBlocks", this.EmptyLineBetweenBasicBlocks);
			settingsSection.Attribute<bool>("AddLabels", this.AddLabels);
			settingsSection.Attribute<bool>("ShowILCode", this.ShowILCode);
			settingsSection.Attribute<bool>("ShowCode", this.ShowCode);
			settingsSection.Attribute<X86Disassembler>("X86Disassembler", this.X86Disassembler);
		}

		// Token: 0x040013DD RID: 5085
		private static readonly Guid SETTINGS_GUID = new Guid("3126AB8A-167A-4071-8335-E16D6188F6C9");

		// Token: 0x040013DE RID: 5086
		private readonly ISettingsService settingsService;
	}
}
