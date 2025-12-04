using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Settings.HexGroups;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.HexGroups
{
	// Token: 0x02000382 RID: 898
	internal sealed class HexViewOptionsGroupImpl : HexViewOptionsGroup
	{
		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x00077CD4 File Offset: 0x00075ED4
		public override IEnumerable<WpfHexView> HexViews
		{
			get
			{
				return this.hexViews.ToArray();
			}
		}

		// Token: 0x14000096 RID: 150
		// (add) Token: 0x06001EC1 RID: 7873 RVA: 0x00077CE4 File Offset: 0x00075EE4
		// (remove) Token: 0x06001EC2 RID: 7874 RVA: 0x00077D1C File Offset: 0x00075F1C
		public override event EventHandler<HexViewOptionChangedEventArgs> HexViewOptionChanged;

		// Token: 0x06001EC3 RID: 7875 RVA: 0x00077D54 File Offset: 0x00075F54
		public HexViewOptionsGroupImpl(HexViewOptionsGroupServiceImpl owner, string groupName, TagOptionDefinition[] defaultOptions, OptionsStorage optionsStorage)
		{
			if (defaultOptions == null)
			{
				throw new ArgumentNullException("defaultOptions");
			}
			if (optionsStorage == null)
			{
				throw new ArgumentNullException("optionsStorage");
			}
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.owner = owner;
			this.hexViews = new List<WpfHexView>();
			this.toOptions = new Dictionary<string, HexViewGroupOptionCollection>(StringComparer.OrdinalIgnoreCase);
			if (groupName == null)
			{
				throw new ArgumentNullException("groupName");
			}
			this.groupName = groupName;
			foreach (TagOptionDefinition option in defaultOptions)
			{
				if (option.Name != null)
				{
					string subGroup = option.SubGroup;
					if (subGroup != null)
					{
						HexViewGroupOptionCollection coll;
						if (!this.toOptions.TryGetValue(subGroup, out coll))
						{
							this.toOptions.Add(subGroup, coll = new HexViewGroupOptionCollection(subGroup));
						}
						coll.Add(new HexViewGroupOption(this, option));
					}
				}
			}
			foreach (HexViewGroupOptionCollection coll2 in this.toOptions.Values)
			{
				optionsStorage.InitializeOptions(groupName, coll2);
			}
			this.optionsStorage = optionsStorage;
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x00077E88 File Offset: 0x00076088
		private HexViewGroupOptionCollection GetCollection(string tag)
		{
			if (tag == null)
			{
				tag = string.Empty;
			}
			HexViewGroupOptionCollection coll;
			if (this.toOptions.TryGetValue(tag, out coll))
			{
				return coll;
			}
			coll = this.ErrorCollection;
			this.toOptions.Add(tag, coll);
			return coll;
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x00077EC8 File Offset: 0x000760C8
		private HexViewGroupOptionCollection ErrorCollection
		{
			get
			{
				HexViewGroupOptionCollection result;
				if ((result = this.errorCollection) == null)
				{
					result = (this.errorCollection = new HexViewGroupOptionCollection(Guid.NewGuid().ToString()));
				}
				return result;
			}
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x00077F00 File Offset: 0x00076100
		public override bool HasOption<T>(string tag, EditorOptionKey<T> option)
		{
			return this.HasOption(tag, option.Name);
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x00077F10 File Offset: 0x00076110
		public override bool HasOption(string tag, string optionId)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			return this.GetCollection(tag).HasOption(optionId);
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x00077F3B File Offset: 0x0007613B
		public override T GetOptionValue<T>(string tag, EditorOptionKey<T> option)
		{
			return (T)((object)this.GetOptionValue(tag, option.Name));
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x00077F50 File Offset: 0x00076150
		public override object GetOptionValue(string tag, string optionId)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			return this.GetCollection(tag).GetOptionValue(optionId);
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x00077F7B File Offset: 0x0007617B
		public override void SetOptionValue<T>(string tag, EditorOptionKey<T> option, T value)
		{
			this.SetOptionValue(tag, option.Name, value);
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x00077F91 File Offset: 0x00076191
		public override void SetOptionValue(string tag, string optionId, object value)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			this.GetCollection(tag).SetOptionValue(optionId, value);
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x00077FBD File Offset: 0x000761BD
		internal void HexViewCreated(WpfHexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			if (hexView.IsClosed)
			{
				return;
			}
			this.hexViews.Add(hexView);
			new HexViewOptionsGroupImpl.HexViewListener(this, hexView);
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x00077FEC File Offset: 0x000761EC
		public void OptionChanged(HexViewGroupOption option)
		{
			if (this.optionsStorage == null)
			{
				return;
			}
			if (this.writeOptionHash.Contains(option))
			{
				return;
			}
			try
			{
				this.writeOptionHash.Add(option);
				this.optionsStorage.Write(this.groupName, option);
				foreach (WpfHexView hexView in this.hexViews.ToArray())
				{
					if (StringComparer.OrdinalIgnoreCase.Equals(this.GetSubGroup(hexView), option.Definition.SubGroup))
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
				EventHandler<HexViewOptionChangedEventArgs> hexViewOptionChanged = this.HexViewOptionChanged;
				if (hexViewOptionChanged != null)
				{
					hexViewOptionChanged(this, new HexViewOptionChangedEventArgs(option.Definition.SubGroup, option.Definition.Name));
				}
			}
			finally
			{
				this.writeOptionHash.Remove(option);
			}
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000780E4 File Offset: 0x000762E4
		private string GetSubGroup(WpfHexView hexView)
		{
			return this.owner.GetSubGroup(hexView) ?? string.Empty;
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x000780FC File Offset: 0x000762FC
		private void OptionChanged(WpfHexView hexView, EditorOptionChangedEventArgs e)
		{
			HexViewGroupOptionCollection coll = this.GetCollection(this.GetSubGroup(hexView));
			if (!coll.HasOption(e.OptionId))
			{
				return;
			}
			coll.SetOptionValue(e.OptionId, hexView.Options.GetOptionValue(e.OptionId));
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x00078143 File Offset: 0x00076343
		private void InitializeOptions(WpfHexView hexView)
		{
			this.GetCollection(this.GetSubGroup(hexView)).InitializeOptions(hexView);
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x00078158 File Offset: 0x00076358
		private void Closed(WpfHexView hexView)
		{
			this.hexViews.Remove(hexView);
		}

		// Token: 0x04000B2F RID: 2863
		private readonly HexViewOptionsGroupServiceImpl owner;

		// Token: 0x04000B30 RID: 2864
		private readonly List<WpfHexView> hexViews;

		// Token: 0x04000B31 RID: 2865
		private readonly Dictionary<string, HexViewGroupOptionCollection> toOptions;

		// Token: 0x04000B32 RID: 2866
		private readonly OptionsStorage optionsStorage;

		// Token: 0x04000B33 RID: 2867
		private readonly string groupName;

		// Token: 0x04000B34 RID: 2868
		private HexViewGroupOptionCollection errorCollection;

		// Token: 0x04000B35 RID: 2869
		private readonly HashSet<HexViewGroupOption> writeOptionHash = new HashSet<HexViewGroupOption>();

		// Token: 0x02000A3D RID: 2621
		private sealed class HexViewListener
		{
			// Token: 0x06004279 RID: 17017 RVA: 0x000F8B14 File Offset: 0x000F6D14
			public HexViewListener(HexViewOptionsGroupImpl owner, WpfHexView hexView)
			{
				this.owner = owner;
				this.hexView = hexView;
				hexView.Closed += this.HexView_Closed;
				hexView.Options.OptionChanged += this.Options_OptionChanged;
				owner.InitializeOptions(hexView);
			}

			// Token: 0x0600427A RID: 17018 RVA: 0x000F8B65 File Offset: 0x000F6D65
			private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
			{
				if (this.hexView.IsClosed)
				{
					return;
				}
				this.owner.OptionChanged(this.hexView, e);
			}

			// Token: 0x0600427B RID: 17019 RVA: 0x000F8B88 File Offset: 0x000F6D88
			private void HexView_Closed(object sender, EventArgs e)
			{
				this.hexView.Closed -= this.HexView_Closed;
				this.hexView.Options.OptionChanged -= this.Options_OptionChanged;
				this.owner.Closed(this.hexView);
			}

			// Token: 0x04001CC8 RID: 7368
			private readonly HexViewOptionsGroupImpl owner;

			// Token: 0x04001CC9 RID: 7369
			private readonly WpfHexView hexView;
		}
	}
}
