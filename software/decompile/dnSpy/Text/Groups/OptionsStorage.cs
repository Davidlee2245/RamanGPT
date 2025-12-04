using System;
using System.Collections.Generic;
using System.ComponentModel;
using dnSpy.Contracts.Settings;

namespace dnSpy.Text.Groups
{
	// Token: 0x0200009D RID: 157
	internal sealed class OptionsStorage
	{
		// Token: 0x060005F6 RID: 1526 RVA: 0x0001AB34 File Offset: 0x00018D34
		public OptionsStorage(ISettingsService settingsService)
		{
			if (settingsService == null)
			{
				throw new ArgumentNullException("settingsService");
			}
			this.toGroupSection = new Dictionary<string, ISettingsSection>(StringComparer.Ordinal);
			this.toContentTypeSection = new Dictionary<OptionsStorage.ContentTypeKey, ISettingsSection>();
			this.toOptionSection = new Dictionary<OptionsStorage.OptionKey, ISettingsSection>();
			this.settingsSection = settingsService.GetOrCreateSection(OptionsStorage.SETTINGS_GUID);
			foreach (ISettingsSection groupSect in this.settingsSection.SectionsWithName("Group"))
			{
				string groupName = groupSect.Attribute<string>("name");
				if (groupName != null && !this.toGroupSection.ContainsKey(groupName))
				{
					this.toGroupSection[groupName] = groupSect;
					foreach (ISettingsSection ctSect in groupSect.SectionsWithName("ContentType"))
					{
						string contentType = ctSect.Attribute<string>("name");
						if (contentType != null)
						{
							OptionsStorage.ContentTypeKey key = new OptionsStorage.ContentTypeKey(groupName, contentType);
							if (!this.toContentTypeSection.ContainsKey(key))
							{
								this.toContentTypeSection[key] = ctSect;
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

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001ACB4 File Offset: 0x00018EB4
		public void InitializeOptions(string groupName, TextViewGroupOptionCollection collection)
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
			if (!this.toContentTypeSection.TryGetValue(new OptionsStorage.ContentTypeKey(groupName, collection.ContentType.TypeName), out ctSect))
			{
				return;
			}
			Dictionary<string, TextViewGroupOption> toOption = new Dictionary<string, TextViewGroupOption>(StringComparer.Ordinal);
			foreach (TextViewGroupOption option in collection.Options)
			{
				toOption[option.OptionId] = option;
			}
			foreach (ISettingsSection sect in ctSect.SectionsWithName("Option"))
			{
				string name = sect.Attribute<string>("name");
				if (name != null)
				{
					string textValue = sect.Attribute<string>("value");
					TextViewGroupOption option2;
					object value;
					if (textValue != null && toOption.TryGetValue(name, out option2) && option2.Definition.CanBeSaved && this.TryGetValue(option2, textValue, out value))
					{
						option2.Value = value;
					}
				}
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001ADD4 File Offset: 0x00018FD4
		private bool TryGetValue(TextViewGroupOption option, string textValue, out object value)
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

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001AE50 File Offset: 0x00019050
		private bool TryGetValueString(TextViewGroupOption option, out string valueString)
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

		// Token: 0x060005FA RID: 1530 RVA: 0x0001AEBC File Offset: 0x000190BC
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

		// Token: 0x060005FB RID: 1531 RVA: 0x0001AF08 File Offset: 0x00019108
		private ISettingsSection GetOrCreateContentTypeSection(string groupName, string contentType)
		{
			OptionsStorage.ContentTypeKey key = new OptionsStorage.ContentTypeKey(groupName, contentType);
			ISettingsSection sect;
			if (this.toContentTypeSection.TryGetValue(key, out sect))
			{
				return sect;
			}
			sect = this.GetOrCreateGroupSection(groupName).CreateSection("ContentType");
			this.toContentTypeSection.Add(key, sect);
			sect.Attribute<string>("name", contentType);
			return sect;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001AF5C File Offset: 0x0001915C
		private ISettingsSection GetOrCreateOptionSection(string groupName, TextViewGroupOption option)
		{
			OptionsStorage.OptionKey key = new OptionsStorage.OptionKey(new OptionsStorage.ContentTypeKey(groupName, option.Definition.ContentType), option.OptionId);
			ISettingsSection sect;
			if (this.toOptionSection.TryGetValue(key, out sect))
			{
				return sect;
			}
			sect = this.GetOrCreateContentTypeSection(groupName, option.Definition.ContentType).CreateSection("Option");
			this.toOptionSection.Add(key, sect);
			sect.Attribute<string>("name", option.OptionId);
			return sect;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001AFD8 File Offset: 0x000191D8
		public void Write(string groupName, TextViewGroupOption option)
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

		// Token: 0x040001B8 RID: 440
		private static readonly Guid SETTINGS_GUID = new Guid("BA10705F-F9A0-4CF6-B3A8-B0E4A76151A6");

		// Token: 0x040001B9 RID: 441
		private const string GroupName = "Group";

		// Token: 0x040001BA RID: 442
		private const string GroupNameAttr = "name";

		// Token: 0x040001BB RID: 443
		private const string ContentTypeName = "ContentType";

		// Token: 0x040001BC RID: 444
		private const string ContentTypeNameAttr = "name";

		// Token: 0x040001BD RID: 445
		private const string OptionName = "Option";

		// Token: 0x040001BE RID: 446
		private const string OptionNameAttr = "name";

		// Token: 0x040001BF RID: 447
		private const string OptionValueAttr = "value";

		// Token: 0x040001C0 RID: 448
		private readonly ISettingsSection settingsSection;

		// Token: 0x040001C1 RID: 449
		private readonly Dictionary<string, ISettingsSection> toGroupSection;

		// Token: 0x040001C2 RID: 450
		private readonly Dictionary<OptionsStorage.ContentTypeKey, ISettingsSection> toContentTypeSection;

		// Token: 0x040001C3 RID: 451
		private readonly Dictionary<OptionsStorage.OptionKey, ISettingsSection> toOptionSection;

		// Token: 0x020007B1 RID: 1969
		private readonly struct ContentTypeKey : IEquatable<OptionsStorage.ContentTypeKey>
		{
			// Token: 0x06003AEE RID: 15086 RVA: 0x000E46B9 File Offset: 0x000E28B9
			public ContentTypeKey(string groupName, string contentType)
			{
				this.groupName = groupName;
				this.contentType = contentType;
			}

			// Token: 0x06003AEF RID: 15087 RVA: 0x000E46C9 File Offset: 0x000E28C9
			public bool Equals(OptionsStorage.ContentTypeKey other)
			{
				return StringComparer.Ordinal.Equals(this.groupName, other.groupName) && StringComparer.OrdinalIgnoreCase.Equals(this.contentType, other.contentType);
			}

			// Token: 0x06003AF0 RID: 15088 RVA: 0x000E46FB File Offset: 0x000E28FB
			public override bool Equals(object obj)
			{
				return obj is OptionsStorage.ContentTypeKey && this.Equals((OptionsStorage.ContentTypeKey)obj);
			}

			// Token: 0x06003AF1 RID: 15089 RVA: 0x000E4713 File Offset: 0x000E2913
			public override int GetHashCode()
			{
				return StringComparer.Ordinal.GetHashCode(this.groupName) ^ StringComparer.OrdinalIgnoreCase.GetHashCode(this.contentType);
			}

			// Token: 0x06003AF2 RID: 15090 RVA: 0x000E4736 File Offset: 0x000E2936
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					"(",
					this.groupName,
					",",
					this.contentType,
					")"
				});
			}

			// Token: 0x040017CC RID: 6092
			private readonly string groupName;

			// Token: 0x040017CD RID: 6093
			private readonly string contentType;
		}

		// Token: 0x020007B2 RID: 1970
		private readonly struct OptionKey : IEquatable<OptionsStorage.OptionKey>
		{
			// Token: 0x06003AF3 RID: 15091 RVA: 0x000E476D File Offset: 0x000E296D
			public OptionKey(OptionsStorage.ContentTypeKey contentTypeKey, string name)
			{
				this.contentTypeKey = contentTypeKey;
				this.name = name;
			}

			// Token: 0x06003AF4 RID: 15092 RVA: 0x000E477D File Offset: 0x000E297D
			public bool Equals(OptionsStorage.OptionKey other)
			{
				return this.contentTypeKey.Equals(other.contentTypeKey) && StringComparer.Ordinal.Equals(this.name, other.name);
			}

			// Token: 0x06003AF5 RID: 15093 RVA: 0x000E47AA File Offset: 0x000E29AA
			public override bool Equals(object obj)
			{
				return obj is OptionsStorage.OptionKey && this.Equals((OptionsStorage.OptionKey)obj);
			}

			// Token: 0x06003AF6 RID: 15094 RVA: 0x000E47C2 File Offset: 0x000E29C2
			public override int GetHashCode()
			{
				return this.contentTypeKey.GetHashCode() ^ StringComparer.Ordinal.GetHashCode(this.name);
			}

			// Token: 0x06003AF7 RID: 15095 RVA: 0x000E47E6 File Offset: 0x000E29E6
			public override string ToString()
			{
				return this.contentTypeKey.ToString() + ": " + this.name;
			}

			// Token: 0x040017CE RID: 6094
			private readonly OptionsStorage.ContentTypeKey contentTypeKey;

			// Token: 0x040017CF RID: 6095
			private readonly string name;
		}
	}
}
