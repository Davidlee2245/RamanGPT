using System;
using System.Globalization;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000210 RID: 528
	public class CultureSpecificCharacterBufferRange
	{
		// Token: 0x060019A7 RID: 6567 RVA: 0x000D33AB File Offset: 0x000D19AB
		public CultureSpecificCharacterBufferRange(CultureInfo culture, CharacterBufferRange characterBufferRange)
		{
			this._culture = culture;
			this._characterBufferRange = characterBufferRange;
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060019A8 RID: 6568 RVA: 0x000D33C1 File Offset: 0x000D19C1
		public CultureInfo CultureInfo
		{
			get
			{
				return this._culture;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060019A9 RID: 6569 RVA: 0x000D33C9 File Offset: 0x000D19C9
		public CharacterBufferRange CharacterBufferRange
		{
			get
			{
				return this._characterBufferRange;
			}
		}

		// Token: 0x04000FD1 RID: 4049
		private CultureInfo _culture;

		// Token: 0x04000FD2 RID: 4050
		private CharacterBufferRange _characterBufferRange;
	}
}
