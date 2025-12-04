using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000798 RID: 1944
	public class BooleanKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004A85 RID: 19077 RVA: 0x0017EEFE File Offset: 0x0017D4FE
		public BooleanKeyFrameCollection()
		{
			this._keyFrames = new List<BooleanKeyFrame>(2);
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06004A86 RID: 19078 RVA: 0x0017EF12 File Offset: 0x0017D512
		public static BooleanKeyFrameCollection Empty
		{
			get
			{
				if (BooleanKeyFrameCollection.s_emptyCollection == null)
				{
					BooleanKeyFrameCollection booleanKeyFrameCollection = new BooleanKeyFrameCollection();
					booleanKeyFrameCollection._keyFrames = new List<BooleanKeyFrame>(0);
					booleanKeyFrameCollection.Freeze();
					BooleanKeyFrameCollection.s_emptyCollection = booleanKeyFrameCollection;
				}
				return BooleanKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004A87 RID: 19079 RVA: 0x0017EF3C File Offset: 0x0017D53C
		public new BooleanKeyFrameCollection Clone()
		{
			return (BooleanKeyFrameCollection)base.Clone();
		}

		// Token: 0x06004A88 RID: 19080 RVA: 0x0017EF49 File Offset: 0x0017D549
		protected override Freezable CreateInstanceCore()
		{
			return new BooleanKeyFrameCollection();
		}

		// Token: 0x06004A89 RID: 19081 RVA: 0x0017EF50 File Offset: 0x0017D550
		protected override void CloneCore(Freezable sourceFreezable)
		{
			BooleanKeyFrameCollection booleanKeyFrameCollection = (BooleanKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = booleanKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<BooleanKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				BooleanKeyFrame booleanKeyFrame = (BooleanKeyFrame)booleanKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(booleanKeyFrame);
				base.OnFreezablePropertyChanged(null, booleanKeyFrame);
			}
		}

		// Token: 0x06004A8A RID: 19082 RVA: 0x0017EFBC File Offset: 0x0017D5BC
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			BooleanKeyFrameCollection booleanKeyFrameCollection = (BooleanKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = booleanKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<BooleanKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				BooleanKeyFrame booleanKeyFrame = (BooleanKeyFrame)booleanKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(booleanKeyFrame);
				base.OnFreezablePropertyChanged(null, booleanKeyFrame);
			}
		}

		// Token: 0x06004A8B RID: 19083 RVA: 0x0017F028 File Offset: 0x0017D628
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			BooleanKeyFrameCollection booleanKeyFrameCollection = (BooleanKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = booleanKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<BooleanKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				BooleanKeyFrame booleanKeyFrame = (BooleanKeyFrame)booleanKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(booleanKeyFrame);
				base.OnFreezablePropertyChanged(null, booleanKeyFrame);
			}
		}

		// Token: 0x06004A8C RID: 19084 RVA: 0x0017F094 File Offset: 0x0017D694
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			BooleanKeyFrameCollection booleanKeyFrameCollection = (BooleanKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = booleanKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<BooleanKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				BooleanKeyFrame booleanKeyFrame = (BooleanKeyFrame)booleanKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(booleanKeyFrame);
				base.OnFreezablePropertyChanged(null, booleanKeyFrame);
			}
		}

		// Token: 0x06004A8D RID: 19085 RVA: 0x0017F100 File Offset: 0x0017D700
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

		// Token: 0x06004A8E RID: 19086 RVA: 0x0017F145 File Offset: 0x0017D745
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06004A8F RID: 19087 RVA: 0x0017F15D File Offset: 0x0017D75D
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06004A90 RID: 19088 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06004A91 RID: 19089 RVA: 0x0017F170 File Offset: 0x0017D770
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004A92 RID: 19090 RVA: 0x0017F183 File Offset: 0x0017D783
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004A93 RID: 19091 RVA: 0x0017F198 File Offset: 0x0017D798
		public void CopyTo(BooleanKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004A94 RID: 19092 RVA: 0x0017F1AD File Offset: 0x0017D7AD
		int IList.Add(object keyFrame)
		{
			return this.Add((BooleanKeyFrame)keyFrame);
		}

		// Token: 0x06004A95 RID: 19093 RVA: 0x0017F1BB File Offset: 0x0017D7BB
		public int Add(BooleanKeyFrame keyFrame)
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

		// Token: 0x06004A96 RID: 19094 RVA: 0x0017F1F8 File Offset: 0x0017D7F8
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

		// Token: 0x06004A97 RID: 19095 RVA: 0x0017F253 File Offset: 0x0017D853
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((BooleanKeyFrame)keyFrame);
		}

		// Token: 0x06004A98 RID: 19096 RVA: 0x0017F261 File Offset: 0x0017D861
		public bool Contains(BooleanKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004A99 RID: 19097 RVA: 0x0017F275 File Offset: 0x0017D875
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((BooleanKeyFrame)keyFrame);
		}

		// Token: 0x06004A9A RID: 19098 RVA: 0x0017F283 File Offset: 0x0017D883
		public int IndexOf(BooleanKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004A9B RID: 19099 RVA: 0x0017F297 File Offset: 0x0017D897
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (BooleanKeyFrame)keyFrame);
		}

		// Token: 0x06004A9C RID: 19100 RVA: 0x0017F2A6 File Offset: 0x0017D8A6
		public void Insert(int index, BooleanKeyFrame keyFrame)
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

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06004A9D RID: 19101 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06004A9E RID: 19102 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004A9F RID: 19103 RVA: 0x0017F2D7 File Offset: 0x0017D8D7
		void IList.Remove(object keyFrame)
		{
			this.Remove((BooleanKeyFrame)keyFrame);
		}

		// Token: 0x06004AA0 RID: 19104 RVA: 0x0017F2E5 File Offset: 0x0017D8E5
		public void Remove(BooleanKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004AA1 RID: 19105 RVA: 0x0017F316 File Offset: 0x0017D916
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17000FEB RID: 4075
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (BooleanKeyFrame)value;
			}
		}

		// Token: 0x17000FEC RID: 4076
		public BooleanKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "BooleanKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002DD1 RID: 11729
		private List<BooleanKeyFrame> _keyFrames;

		// Token: 0x04002DD2 RID: 11730
		private static BooleanKeyFrameCollection s_emptyCollection;
	}
}
