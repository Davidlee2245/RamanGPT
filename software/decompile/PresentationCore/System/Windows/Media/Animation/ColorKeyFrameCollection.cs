using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007A9 RID: 1961
	public class ColorKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004BA7 RID: 19367 RVA: 0x00182A82 File Offset: 0x00181082
		public ColorKeyFrameCollection()
		{
			this._keyFrames = new List<ColorKeyFrame>(2);
		}

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x06004BA8 RID: 19368 RVA: 0x00182A96 File Offset: 0x00181096
		public static ColorKeyFrameCollection Empty
		{
			get
			{
				if (ColorKeyFrameCollection.s_emptyCollection == null)
				{
					ColorKeyFrameCollection colorKeyFrameCollection = new ColorKeyFrameCollection();
					colorKeyFrameCollection._keyFrames = new List<ColorKeyFrame>(0);
					colorKeyFrameCollection.Freeze();
					ColorKeyFrameCollection.s_emptyCollection = colorKeyFrameCollection;
				}
				return ColorKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004BA9 RID: 19369 RVA: 0x00182AC0 File Offset: 0x001810C0
		public new ColorKeyFrameCollection Clone()
		{
			return (ColorKeyFrameCollection)base.Clone();
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x00182ACD File Offset: 0x001810CD
		protected override Freezable CreateInstanceCore()
		{
			return new ColorKeyFrameCollection();
		}

		// Token: 0x06004BAB RID: 19371 RVA: 0x00182AD4 File Offset: 0x001810D4
		protected override void CloneCore(Freezable sourceFreezable)
		{
			ColorKeyFrameCollection colorKeyFrameCollection = (ColorKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = colorKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ColorKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ColorKeyFrame colorKeyFrame = (ColorKeyFrame)colorKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(colorKeyFrame);
				base.OnFreezablePropertyChanged(null, colorKeyFrame);
			}
		}

		// Token: 0x06004BAC RID: 19372 RVA: 0x00182B40 File Offset: 0x00181140
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			ColorKeyFrameCollection colorKeyFrameCollection = (ColorKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = colorKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ColorKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ColorKeyFrame colorKeyFrame = (ColorKeyFrame)colorKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(colorKeyFrame);
				base.OnFreezablePropertyChanged(null, colorKeyFrame);
			}
		}

		// Token: 0x06004BAD RID: 19373 RVA: 0x00182BAC File Offset: 0x001811AC
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			ColorKeyFrameCollection colorKeyFrameCollection = (ColorKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = colorKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ColorKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ColorKeyFrame colorKeyFrame = (ColorKeyFrame)colorKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(colorKeyFrame);
				base.OnFreezablePropertyChanged(null, colorKeyFrame);
			}
		}

		// Token: 0x06004BAE RID: 19374 RVA: 0x00182C18 File Offset: 0x00181218
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			ColorKeyFrameCollection colorKeyFrameCollection = (ColorKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = colorKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ColorKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ColorKeyFrame colorKeyFrame = (ColorKeyFrame)colorKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(colorKeyFrame);
				base.OnFreezablePropertyChanged(null, colorKeyFrame);
			}
		}

		// Token: 0x06004BAF RID: 19375 RVA: 0x00182C84 File Offset: 0x00181284
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking);
			int num = 0;
			while (num < this._keyFrames.Count && flag)
			{
				flag &= Freezable.Freeze(this._keyFrames[num], isChecking);
				num++;
			}
			return flag;
		}

		// Token: 0x06004BB0 RID: 19376 RVA: 0x00182CC9 File Offset: 0x001812C9
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x06004BB1 RID: 19377 RVA: 0x00182CE1 File Offset: 0x001812E1
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x06004BB2 RID: 19378 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06004BB3 RID: 19379 RVA: 0x00182CF4 File Offset: 0x001812F4
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004BB4 RID: 19380 RVA: 0x00182D07 File Offset: 0x00181307
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004BB5 RID: 19381 RVA: 0x00182D1C File Offset: 0x0018131C
		public void CopyTo(ColorKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004BB6 RID: 19382 RVA: 0x00182D31 File Offset: 0x00181331
		int IList.Add(object keyFrame)
		{
			return this.Add((ColorKeyFrame)keyFrame);
		}

		// Token: 0x06004BB7 RID: 19383 RVA: 0x00182D3F File Offset: 0x0018133F
		public int Add(ColorKeyFrame keyFrame)
		{
			if (keyFrame == null)
			{
				throw new ArgumentNullException("keyFrame");
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, keyFrame);
			this._keyFrames.Add(keyFrame);
			base.WritePostscript();
			return this._keyFrames.Count - 1;
		}

		// Token: 0x06004BB8 RID: 19384 RVA: 0x00182D7C File Offset: 0x0018137C
		public void Clear()
		{
			base.WritePreamble();
			if (this._keyFrames.Count > 0)
			{
				for (int i = 0; i < this._keyFrames.Count; i++)
				{
					base.OnFreezablePropertyChanged(this._keyFrames[i], null);
				}
				this._keyFrames.Clear();
				base.WritePostscript();
			}
		}

		// Token: 0x06004BB9 RID: 19385 RVA: 0x00182DD7 File Offset: 0x001813D7
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((ColorKeyFrame)keyFrame);
		}

		// Token: 0x06004BBA RID: 19386 RVA: 0x00182DE5 File Offset: 0x001813E5
		public bool Contains(ColorKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004BBB RID: 19387 RVA: 0x00182DF9 File Offset: 0x001813F9
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((ColorKeyFrame)keyFrame);
		}

		// Token: 0x06004BBC RID: 19388 RVA: 0x00182E07 File Offset: 0x00181407
		public int IndexOf(ColorKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004BBD RID: 19389 RVA: 0x00182E1B File Offset: 0x0018141B
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (ColorKeyFrame)keyFrame);
		}

		// Token: 0x06004BBE RID: 19390 RVA: 0x00182E2A File Offset: 0x0018142A
		public void Insert(int index, ColorKeyFrame keyFrame)
		{
			if (keyFrame == null)
			{
				throw new ArgumentNullException("keyFrame");
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, keyFrame);
			this._keyFrames.Insert(index, keyFrame);
			base.WritePostscript();
		}

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x06004BBF RID: 19391 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x06004BC0 RID: 19392 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004BC1 RID: 19393 RVA: 0x00182E5B File Offset: 0x0018145B
		void IList.Remove(object keyFrame)
		{
			this.Remove((ColorKeyFrame)keyFrame);
		}

		// Token: 0x06004BC2 RID: 19394 RVA: 0x00182E69 File Offset: 0x00181469
		public void Remove(ColorKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004BC3 RID: 19395 RVA: 0x00182E9A File Offset: 0x0018149A
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001028 RID: 4136
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (ColorKeyFrame)value;
			}
		}

		// Token: 0x17001029 RID: 4137
		public ColorKeyFrame this[int index]
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "ColorKeyFrameCollection[{0}]", index));
				}
				base.WritePreamble();
				if (value != this._keyFrames[index])
				{
					base.OnFreezablePropertyChanged(this._keyFrames[index], value);
					this._keyFrames[index] = value;
					base.WritePostscript();
				}
			}
		}

		// Token: 0x04002DFA RID: 11770
		private List<ColorKeyFrame> _keyFrames;

		// Token: 0x04002DFB RID: 11771
		private static ColorKeyFrameCollection s_emptyCollection;
	}
}
