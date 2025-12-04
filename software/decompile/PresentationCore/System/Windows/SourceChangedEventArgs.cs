using System;
using MS.Internal;

namespace System.Windows
{
	// Token: 0x0200045D RID: 1117
	public sealed class SourceChangedEventArgs : RoutedEventArgs
	{
		// Token: 0x06002F7C RID: 12156 RVA: 0x0012A797 File Offset: 0x00128D97
		public SourceChangedEventArgs(PresentationSource oldSource, PresentationSource newSource) : this(oldSource, newSource, null, null)
		{
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x0012A7A3 File Offset: 0x00128DA3
		public SourceChangedEventArgs(PresentationSource oldSource, PresentationSource newSource, IInputElement element, IInputElement oldParent)
		{
			this._oldSource = new SecurityCriticalData<PresentationSource>(oldSource);
			this._newSource = new SecurityCriticalData<PresentationSource>(newSource);
			this._element = element;
			this._oldParent = oldParent;
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002F7E RID: 12158 RVA: 0x0012A7D2 File Offset: 0x00128DD2
		public PresentationSource OldSource
		{
			get
			{
				return this._oldSource.Value;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002F7F RID: 12159 RVA: 0x0012A7DF File Offset: 0x00128DDF
		public PresentationSource NewSource
		{
			get
			{
				return this._newSource.Value;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06002F80 RID: 12160 RVA: 0x0012A7EC File Offset: 0x00128DEC
		public IInputElement Element
		{
			get
			{
				return this._element;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x0012A7F4 File Offset: 0x00128DF4
		public IInputElement OldParent
		{
			get
			{
				return this._oldParent;
			}
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x0012A7FC File Offset: 0x00128DFC
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((SourceChangedEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001F0B RID: 7947
		private SecurityCriticalData<PresentationSource> _oldSource;

		// Token: 0x04001F0C RID: 7948
		private SecurityCriticalData<PresentationSource> _newSource;

		// Token: 0x04001F0D RID: 7949
		private IInputElement _element;

		// Token: 0x04001F0E RID: 7950
		private IInputElement _oldParent;
	}
}
