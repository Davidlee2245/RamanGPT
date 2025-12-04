using System;
using System.Windows.Input;
using MS.Internal.PresentationCore;

namespace System.Windows.Interop
{
	// Token: 0x0200059B RID: 1435
	internal class HwndSourceKeyboardInputSite : IKeyboardInputSite
	{
		// Token: 0x06003936 RID: 14646 RVA: 0x0014DD28 File Offset: 0x0014C328
		public HwndSourceKeyboardInputSite(HwndSource source, IKeyboardInputSink sink)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (sink == null)
			{
				throw new ArgumentNullException("sink");
			}
			if (!(sink is UIElement))
			{
				throw new ArgumentException(SR.Get("KeyboardSinkMustBeAnElement"), "sink");
			}
			this._source = source;
			this._sink = sink;
			this._sink.KeyboardInputSite = this;
			this._sinkElement = (sink as UIElement);
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x0014DD9A File Offset: 0x0014C39A
		void IKeyboardInputSite.Unregister()
		{
			this.CriticalUnregister();
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x0014DDA2 File Offset: 0x0014C3A2
		internal void CriticalUnregister()
		{
			if (this._source != null && this._sink != null)
			{
				this._source.CriticalUnregisterKeyboardInputSink(this);
				this._sink.KeyboardInputSite = null;
			}
			this._source = null;
			this._sink = null;
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06003939 RID: 14649 RVA: 0x0014DDDA File Offset: 0x0014C3DA
		IKeyboardInputSink IKeyboardInputSite.Sink
		{
			get
			{
				return this._sink;
			}
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x0014DDE4 File Offset: 0x0014C3E4
		bool IKeyboardInputSite.OnNoMoreTabStops(TraversalRequest request)
		{
			bool result = false;
			if (this._sinkElement != null)
			{
				result = this._sinkElement.MoveFocus(request);
			}
			return result;
		}

		// Token: 0x040025F7 RID: 9719
		private HwndSource _source;

		// Token: 0x040025F8 RID: 9720
		private IKeyboardInputSink _sink;

		// Token: 0x040025F9 RID: 9721
		private UIElement _sinkElement;
	}
}
