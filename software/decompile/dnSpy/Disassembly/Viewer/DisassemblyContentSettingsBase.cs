using System;
using dnSpy.Contracts.Disassembly.Viewer;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x02000697 RID: 1687
	internal class DisassemblyContentSettingsBase : DisassemblyContentSettings
	{
		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06003365 RID: 13157 RVA: 0x000CD085 File Offset: 0x000CB285
		// (set) Token: 0x06003366 RID: 13158 RVA: 0x000CD08D File Offset: 0x000CB28D
		public override bool ShowInstructionAddress
		{
			get
			{
				return this.showInstructionAddress;
			}
			set
			{
				if (value != this.showInstructionAddress)
				{
					this.showInstructionAddress = value;
					base.OnPropertyChanged("ShowInstructionAddress");
				}
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003367 RID: 13159 RVA: 0x000CD0AA File Offset: 0x000CB2AA
		// (set) Token: 0x06003368 RID: 13160 RVA: 0x000CD0B2 File Offset: 0x000CB2B2
		public override bool ShowInstructionBytes
		{
			get
			{
				return this.showInstructionBytes;
			}
			set
			{
				if (value != this.showInstructionBytes)
				{
					this.showInstructionBytes = value;
					base.OnPropertyChanged("ShowInstructionBytes");
				}
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06003369 RID: 13161 RVA: 0x000CD0CF File Offset: 0x000CB2CF
		// (set) Token: 0x0600336A RID: 13162 RVA: 0x000CD0D7 File Offset: 0x000CB2D7
		public override bool EmptyLineBetweenBasicBlocks
		{
			get
			{
				return this.emptyLineBetweenBasicBlocks;
			}
			set
			{
				if (value != this.emptyLineBetweenBasicBlocks)
				{
					this.emptyLineBetweenBasicBlocks = value;
					base.OnPropertyChanged("EmptyLineBetweenBasicBlocks");
				}
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x000CD0F4 File Offset: 0x000CB2F4
		// (set) Token: 0x0600336C RID: 13164 RVA: 0x000CD0FC File Offset: 0x000CB2FC
		public override bool AddLabels
		{
			get
			{
				return this.addLabels;
			}
			set
			{
				if (value != this.addLabels)
				{
					this.addLabels = value;
					base.OnPropertyChanged("AddLabels");
				}
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x0600336D RID: 13165 RVA: 0x000CD119 File Offset: 0x000CB319
		// (set) Token: 0x0600336E RID: 13166 RVA: 0x000CD121 File Offset: 0x000CB321
		public override bool ShowILCode
		{
			get
			{
				return this.showILCode;
			}
			set
			{
				if (value != this.showILCode)
				{
					this.showILCode = value;
					base.OnPropertyChanged("ShowILCode");
				}
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x000CD13E File Offset: 0x000CB33E
		// (set) Token: 0x06003370 RID: 13168 RVA: 0x000CD146 File Offset: 0x000CB346
		public override bool ShowCode
		{
			get
			{
				return this.showCode;
			}
			set
			{
				if (value != this.showCode)
				{
					this.showCode = value;
					base.OnPropertyChanged("ShowCode");
				}
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x000CD163 File Offset: 0x000CB363
		// (set) Token: 0x06003372 RID: 13170 RVA: 0x000CD16C File Offset: 0x000CB36C
		public override X86Disassembler X86Disassembler
		{
			get
			{
				return this.x86Disassembler;
			}
			set
			{
				X86Disassembler newValue = value;
				if (newValue > X86Disassembler.Gas)
				{
					newValue = X86Disassembler.Masm;
				}
				if (newValue != this.x86Disassembler)
				{
					this.x86Disassembler = newValue;
					base.OnPropertyChanged("X86Disassembler");
				}
			}
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x000CD19C File Offset: 0x000CB39C
		public DisassemblyContentSettingsBase Clone()
		{
			return this.CopyTo(new DisassemblyContentSettingsBase());
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x000CD1AC File Offset: 0x000CB3AC
		public DisassemblyContentSettingsBase CopyTo(DisassemblyContentSettingsBase other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			other.ShowInstructionAddress = this.ShowInstructionAddress;
			other.ShowInstructionBytes = this.ShowInstructionBytes;
			other.EmptyLineBetweenBasicBlocks = this.EmptyLineBetweenBasicBlocks;
			other.AddLabels = this.AddLabels;
			other.ShowILCode = this.ShowILCode;
			other.ShowCode = this.ShowCode;
			other.X86Disassembler = this.X86Disassembler;
			return other;
		}

		// Token: 0x040013D6 RID: 5078
		private bool showInstructionAddress = true;

		// Token: 0x040013D7 RID: 5079
		private bool showInstructionBytes = true;

		// Token: 0x040013D8 RID: 5080
		private bool emptyLineBetweenBasicBlocks = true;

		// Token: 0x040013D9 RID: 5081
		private bool addLabels = true;

		// Token: 0x040013DA RID: 5082
		private bool showILCode;

		// Token: 0x040013DB RID: 5083
		private bool showCode = true;

		// Token: 0x040013DC RID: 5084
		private X86Disassembler x86Disassembler;
	}
}
