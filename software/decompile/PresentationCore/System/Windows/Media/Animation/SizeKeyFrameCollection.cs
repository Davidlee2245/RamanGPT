using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000834 RID: 2100
	public class SizeKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06005269 RID: 21097 RVA: 0x00196026 File Offset: 0x00194626
		public SizeKeyFrameCollection()
		{
			this._keyFrames = new List<SizeKeyFrame>(2);
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x0600526A RID: 21098 RVA: 0x0019603A File Offset: 0x0019463A
		public static SizeKeyFrameCollection Empty
		{
			get
			{
				if (SizeKeyFrameCollection.s_emptyCollection == null)
				{
					SizeKeyFrameCollection sizeKeyFrameCollection = new SizeKeyFrameCollection();
					sizeKeyFrameCollection._keyFrames = new List<SizeKeyFrame>(0);
					sizeKeyFrameCollection.Freeze();
					SizeKeyFrameCollection.s_emptyCollection = sizeKeyFrameCollection;
				}
				return SizeKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x0600526B RID: 21099 RVA: 0x00196064 File Offset: 0x00194664
		public new SizeKeyFrameCollection Clone()
		{
			return (SizeKeyFrameCollection)base.Clone();
		}

		// Token: 0x0600526C RID: 21100 RVA: 0x00196071 File Offset: 0x00194671
		protected override Freezable CreateInstanceCore()
		{
			return new SizeKeyFrameCollection();
		}

		// Token: 0x0600526D RID: 21101 RVA: 0x00196078 File Offset: 0x00194678
		protected override void CloneCore(Freezable sourceFreezable)
		{
			SizeKeyFrameCollection sizeKeyFrameCollection = (SizeKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = sizeKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<SizeKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				SizeKeyFrame sizeKeyFrame = (SizeKeyFrame)sizeKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(sizeKeyFrame);
				base.OnFreezablePropertyChanged(null, sizeKeyFrame);
			}
		}

		// Token: 0x0600526E RID: 21102 RVA: 0x001960E4 File Offset: 0x001946E4
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			SizeKeyFrameCollection sizeKeyFrameCollection = (SizeKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = sizeKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<SizeKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				SizeKeyFrame sizeKeyFrame = (SizeKeyFrame)sizeKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(sizeKeyFrame);
				base.OnFreezablePropertyChanged(null, sizeKeyFrame);
			}
		}

		// Token: 0x0600526F RID: 21103 RVA: 0x00196150 File Offset: 0x00194750
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			SizeKeyFrameCollection sizeKeyFrameCollection = (SizeKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = sizeKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<SizeKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				SizeKeyFrame sizeKeyFrame = (SizeKeyFrame)sizeKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(sizeKeyFrame);
				base.OnFreezablePropertyChanged(null, sizeKeyFrame);
			}
		}

		// Token: 0x06005270 RID: 21104 RVA: 0x001961BC File Offset: 0x001947BC
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			SizeKeyFrameCollection sizeKeyFrameCollection = (SizeKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = sizeKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<SizeKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				SizeKeyFrame sizeKeyFrame = (SizeKeyFrame)sizeKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(sizeKeyFrame);
				base.OnFreezablePropertyChanged(null, sizeKeyFrame);
			}
		}

		// Token: 0x06005271 RID: 21105 RVA: 0x00196228 File Offset: 0x00194828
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

		// Token: 0x06005272 RID: 21106 RVA: 0x0019626D File Offset: 0x0019486D
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06005273 RID: 21107 RVA: 0x00196285 File Offset: 0x00194885
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06005274 RID: 21108 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06005275 RID: 21109 RVA: 0x00196298 File Offset: 0x00194898
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06005276 RID: 21110 RVA: 0x001962AB File Offset: 0x001948AB
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06005277 RID: 21111 RVA: 0x001962C0 File Offset: 0x001948C0
		public void CopyTo(SizeKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06005278 RID: 21112 RVA: 0x001962D5 File Offset: 0x001948D5
		int IList.Add(object keyFrame)
		{
			return this.Add((SizeKeyFrame)keyFrame);
		}

		// Token: 0x06005279 RID: 21113 RVA: 0x001962E3 File Offset: 0x001948E3
		public int Add(SizeKeyFrame keyFrame)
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

		// Token: 0x0600527A RID: 21114 RVA: 0x00196320 File Offset: 0x00194920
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

		// Token: 0x0600527B RID: 21115 RVA: 0x0019637B File Offset: 0x0019497B
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((SizeKeyFrame)keyFrame);
		}

		// Token: 0x0600527C RID: 21116 RVA: 0x00196389 File Offset: 0x00194989
		public bool Contains(SizeKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x0600527D RID: 21117 RVA: 0x0019639D File Offset: 0x0019499D
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((SizeKeyFrame)keyFrame);
		}

		// Token: 0x0600527E RID: 21118 RVA: 0x001963AB File Offset: 0x001949AB
		public int IndexOf(SizeKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x0600527F RID: 21119 RVA: 0x001963BF File Offset: 0x001949BF
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (SizeKeyFrame)keyFrame);
		}

		// Token: 0x06005280 RID: 21120 RVA: 0x001963CE File Offset: 0x001949CE
		public void Insert(int index, SizeKeyFrame keyFrame)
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

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06005281 RID: 21121 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06005282 RID: 21122 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06005283 RID: 21123 RVA: 0x001963FF File Offset: 0x001949FF
		void IList.Remove(object keyFrame)
		{
			this.Remove((SizeKeyFrame)keyFrame);
		}

		// Token: 0x06005284 RID: 21124 RVA: 0x0019640D File Offset: 0x00194A0D
		public void Remove(SizeKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06005285 RID: 21125 RVA: 0x0019643E File Offset: 0x00194A3E
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001168 RID: 4456
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (SizeKeyFrame)value;
			}
		}

		// Token: 0x17001169 RID: 4457
		public SizeKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "SizeKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002EF2 RID: 12018
		private List<SizeKeyFrame> _keyFrames;

		// Token: 0x04002EF3 RID: 12019
		private static SizeKeyFrameCollection s_emptyCollection;
	}
}
