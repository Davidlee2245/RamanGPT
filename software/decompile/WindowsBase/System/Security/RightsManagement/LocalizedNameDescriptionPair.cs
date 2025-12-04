using System;

namespace System.Security.RightsManagement
{
	// Token: 0x0200010D RID: 269
	public class LocalizedNameDescriptionPair
	{
		// Token: 0x060008D4 RID: 2260 RVA: 0x0004332A File Offset: 0x0004192A
		public LocalizedNameDescriptionPair(string name, string description)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			this._name = name;
			this._description = description;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0004335C File Offset: 0x0004195C
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00043364 File Offset: 0x00041964
		public string Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0004336C File Offset: 0x0004196C
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != base.GetType())
			{
				return false;
			}
			LocalizedNameDescriptionPair localizedNameDescriptionPair = obj as LocalizedNameDescriptionPair;
			return string.CompareOrdinal(localizedNameDescriptionPair.Name, this.Name) == 0 && string.CompareOrdinal(localizedNameDescriptionPair.Description, this.Description) == 0;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x000433C1 File Offset: 0x000419C1
		public override int GetHashCode()
		{
			return this.Name.GetHashCode() ^ this.Description.GetHashCode();
		}

		// Token: 0x040010A4 RID: 4260
		private string _name;

		// Token: 0x040010A5 RID: 4261
		private string _description;
	}
}
