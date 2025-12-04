using System;
using dnSpy.Contracts.Settings.HexGroups;

namespace dnSpy.Hex.HexGroups
{
	// Token: 0x02000380 RID: 896
	internal sealed class HexViewGroupOption
	{
		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001EB2 RID: 7858 RVA: 0x00077A09 File Offset: 0x00075C09
		public string OptionId { get; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001EB3 RID: 7859 RVA: 0x00077A11 File Offset: 0x00075C11
		public object DefaultValue
		{
			get
			{
				return this.Definition.DefaultValue;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x00077A1E File Offset: 0x00075C1E
		// (set) Token: 0x06001EB5 RID: 7861 RVA: 0x00077A26 File Offset: 0x00075C26
		public object Value
		{
			get
			{
				return this.theValue;
			}
			set
			{
				if (!object.Equals(this.theValue, value))
				{
					this.theValue = value;
					this.owner.OptionChanged(this);
				}
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x00077A49 File Offset: 0x00075C49
		public TagOptionDefinition Definition { get; }

		// Token: 0x06001EB7 RID: 7863 RVA: 0x00077A54 File Offset: 0x00075C54
		public HexViewGroupOption(HexViewOptionsGroupImpl owner, TagOptionDefinition definition)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.owner = owner;
			if (definition == null)
			{
				throw new ArgumentNullException("definition");
			}
			this.Definition = definition;
			this.theValue = this.Definition.DefaultValue;
			string name = this.Definition.Name;
			if (name == null)
			{
				throw new ArgumentException();
			}
			this.OptionId = name;
		}

		// Token: 0x04000B29 RID: 2857
		private object theValue;

		// Token: 0x04000B2B RID: 2859
		private readonly HexViewOptionsGroupImpl owner;
	}
}
