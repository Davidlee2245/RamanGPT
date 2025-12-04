using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.HexGroups
{
	// Token: 0x02000381 RID: 897
	internal sealed class HexViewGroupOptionCollection
	{
		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x00077ABF File Offset: 0x00075CBF
		public List<HexViewGroupOption> Options { get; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001EB9 RID: 7865 RVA: 0x00077AC7 File Offset: 0x00075CC7
		public string SubGroup { get; }

		// Token: 0x06001EBA RID: 7866 RVA: 0x00077ACF File Offset: 0x00075CCF
		public HexViewGroupOptionCollection(string subGroup)
		{
			this.Options = new List<HexViewGroupOption>();
			if (subGroup == null)
			{
				throw new ArgumentNullException("subGroup");
			}
			this.SubGroup = subGroup;
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x00077AF8 File Offset: 0x00075CF8
		public void Add(HexViewGroupOption option)
		{
			this.Options.Add(option);
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x00077B08 File Offset: 0x00075D08
		public bool HasOption(string optionId)
		{
			using (List<HexViewGroupOption>.Enumerator enumerator = this.Options.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.OptionId == optionId)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x00077B68 File Offset: 0x00075D68
		public object GetOptionValue(string optionId)
		{
			foreach (HexViewGroupOption option in this.Options)
			{
				if (option.OptionId == optionId)
				{
					return option.Value;
				}
			}
			throw new ArgumentException("Invalid optionId: " + optionId, "optionId");
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x00077BE4 File Offset: 0x00075DE4
		public void SetOptionValue(string optionId, object value)
		{
			foreach (HexViewGroupOption option in this.Options)
			{
				if (option.OptionId == optionId)
				{
					option.Value = value;
					return;
				}
			}
			throw new ArgumentException("Invalid optionId: " + optionId, "optionId");
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x00077C60 File Offset: 0x00075E60
		public void InitializeOptions(WpfHexView hexView)
		{
			foreach (HexViewGroupOption option in this.Options)
			{
				try
				{
					hexView.Options.SetOptionValue(option.OptionId, option.Value);
				}
				catch (ArgumentException)
				{
				}
			}
		}
	}
}
