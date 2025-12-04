using System;

namespace System.Windows.Input
{
	// Token: 0x020004CF RID: 1231
	internal class RawTextInputReport : InputReport
	{
		// Token: 0x060032B2 RID: 12978 RVA: 0x00134141 File Offset: 0x00132741
		public RawTextInputReport(PresentationSource inputSource, InputMode mode, int timestamp, bool isDeadCharacter, bool isSystemCharacter, bool isControlCharacter, char characterCode) : base(inputSource, InputType.Text, mode, timestamp)
		{
			this._isDeadCharacter = isDeadCharacter;
			this._isSystemCharacter = isSystemCharacter;
			this._isControlCharacter = isControlCharacter;
			this._characterCode = characterCode;
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060032B3 RID: 12979 RVA: 0x0013416D File Offset: 0x0013276D
		public bool IsDeadCharacter
		{
			get
			{
				return this._isDeadCharacter;
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060032B4 RID: 12980 RVA: 0x00134175 File Offset: 0x00132775
		public bool IsSystemCharacter
		{
			get
			{
				return this._isSystemCharacter;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060032B5 RID: 12981 RVA: 0x0013417D File Offset: 0x0013277D
		public bool IsControlCharacter
		{
			get
			{
				return this._isControlCharacter;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060032B6 RID: 12982 RVA: 0x00134185 File Offset: 0x00132785
		public char CharacterCode
		{
			get
			{
				return this._characterCode;
			}
		}

		// Token: 0x040020E0 RID: 8416
		private readonly bool _isDeadCharacter;

		// Token: 0x040020E1 RID: 8417
		private readonly bool _isSystemCharacter;

		// Token: 0x040020E2 RID: 8418
		private readonly bool _isControlCharacter;

		// Token: 0x040020E3 RID: 8419
		private readonly char _characterCode;
	}
}
