using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using dnSpy.Contracts.Controls;

namespace dnSpy.Controls
{
	// Token: 0x020006D0 RID: 1744
	[Export(typeof(IWpfFocusService))]
	internal sealed class WpfFocusService : IWpfFocusService
	{
		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x060034AF RID: 13487 RVA: 0x000D2F82 File Offset: 0x000D1182
		public bool CanFocus
		{
			get
			{
				return this.checkers.All((Lazy<IWpfFocusChecker> a) => a.Value.CanFocus);
			}
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x000D2FAE File Offset: 0x000D11AE
		[ImportingConstructor]
		private WpfFocusService([ImportMany] IEnumerable<Lazy<IWpfFocusChecker>> checkers)
		{
			this.checkers = checkers.ToArray<Lazy<IWpfFocusChecker>>();
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x000D2FC2 File Offset: 0x000D11C2
		public void Focus(IInputElement element)
		{
			if (element == null || !element.Focusable)
			{
				return;
			}
			if (this.CanFocus)
			{
				element.Focus();
			}
		}

		// Token: 0x0400147D RID: 5245
		private readonly Lazy<IWpfFocusChecker>[] checkers;
	}
}
