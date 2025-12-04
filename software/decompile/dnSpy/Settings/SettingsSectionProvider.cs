using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Settings;

namespace dnSpy.Settings
{
	// Token: 0x020001E2 RID: 482
	internal sealed class SettingsSectionProvider
	{
		// Token: 0x060010A3 RID: 4259 RVA: 0x00049D94 File Offset: 0x00047F94
		public SettingsSectionProvider()
		{
			this.lockObj = new object();
			this.sections = new List<ISettingsSection>();
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x00049DB4 File Offset: 0x00047FB4
		public ISettingsSection[] Sections
		{
			get
			{
				object obj = this.lockObj;
				ISettingsSection[] result;
				lock (obj)
				{
					result = this.sections.ToArray();
				}
				return result;
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x00049DFC File Offset: 0x00047FFC
		public ISettingsSection CreateSection(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			SettingsSection section = new SettingsSection(name);
			object obj = this.lockObj;
			lock (obj)
			{
				this.sections.Add(section);
			}
			return section;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00049E58 File Offset: 0x00048058
		public ISettingsSection GetOrCreateSection(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = this.lockObj;
			ISettingsSection section;
			lock (obj)
			{
				section = this.sections.FirstOrDefault((ISettingsSection a) => StringComparer.Ordinal.Equals(name, a.Name));
				if (section != null)
				{
					return section;
				}
				this.sections.Add(section = new SettingsSection(name));
			}
			return section;
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00049EF0 File Offset: 0x000480F0
		public void RemoveSection(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = this.lockObj;
			lock (obj)
			{
				for (int i = this.sections.Count - 1; i >= 0; i--)
				{
					if (StringComparer.Ordinal.Equals(name, this.sections[i].Name))
					{
						this.sections.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x00049F7C File Offset: 0x0004817C
		public void RemoveSection(ISettingsSection section)
		{
			if (section == null)
			{
				throw new ArgumentNullException("section");
			}
			object obj = this.lockObj;
			lock (obj)
			{
				this.sections.Remove(section);
			}
		}

		// Token: 0x040006F1 RID: 1777
		private readonly object lockObj;

		// Token: 0x040006F2 RID: 1778
		private readonly List<ISettingsSection> sections;
	}
}
