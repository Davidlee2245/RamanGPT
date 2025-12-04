using System;
using System.Globalization;
using System.Text;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000E5 RID: 229
	internal class XamlContextStack<T> where T : XamlFrame
	{
		// Token: 0x06000ACD RID: 2765 RVA: 0x0003CF2B File Offset: 0x0003BD2B
		public XamlContextStack(Func<T> creationDelegate)
		{
			this._creationDelegate = creationDelegate;
			this.Grow();
			this._depth = 0;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0003CF48 File Offset: 0x0003BD48
		public XamlContextStack(XamlContextStack<T> source, bool copy)
		{
			this._creationDelegate = source._creationDelegate;
			this._depth = source.Depth;
			if (!copy)
			{
				this._currentFrame = source.CurrentFrame;
				return;
			}
			T t = source.CurrentFrame;
			T t2 = default(T);
			while (t != null)
			{
				T t3 = (T)((object)t.Clone());
				if (this._currentFrame == null)
				{
					this._currentFrame = t3;
				}
				if (t2 != null)
				{
					t2.Previous = t3;
				}
				t2 = t3;
				t = (T)((object)t.Previous);
			}
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0003CFF0 File Offset: 0x0003BDF0
		private void Grow()
		{
			T currentFrame = this._currentFrame;
			this._currentFrame = this._creationDelegate();
			this._currentFrame.Previous = currentFrame;
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x0003D02B File Offset: 0x0003BE2B
		public T CurrentFrame
		{
			get
			{
				return this._currentFrame;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0003D033 File Offset: 0x0003BE33
		public T PreviousFrame
		{
			get
			{
				return (T)((object)this._currentFrame.Previous);
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x0003D04A File Offset: 0x0003BE4A
		public T PreviousPreviousFrame
		{
			get
			{
				return (T)((object)this._currentFrame.Previous.Previous);
			}
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0003D068 File Offset: 0x0003BE68
		public T GetFrame(int depth)
		{
			T t = this._currentFrame;
			while (t.Depth > depth)
			{
				t = (T)((object)t.Previous);
			}
			return t;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0003D0A0 File Offset: 0x0003BEA0
		public void PushScope()
		{
			if (this._recycledFrame == null)
			{
				this.Grow();
			}
			else
			{
				T currentFrame = this._currentFrame;
				this._currentFrame = this._recycledFrame;
				this._recycledFrame = (T)((object)this._recycledFrame.Previous);
				this._currentFrame.Previous = currentFrame;
			}
			this._depth++;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0003D114 File Offset: 0x0003BF14
		public void PopScope()
		{
			this._depth--;
			T currentFrame = this._currentFrame;
			this._currentFrame = (T)((object)this._currentFrame.Previous);
			currentFrame.Previous = this._recycledFrame;
			this._recycledFrame = currentFrame;
			currentFrame.Reset();
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x0003D179 File Offset: 0x0003BF79
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x0003D181 File Offset: 0x0003BF81
		public int Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0003D18A File Offset: 0x0003BF8A
		public void Trim()
		{
			this._recycledFrame = default(T);
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0003D198 File Offset: 0x0003BF98
		public string Frames
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				T currentFrame = this._currentFrame;
				stringBuilder.AppendLine("Stack: " + ((this._currentFrame == null) ? -1 : (this._currentFrame.Depth + 1)).ToString(CultureInfo.InvariantCulture) + " frames");
				this.ShowFrame(stringBuilder, this._currentFrame);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0003D20C File Offset: 0x0003C00C
		private void ShowFrame(StringBuilder sb, T iteratorFrame)
		{
			if (iteratorFrame == null)
			{
				return;
			}
			if (iteratorFrame.Previous != null)
			{
				this.ShowFrame(sb, (T)((object)iteratorFrame.Previous));
			}
			sb.AppendLine("  " + iteratorFrame.Depth.ToString() + " " + iteratorFrame.ToString());
		}

		// Token: 0x040004ED RID: 1261
		private int _depth;

		// Token: 0x040004EE RID: 1262
		private T _currentFrame;

		// Token: 0x040004EF RID: 1263
		private T _recycledFrame;

		// Token: 0x040004F0 RID: 1264
		private Func<T> _creationDelegate;
	}
}
