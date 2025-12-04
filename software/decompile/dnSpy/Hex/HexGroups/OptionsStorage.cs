using System;
using System.Collections.Generic;
using System.ComponentModel;
using dnSpy.Contracts.Settings;

namespace dnSpy.Hex.HexGroups
{
	// Token: 0x02000385 RID: 901
	internal sealed class OptionsStorage
	{
		// Token: 0x06001EDA RID: 7898 RVA: 0x0007836C File Offset: 0x0007656C
		public OptionsStorage(ISettingsService settingsService)
		{
			if (settingsService == null)
			{
				throw new ArgumentNullException("settingsService");
			}
			this.toGroupSection = new Dictionary<string, ISettingsSection>(StringComparer.Ordinal);
			this.toSubGroupSection = new Dictionary<OptionsStorage.SubGroupKey, ISettingsSection>();
			this.toOptionSection = new Dictionary<OptionsStorage.OptionKey, ISettingsSection>();
			this.settingsSection = settingsService.GetOrCreateSection(OptionsStorage.SETTINGS_GUID);
			foreach (ISettingsSection groupSect in this.settingsSection.SectionsWithName("Group"))
			{
				string groupName = groupSect.Attribute<string>("name");
				if (groupName != null && !this.toGroupSection.ContainsKey(groupName))
				{
					this.toGroupSection[groupName] = groupSect;
					foreach (ISettingsSection ctSect in groupSect.SectionsWithName("SubGroup"))
					{
						string subGroup = ctSect.Attribute<string>("name");
						if (subGroup != null)
						{
							OptionsStorage.SubGroupKey key = new OptionsStorage.SubGroupKey(groupName, subGroup);
							if (!this.toSubGroupSection.ContainsKey(key))
							{
								this.toSubGroupSection[key] = ctSect;
								foreach (ISettingsSection optSect in ctSect.SectionsWithName("Option"))
								{
									string name = optSect.Attribute<string>("name");
									if (name != null)
									{
										OptionsStorage.OptionKey optKey = new OptionsStorage.OptionKey(key, name);
										if (!this.toOptionSection.ContainsKey(optKey))
										{
											this.toOptionSection[optKey] = optSect;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x000784EC File Offset: 0x000766EC
		public void InitializeOptions(string groupName, HexViewGroupOptionCollection collection)
		{
			if (groupName == null)
			{
				throw new ArgumentNullException("groupName");
			}
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			ISettingsSection ctSect;
			if (!this.toSubGroupSection.TryGetValue(new OptionsStorage.SubGroupKey(groupName, collection.SubGroup), out ctSect))
			{
				return;
			}
			Dictionary<string, HexViewGroupOption> toOption = new Dictionary<string, HexViewGroupOption>(StringComparer.Ordinal);
			foreach (HexViewGroupOption option in collection.Options)
			{
				toOption[option.OptionId] = option;
			}
			foreach (ISettingsSection sect in ctSect.SectionsWithName("Option"))
			{
				string name = sect.Attribute<string>("name");
				if (name != null)
				{
					string textValue = sect.Attribute<string>("value");
					HexViewGroupOption option2;
					object value;
					if (textValue != null && toOption.TryGetValue(name, out option2) && option2.Definition.CanBeSaved && this.TryGetValue(option2, textValue, out value))
					{
						option2.Value = value;
					}
				}
			}
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x00078604 File Offset: 0x00076804
		private bool TryGetValue(HexViewGroupOption option, string textValue, out object value)
		{
			Type type = option.Definition.Type;
			TypeConverter c = TypeDescriptor.GetConverter(type);
			try
			{
				value = c.ConvertFromInvariantString(textValue);
				if (type.IsValueType && value == null)
				{
					return false;
				}
				if (value != null && !type.IsAssignableFrom(value.GetType()))
				{
					return false;
				}
				return true;
			}
			catch (FormatException)
			{
			}
			catch (NotSupportedException)
			{
			}
			value = null;
			return false;
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x00078680 File Offset: 0x00076880
		private bool TryGetValueString(HexViewGroupOption option, out string valueString)
		{
			if (!option.Definition.CanBeSaved)
			{
				valueString = null;
				return false;
			}
			Type type = option.Definition.Type;
			try
			{
				TypeConverter c = TypeDescriptor.GetConverter(type);
				valueString = c.ConvertToInvariantString(option.Value);
				return true;
			}
			catch (FormatException)
			{
			}
			catch (NotSupportedException)
			{
			}
			valueString = null;
			return false;
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x000786EC File Offset: 0x000768EC
		private ISettingsSection GetOrCreateGroupSection(string groupName)
		{
			ISettingsSection sect;
			if (this.toGroupSection.TryGetValue(groupName, out sect))
			{
				return sect;
			}
			sect = this.settingsSection.CreateSection("Group");
			this.toGroupSection.Add(groupName, sect);
			sect.Attribute<string>("name", groupName);
			return sect;
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x00078738 File Offset: 0x00076938
		private ISettingsSection GetOrCreateSubGroupSection(string groupName, string subGroup)
		{
			OptionsStorage.SubGroupKey key = new OptionsStorage.SubGroupKey(groupName, subGroup);
			ISettingsSection sect;
			if (this.toSubGroupSection.TryGetValue(key, out sect))
			{
				return sect;
			}
			sect = this.GetOrCreateGroupSection(groupName).CreateSection("SubGroup");
			this.toSubGroupSection.Add(key, sect);
			sect.Attribute<string>("name", subGroup);
			return sect;
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x0007878C File Offset: 0x0007698C
		private ISettingsSection GetOrCreateOptionSection(string groupName, HexViewGroupOption option)
		{
			OptionsStorage.OptionKey key = new OptionsStorage.OptionKey(new OptionsStorage.SubGroupKey(groupName, option.Definition.SubGroup), option.OptionId);
			ISettingsSection sect;
			if (this.toOptionSection.TryGetValue(key, out sect))
			{
				return sect;
			}
			sect = this.GetOrCreateSubGroupSection(groupName, option.Definition.SubGroup).CreateSection("Option");
			this.toOptionSection.Add(key, sect);
			sect.Attribute<string>("name", option.OptionId);
			return sect;
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x00078808 File Offset: 0x00076A08
		public void Write(string groupName, HexViewGroupOption option)
		{
			if (groupName == null)
			{
				throw new ArgumentNullException("groupName");
			}
			if (option == null)
			{
				throw new ArgumentNullException("option");
			}
			if (!option.Definition.CanBeSaved)
			{
				return;
			}
			ISettingsSection sect = this.GetOrCreateOptionSection(groupName, option);
			string valueString;
			if (!this.TryGetValueString(option, out valueString))
			{
				return;
			}
			sect.Attribute<string>("value", valueString);
		}

		// Token: 0x04000B3B RID: 2875
		private static readonly Guid SETTINGS_GUID = new Guid("8A9E5743-F634-45CE-A841-E2275338DC28");

		// Token: 0x04000B3C RID: 2876
		private const string GroupName = "Group";

		// Token: 0x04000B3D RID: 2877
		private const string GroupNameAttr = "name";

		// Token: 0x04000B3E RID: 2878
		private const string SubGroupName = "SubGroup";

		// Token: 0x04000B3F RID: 2879
		private const string SubGroupNameAttr = "name";

		// Token: 0x04000B40 RID: 2880
		private const string OptionName = "Option";

		// Token: 0x04000B41 RID: 2881
		private const string OptionNameAttr = "name";

		// Token: 0x04000B42 RID: 2882
		private const string OptionValueAttr = "value";

		// Token: 0x04000B43 RID: 2883
		private readonly ISettingsSection settingsSection;

		// Token: 0x04000B44 RID: 2884
		private readonly Dictionary<string, ISettingsSection> toGroupSection;

		// Token: 0x04000B45 RID: 2885
		private readonly Dictionary<OptionsStorage.SubGroupKey, ISettingsSection> toSubGroupSection;

		// Token: 0x04000B46 RID: 2886
		private readonly Dictionary<OptionsStorage.OptionKey, ISettingsSection> toOptionSection;

		// Token: 0x02000A3F RID: 2623
		private readonly struct SubGroupKey : IEquatable<OptionsStorage.SubGroupKey>
		{
			// Token: 0x06004281 RID: 17025 RVA: 0x000F8C24 File Offset: 0x000F6E24
			public SubGroupKey(string groupName, string subGroup)
			{
				this.groupName = groupName;
				this.subGroup = subGroup;
			}

			// Token: 0x06004282 RID: 17026 RVA: 0x000F8C34 File Offset: 0x000F6E34
			public bool Equals(OptionsStorage.SubGroupKey other)
			{
				return StringComparer.Ordinal.Equals(this.groupName, other.groupName) && StringComparer.OrdinalIgnoreCase.Equals(this.subGroup, other.subGroup);
			}

			// Token: 0x06004283 RID: 17027 RVA: 0x000F8C66 File Offset: 0x000F6E66
			public override bool Equals(object obj)
			{
				return obj is OptionsStorage.SubGroupKey && this.Equals((OptionsStorage.SubGroupKey)obj);
			}

			// Token: 0x06004284 RID: 17028 RVA: 0x000F8C7E File Offset: 0x000F6E7E
			public override int GetHashCode()
			{
				return StringComparer.Ordinal.GetHashCode(this.groupName) ^ StringComparer.OrdinalIgnoreCase.GetHashCode(this.subGroup);
			}

			// Token: 0x06004285 RID: 17029 RVA: 0x000F8CA1 File Offset: 0x000F6EA1
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					"(",
					this.groupName,
					",",
					this.subGroup,
					")"
				});
			}

			// Token: 0x04001CCE RID: 7374
			private readonly string groupName;

			// Token: 0x04001CCF RID: 7375
			private readonly string subGroup;
		}

		// Token: 0x02000A40 RID: 2624
		private readonly struct OptionKey : IEquatable<OptionsStorage.OptionKey>
		{
			// Token: 0x06004286 RID: 17030 RVA: 0x000F8CD8 File Offset: 0x000F6ED8
			public OptionKey(OptionsStorage.SubGroupKey subGroupKey, string name)
			{
				this.subGroupKey = subGroupKey;
				this.name = name;
			}

			// Token: 0x06004287 RID: 17031 RVA: 0x000F8CE8 File Offset: 0x000F6EE8
			public bool Equals(OptionsStorage.OptionKey other)
			{
				return this.subGroupKey.Equals(other.subGroupKey) && StringComparer.Ordinal.Equals(this.name, other.name);
			}

			// Token: 0x06004288 RID: 17032 RVA: 0x000F8D15 File Offset: 0x000F6F15
			public override bool Equals(object obj)
			{
				return obj is OptionsStorage.OptionKey && this.Equals((OptionsStorage.OptionKey)obj);
			}

			// Token: 0x06004289 RID: 17033 RVA: 0x000F8D2D File Offset: 0x000F6F2D
			public override int GetHashCode()
			{
				return this.subGroupKey.GetHashCode() ^ StringComparer.Ordinal.GetHashCode(this.name);
			}

			// Token: 0x0600428A RID: 17034 RVA: 0x000F8D51 File Offset: 0x000F6F51
			public override string ToString()
			{
				return this.subGroupKey.ToString() + ": " + this.name;
			}

			// Token: 0x04001CD0 RID: 7376
			private readonly OptionsStorage.SubGroupKey subGroupKey;

			// Token: 0x04001CD1 RID: 7377
			private readonly string name;
		}
	}
}
