using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200082E RID: 2094
	public class SingleKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x0600520B RID: 21003 RVA: 0x00194B2A File Offset: 0x0019312A
		public SingleKeyFrameCollection()
		{
			this._keyFrames = new List<SingleKeyFrame>(2);
		}

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x0600520C RID: 21004 RVA: 0x00194B3E File Offset: 0x0019313E
		public static SingleKeyFrameCollection Empty
		{
			get
			{
				if (SingleKeyFrameCollection.s_emptyCollection == null)
				{
					SingleKeyFrameCollection singleKeyFrameCollection = new SingleKeyFrameCollection();
					singleKeyFrameCollection._keyFrames = new List<SingleKeyFrame>(0);
					singleKeyFrameCollection.Freeze();
					SingleKeyFrameCollection.s_emptyCollection = singleKeyFrameCollection;
				}
				return SingleKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x0600520D RID: 21005 RVA: 0x00194B68 File Offset: 0x00193168
		public new SingleKeyFrameCollection Clone()
		{
			return (SingleKeyFrameCollection)base.Clone();
		}

		// Token: 0x0600520E RID: 21006 RVA: 0x00194B75 File Offset: 0x00193175
		protected override Freezable CreateInstanceCore()
		{
			return new SingleKeyFrameCollection();
		}

		// Token: 0x0600520F RID: 21007 RVA: 0x00194B7C File Offset: 0x0019317C
		protected override void CloneCore(Freezable sourceFreezable)
		{
			SingleKeyFrameCollection singleKeyFrameCollection = (SingleKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = singleKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<SingleKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				SingleKeyFrame singleKeyFrame = (SingleKeyFrame)singleKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(singleKeyFrame);
				base.OnFreezablePropertyChanged(null, singleKeyFrame);
			}
		}

		// Token: 0x06005210 RID: 21008 RVA: 0x00194BE8 File Offset: 0x001931E8
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			SingleKeyFrameCollection singleKeyFrameCollection = (SingleKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = singleKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<SingleKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				SingleKeyFrame singleKeyFrame = (SingleKeyFrame)singleKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(singleKeyFrame);
				base.OnFreezablePropertyChanged(null, singleKeyFrame);
			}
		}

		// Token: 0x06005211 RID: 21009 RVA: 0x00194C54 File Offset: 0x00193254
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			SingleKeyFrameCollection singleKeyFrameCollection = (SingleKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = singleKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<SingleKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				SingleKeyFrame singleKeyFrame = (SingleKeyFrame)singleKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(singleKeyFrame);
				base.OnFreezablePropertyChanged(null, singleKeyFrame);
			}
		}

		// Token: 0x06005212 RID: 21010 RVA: 0x00194CC0 File Offset: 0x001932C0
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			SingleKeyFrameCollection singleKeyFrameCollection = (SingleKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = singleKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<SingleKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				SingleKeyFrame singleKeyFrame = (SingleKeyFrame)singleKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(singleKeyFrame);
				base.OnFreezablePropertyChanged(null, singleKeyFrame);
			}
		}

		// Token: 0x06005213 RID: 21011 RVA: 0x00194D2C File Offset: 0x0019332C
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

		// Token: 0x06005214 RID: 21012 RVA: 0x00194D71 File Offset: 0x00193371
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06005215 RID: 21013 RVA: 0x00194D89 File Offset: 0x00193389
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06005216 RID: 21014 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06005217 RID: 21015 RVA: 0x00194D9C File Offset: 0x0019339C
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06005218 RID: 21016 RVA: 0x00194DAF File Offset: 0x001933AF
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06005219 RID: 21017 RVA: 0x00194DC4 File Offset: 0x001933C4
		public void CopyTo(SingleKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x0600521A RID: 21018 RVA: 0x00194DD9 File Offset: 0x001933D9
		int IList.Add(object keyFrame)
		{
			return this.Add((SingleKeyFrame)keyFrame);
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x00194DE7 File Offset: 0x001933E7
		public int Add(SingleKeyFrame keyFrame)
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

		// Token: 0x0600521C RID: 21020 RVA: 0x00194E24 File Offset: 0x00193424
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

		// Token: 0x0600521D RID: 21021 RVA: 0x00194E7F File Offset: 0x0019347F
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((SingleKeyFrame)keyFrame);
		}

		// Token: 0x0600521E RID: 21022 RVA: 0x00194E8D File Offset: 0x0019348D
		public bool Contains(SingleKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x0600521F RID: 21023 RVA: 0x00194EA1 File Offset: 0x001934A1
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((SingleKeyFrame)keyFrame);
		}

		// Token: 0x06005220 RID: 21024 RVA: 0x00194EAF File Offset: 0x001934AF
		public int IndexOf(SingleKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06005221 RID: 21025 RVA: 0x00194EC3 File Offset: 0x001934C3
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (SingleKeyFrame)keyFrame);
		}

		// Token: 0x06005222 RID: 21026 RVA: 0x00194ED2 File Offset: 0x001934D2
		public void Insert(int index, SingleKeyFrame keyFrame)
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

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06005223 RID: 21027 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06005224 RID: 21028 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06005225 RID: 21029 RVA: 0x00194F03 File Offset: 0x00193503
		void IList.Remove(object keyFrame)
		{
			this.Remove((SingleKeyFrame)keyFrame);
		}

		// Token: 0x06005226 RID: 21030 RVA: 0x00194F11 File Offset: 0x00193511
		public void Remove(SingleKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06005227 RID: 21031 RVA: 0x00194F42 File Offset: 0x00193542
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001154 RID: 4436
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (SingleKeyFrame)value;
			}
		}

		// Token: 0x17001155 RID: 4437
		public SingleKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "SingleKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002EE1 RID: 12001
		private List<SingleKeyFrame> _keyFrames;

		// Token: 0x04002EE2 RID: 12002
		private static SingleKeyFrameCollection s_emptyCollection;
	}
}
