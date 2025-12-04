using System;
using System.Linq;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Settings;

namespace dnSpy.Settings
{
	// Token: 0x020001E1 RID: 481
	internal sealed class SettingsSection : ISettingsSection, ISettingsSectionProvider
	{
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x00049C00 File Offset: 0x00047E00
		public string Name { get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x00049C08 File Offset: 0x00047E08
		[TupleElementNames(new string[]
		{
			"key",
			"value"
		})]
		public ValueTuple<string, string>[] Attributes
		{
			[return: TupleElementNames(new string[]
			{
				"key",
				"value"
			})]
			get
			{
				return this.sectionAttributes.Attributes;
			}
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x00049C15 File Offset: 0x00047E15
		public SettingsSection(string name)
		{
			this.Name = name;
			this.sectionAttributes = new SectionAttributes();
			this.settingsSectionProvider = new SettingsSectionProvider();
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x00049C3A File Offset: 0x00047E3A
		public ISettingsSection[] Sections
		{
			get
			{
				return this.settingsSectionProvider.Sections;
			}
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x00049C47 File Offset: 0x00047E47
		public ISettingsSection CreateSection(string name)
		{
			return this.settingsSectionProvider.CreateSection(name);
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x00049C55 File Offset: 0x00047E55
		public ISettingsSection GetOrCreateSection(string name)
		{
			return this.settingsSectionProvider.GetOrCreateSection(name);
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00049C63 File Offset: 0x00047E63
		public void RemoveSection(string name)
		{
			this.settingsSectionProvider.RemoveSection(name);
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00049C71 File Offset: 0x00047E71
		public void RemoveSection(ISettingsSection section)
		{
			this.settingsSectionProvider.RemoveSection(section);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00049C80 File Offset: 0x00047E80
		public ISettingsSection[] SectionsWithName(string name)
		{
			return (from a in this.Sections
			where StringComparer.Ordinal.Equals(name, a.Name)
			select a).ToArray<ISettingsSection>();
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00049CB8 File Offset: 0x00047EB8
		public ISettingsSection TryGetSection(string name)
		{
			return this.Sections.FirstOrDefault((ISettingsSection a) => StringComparer.Ordinal.Equals(name, a.Name));
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00049CE9 File Offset: 0x00047EE9
		public T Attribute<T>(string name)
		{
			return this.sectionAttributes.Attribute<T>(name);
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00049CF7 File Offset: 0x00047EF7
		public void Attribute<T>(string name, T value)
		{
			this.sectionAttributes.Attribute<T>(name, value);
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00049D06 File Offset: 0x00047F06
		public void RemoveAttribute(string name)
		{
			this.sectionAttributes.RemoveAttribute(name);
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x00049D14 File Offset: 0x00047F14
		public void CopyFrom(ISettingsSection section)
		{
			if (section == null)
			{
				throw new ArgumentNullException("section");
			}
			foreach (ValueTuple<string, string> attr in section.Attributes)
			{
				this.Attribute<string>(attr.Item1, attr.Item2);
			}
			foreach (ISettingsSection child in section.Sections)
			{
				this.CreateSection(child.Name).CopyFrom(child);
			}
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x00049D8C File Offset: 0x00047F8C
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x040006EE RID: 1774
		private readonly SectionAttributes sectionAttributes;

		// Token: 0x040006EF RID: 1775
		private readonly SettingsSectionProvider settingsSectionProvider;
	}
}
