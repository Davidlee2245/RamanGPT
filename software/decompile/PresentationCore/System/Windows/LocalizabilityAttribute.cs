using System;
using System.ComponentModel;

namespace System.Windows
{
	// Token: 0x020003CE RID: 974
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public sealed class LocalizabilityAttribute : Attribute
	{
		// Token: 0x060028E5 RID: 10469 RVA: 0x00113D71 File Offset: 0x00112371
		public LocalizabilityAttribute(LocalizationCategory category)
		{
			if (category < LocalizationCategory.None || category > LocalizationCategory.NeverLocalize)
			{
				throw new InvalidEnumArgumentException("category", (int)category, typeof(LocalizationCategory));
			}
			this._category = category;
			this._readability = Readability.Readable;
			this._modifiability = Modifiability.Modifiable;
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060028E6 RID: 10470 RVA: 0x00113DAD File Offset: 0x001123AD
		public LocalizationCategory Category
		{
			get
			{
				return this._category;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060028E7 RID: 10471 RVA: 0x00113DB5 File Offset: 0x001123B5
		// (set) Token: 0x060028E8 RID: 10472 RVA: 0x00113DBD File Offset: 0x001123BD
		public Readability Readability
		{
			get
			{
				return this._readability;
			}
			set
			{
				if (value != Readability.Unreadable && value != Readability.Readable && value != Readability.Inherit)
				{
					throw new InvalidEnumArgumentException("Readability", (int)value, typeof(Readability));
				}
				this._readability = value;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x00113DE7 File Offset: 0x001123E7
		// (set) Token: 0x060028EA RID: 10474 RVA: 0x00113DEF File Offset: 0x001123EF
		public Modifiability Modifiability
		{
			get
			{
				return this._modifiability;
			}
			set
			{
				if (value != Modifiability.Unmodifiable && value != Modifiability.Modifiable && value != Modifiability.Inherit)
				{
					throw new InvalidEnumArgumentException("Modifiability", (int)value, typeof(Modifiability));
				}
				this._modifiability = value;
			}
		}

		// Token: 0x04001CD7 RID: 7383
		private LocalizationCategory _category;

		// Token: 0x04001CD8 RID: 7384
		private Readability _readability;

		// Token: 0x04001CD9 RID: 7385
		private Modifiability _modifiability;
	}
}
