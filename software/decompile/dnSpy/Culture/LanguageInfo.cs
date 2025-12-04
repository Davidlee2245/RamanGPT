using System;
using System.Globalization;
using dnSpy.Properties;

namespace dnSpy.Culture
{
	// Token: 0x020006BA RID: 1722
	internal sealed class LanguageInfo : IEquatable<LanguageInfo>
	{
		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x0600341E RID: 13342 RVA: 0x000D0A1A File Offset: 0x000CEC1A
		public LanguageType Type { get; }

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x0600341F RID: 13343 RVA: 0x000D0A22 File Offset: 0x000CEC22
		public CultureInfo CultureInfo { get; }

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06003420 RID: 13344 RVA: 0x000D0A2A File Offset: 0x000CEC2A
		public string UIName
		{
			get
			{
				return this.ToString();
			}
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x000D0A32 File Offset: 0x000CEC32
		public static LanguageInfo CreateSystemLanguage()
		{
			return new LanguageInfo(LanguageType.SystemLanguage);
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x000D0A3A File Offset: 0x000CEC3A
		public static LanguageInfo Create(CultureInfo cultureInfo)
		{
			if (cultureInfo == null)
			{
				throw new ArgumentNullException("cultureInfo");
			}
			return new LanguageInfo(cultureInfo);
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x000D0A50 File Offset: 0x000CEC50
		private LanguageInfo(LanguageType type)
		{
			this.Type = type;
			this.CultureInfo = null;
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x000D0A66 File Offset: 0x000CEC66
		private LanguageInfo(CultureInfo cultureInfo)
		{
			this.Type = 1;
			this.CultureInfo = cultureInfo;
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x000D0A7C File Offset: 0x000CEC7C
		public bool Equals(LanguageInfo other)
		{
			return other != null && this.Type == other.Type && (this.Type != LanguageType.CultureInfo || object.Equals(this.CultureInfo, other.CultureInfo));
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x000D0AAF File Offset: 0x000CECAF
		public override bool Equals(object obj)
		{
			return this.Equals(obj as LanguageInfo);
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x000D0AC0 File Offset: 0x000CECC0
		public override int GetHashCode()
		{
			LanguageType type = this.Type;
			if (type == LanguageType.SystemLanguage)
			{
				return 1776081064;
			}
			if (type != LanguageType.CultureInfo)
			{
				throw new InvalidOperationException();
			}
			CultureInfo cultureInfo = this.CultureInfo;
			if (cultureInfo == null)
			{
				return 0;
			}
			return cultureInfo.GetHashCode();
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x000D0AFC File Offset: 0x000CECFC
		public override string ToString()
		{
			LanguageType type = this.Type;
			if (type == LanguageType.SystemLanguage)
			{
				return dnSpy_Resources.Language_OperatingSystemLanguage;
			}
			if (type != LanguageType.CultureInfo)
			{
				throw new InvalidOperationException();
			}
			CultureInfo cultureInfo = this.CultureInfo;
			return ((cultureInfo != null) ? cultureInfo.NativeName : null) ?? "???";
		}
	}
}
