using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MS.Internal.Ink.GestureRecognition;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x020005BC RID: 1468
	public sealed class GestureRecognizer : DependencyObject, IDisposable
	{
		// Token: 0x06003A95 RID: 14997 RVA: 0x00151AA5 File Offset: 0x001500A5
		public GestureRecognizer() : this(new ApplicationGesture[1])
		{
		}

		// Token: 0x06003A96 RID: 14998 RVA: 0x00151AB3 File Offset: 0x001500B3
		public GestureRecognizer(IEnumerable<ApplicationGesture> enabledApplicationGestures)
		{
			this._nativeRecognizer = NativeRecognizer.CreateInstance();
			if (this._nativeRecognizer == null)
			{
				NativeRecognizer.GetApplicationGestureArrayAndVerify(enabledApplicationGestures);
				return;
			}
			this.SetEnabledGestures(enabledApplicationGestures);
		}

		// Token: 0x06003A97 RID: 14999 RVA: 0x00151AE0 File Offset: 0x001500E0
		public void SetEnabledGestures(IEnumerable<ApplicationGesture> applicationGestures)
		{
			base.VerifyAccess();
			this.VerifyDisposed();
			this.VerifyRecognizerAvailable();
			ApplicationGesture[] enabledGestures = this._nativeRecognizer.SetEnabledGestures(applicationGestures);
			this._enabledGestures = enabledGestures;
		}

		// Token: 0x06003A98 RID: 15000 RVA: 0x00151B13 File Offset: 0x00150113
		public ReadOnlyCollection<ApplicationGesture> GetEnabledGestures()
		{
			base.VerifyAccess();
			this.VerifyDisposed();
			this.VerifyRecognizerAvailable();
			if (this._enabledGestures == null)
			{
				this._enabledGestures = new ApplicationGesture[0];
			}
			return new ReadOnlyCollection<ApplicationGesture>(this._enabledGestures);
		}

		// Token: 0x06003A99 RID: 15001 RVA: 0x00151B46 File Offset: 0x00150146
		public ReadOnlyCollection<GestureRecognitionResult> Recognize(StrokeCollection strokes)
		{
			return this.RecognizeImpl(strokes);
		}

		// Token: 0x06003A9A RID: 15002 RVA: 0x00151B46 File Offset: 0x00150146
		internal ReadOnlyCollection<GestureRecognitionResult> CriticalRecognize(StrokeCollection strokes)
		{
			return this.RecognizeImpl(strokes);
		}

		// Token: 0x06003A9B RID: 15003 RVA: 0x00151B50 File Offset: 0x00150150
		private ReadOnlyCollection<GestureRecognitionResult> RecognizeImpl(StrokeCollection strokes)
		{
			if (strokes == null)
			{
				throw new ArgumentNullException("strokes");
			}
			if (strokes.Count > 2)
			{
				throw new ArgumentException(SR.Get("StrokeCollectionCountTooBig"), "strokes");
			}
			base.VerifyAccess();
			this.VerifyDisposed();
			this.VerifyRecognizerAvailable();
			return new ReadOnlyCollection<GestureRecognitionResult>(this._nativeRecognizer.Recognize(strokes));
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06003A9C RID: 15004 RVA: 0x00151BAC File Offset: 0x001501AC
		public bool IsRecognizerAvailable
		{
			get
			{
				base.VerifyAccess();
				this.VerifyDisposed();
				return this._nativeRecognizer != null;
			}
		}

		// Token: 0x06003A9D RID: 15005 RVA: 0x00151BC5 File Offset: 0x001501C5
		public void Dispose()
		{
			base.VerifyAccess();
			if (this._disposed)
			{
				return;
			}
			if (this._nativeRecognizer != null)
			{
				this._nativeRecognizer.Dispose();
				this._nativeRecognizer = null;
			}
			this._disposed = true;
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x00151BF7 File Offset: 0x001501F7
		private void VerifyRecognizerAvailable()
		{
			if (this._nativeRecognizer == null)
			{
				throw new InvalidOperationException(SR.Get("GestureRecognizerNotAvailable"));
			}
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x00151C11 File Offset: 0x00150211
		private void VerifyDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GestureRecognizer");
			}
		}

		// Token: 0x04002674 RID: 9844
		private ApplicationGesture[] _enabledGestures;

		// Token: 0x04002675 RID: 9845
		private NativeRecognizer _nativeRecognizer;

		// Token: 0x04002676 RID: 9846
		private bool _disposed;
	}
}
