using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000847 RID: 2119
	public class StringKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06005332 RID: 21298 RVA: 0x00197D4A File Offset: 0x0019634A
		public StringKeyFrameCollection()
		{
			this._keyFrames = new List<StringKeyFrame>(2);
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06005333 RID: 21299 RVA: 0x00197D5E File Offset: 0x0019635E
		public static StringKeyFrameCollection Empty
		{
			get
			{
				if (StringKeyFrameCollection.s_emptyCollection == null)
				{
					StringKeyFrameCollection stringKeyFrameCollection = new StringKeyFrameCollection();
					stringKeyFrameCollection._keyFrames = new List<StringKeyFrame>(0);
					stringKeyFrameCollection.Freeze();
					StringKeyFrameCollection.s_emptyCollection = stringKeyFrameCollection;
				}
				return StringKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06005334 RID: 21300 RVA: 0x00197D88 File Offset: 0x00196388
		public new StringKeyFrameCollection Clone()
		{
			return (StringKeyFrameCollection)base.Clone();
		}

		// Token: 0x06005335 RID: 21301 RVA: 0x00197D95 File Offset: 0x00196395
		protected override Freezable CreateInstanceCore()
		{
			return new StringKeyFrameCollection();
		}

		// Token: 0x06005336 RID: 21302 RVA: 0x00197D9C File Offset: 0x0019639C
		protected override void CloneCore(Freezable sourceFreezable)
		{
			StringKeyFrameCollection stringKeyFrameCollection = (StringKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = stringKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<StringKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				StringKeyFrame stringKeyFrame = (StringKeyFrame)stringKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(stringKeyFrame);
				base.OnFreezablePropertyChanged(null, stringKeyFrame);
			}
		}

		// Token: 0x06005337 RID: 21303 RVA: 0x00197E08 File Offset: 0x00196408
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			StringKeyFrameCollection stringKeyFrameCollection = (StringKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = stringKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<StringKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				StringKeyFrame stringKeyFrame = (StringKeyFrame)stringKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(stringKeyFrame);
				base.OnFreezablePropertyChanged(null, stringKeyFrame);
			}
		}

		// Token: 0x06005338 RID: 21304 RVA: 0x00197E74 File Offset: 0x00196474
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			StringKeyFrameCollection stringKeyFrameCollection = (StringKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = stringKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<StringKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				StringKeyFrame stringKeyFrame = (StringKeyFrame)stringKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(stringKeyFrame);
				base.OnFreezablePropertyChanged(null, stringKeyFrame);
			}
		}

		// Token: 0x06005339 RID: 21305 RVA: 0x00197EE0 File Offset: 0x001964E0
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			StringKeyFrameCollection stringKeyFrameCollection = (StringKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = stringKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<StringKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				StringKeyFrame stringKeyFrame = (StringKeyFrame)stringKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(stringKeyFrame);
				base.OnFreezablePropertyChanged(null, stringKeyFrame);
			}
		}

		// Token: 0x0600533A RID: 21306 RVA: 0x00197F4C File Offset: 0x0019654C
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

		// Token: 0x0600533B RID: 21307 RVA: 0x00197F91 File Offset: 0x00196591
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x0600533C RID: 21308 RVA: 0x00197FA9 File Offset: 0x001965A9
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x0600533D RID: 21309 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x0600533E RID: 21310 RVA: 0x00197FBC File Offset: 0x001965BC
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x0600533F RID: 21311 RVA: 0x00197FCF File Offset: 0x001965CF
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06005340 RID: 21312 RVA: 0x00197FE4 File Offset: 0x001965E4
		public void CopyTo(StringKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06005341 RID: 21313 RVA: 0x00197FF9 File Offset: 0x001965F9
		int IList.Add(object keyFrame)
		{
			return this.Add((StringKeyFrame)keyFrame);
		}

		// Token: 0x06005342 RID: 21314 RVA: 0x00198007 File Offset: 0x00196607
		public int Add(StringKeyFrame keyFrame)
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

		// Token: 0x06005343 RID: 21315 RVA: 0x00198044 File Offset: 0x00196644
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

		// Token: 0x06005344 RID: 21316 RVA: 0x0019809F File Offset: 0x0019669F
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((StringKeyFrame)keyFrame);
		}

		// Token: 0x06005345 RID: 21317 RVA: 0x001980AD File Offset: 0x001966AD
		public bool Contains(StringKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06005346 RID: 21318 RVA: 0x001980C1 File Offset: 0x001966C1
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((StringKeyFrame)keyFrame);
		}

		// Token: 0x06005347 RID: 21319 RVA: 0x001980CF File Offset: 0x001966CF
		public int IndexOf(StringKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06005348 RID: 21320 RVA: 0x001980E3 File Offset: 0x001966E3
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (StringKeyFrame)keyFrame);
		}

		// Token: 0x06005349 RID: 21321 RVA: 0x001980F2 File Offset: 0x001966F2
		public void Insert(int index, StringKeyFrame keyFrame)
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

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x0600534A RID: 21322 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x0600534B RID: 21323 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x0600534C RID: 21324 RVA: 0x00198123 File Offset: 0x00196723
		void IList.Remove(object keyFrame)
		{
			this.Remove((StringKeyFrame)keyFrame);
		}

		// Token: 0x0600534D RID: 21325 RVA: 0x00198131 File Offset: 0x00196731
		public void Remove(StringKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x00198162 File Offset: 0x00196762
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001183 RID: 4483
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (StringKeyFrame)value;
			}
		}

		// Token: 0x17001184 RID: 4484
		public StringKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "StringKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002F08 RID: 12040
		private List<StringKeyFrame> _keyFrames;

		// Token: 0x04002F09 RID: 12041
		private static StringKeyFrameCollection s_emptyCollection;
	}
}
