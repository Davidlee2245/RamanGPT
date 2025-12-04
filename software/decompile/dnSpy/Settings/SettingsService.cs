using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings;

namespace dnSpy.Settings
{
	// Token: 0x020001E3 RID: 483
	[Export]
	[Export(typeof(ISettingsService))]
	internal class SettingsService : ISettingsService
	{
		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x00049FD4 File Offset: 0x000481D4
		public ISettingsSection[] Sections
		{
			get
			{
				return this.sections.Values.ToArray<ISettingsSection>();
			}
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x00049FE6 File Offset: 0x000481E6
		protected SettingsService()
		{
			this.lockObj = new object();
			this.sections = new Dictionary<string, ISettingsSection>(StringComparer.Ordinal);
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0004A00C File Offset: 0x0004820C
		protected void Reset()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				this.sections.Clear();
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0004A054 File Offset: 0x00048254
		public ISettingsSection GetOrCreateSection(Guid guid)
		{
			if (guid == Guid.Empty)
			{
				throw new ArgumentOutOfRangeException("guid");
			}
			string name = guid.ToString();
			object obj = this.lockObj;
			ISettingsSection result;
			lock (obj)
			{
				ISettingsSection section;
				if (this.sections.TryGetValue(name, out section))
				{
					result = section;
				}
				else
				{
					section = new SettingsSection(name);
					this.sections[name] = section;
					result = section;
				}
			}
			return result;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0004A0E4 File Offset: 0x000482E4
		public void RemoveSection(Guid guid)
		{
			if (guid == Guid.Empty)
			{
				throw new ArgumentOutOfRangeException("guid");
			}
			string name = guid.ToString();
			object obj = this.lockObj;
			lock (obj)
			{
				this.sections.Remove(name);
			}
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0004A154 File Offset: 0x00048354
		public void RemoveSection(ISettingsSection section)
		{
			if (section == null)
			{
				throw new ArgumentNullException("section");
			}
			object obj = this.lockObj;
			lock (obj)
			{
				ISettingsSection other;
				if (this.sections.TryGetValue(section.Name, out other) && other == section)
				{
					this.sections.Remove(section.Name);
				}
			}
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0004A1CC File Offset: 0x000483CC
		public ISettingsSection RecreateSection(Guid guid)
		{
			if (guid == Guid.Empty)
			{
				throw new ArgumentOutOfRangeException("guid");
			}
			object obj = this.lockObj;
			ISettingsSection orCreateSection;
			lock (obj)
			{
				this.RemoveSection(guid);
				orCreateSection = this.GetOrCreateSection(guid);
			}
			return orCreateSection;
		}

		// Token: 0x040006F3 RID: 1779
		private readonly object lockObj;

		// Token: 0x040006F4 RID: 1780
		private readonly Dictionary<string, ISettingsSection> sections;
	}
}
