using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007A3 RID: 1955
	public class CharKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004B3D RID: 19261 RVA: 0x00181466 File Offset: 0x0017FA66
		public CharKeyFrameCollection()
		{
			this._keyFrames = new List<CharKeyFrame>(2);
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06004B3E RID: 19262 RVA: 0x0018147A File Offset: 0x0017FA7A
		public static CharKeyFrameCollection Empty
		{
			get
			{
				if (CharKeyFrameCollection.s_emptyCollection == null)
				{
					CharKeyFrameCollection charKeyFrameCollection = new CharKeyFrameCollection();
					charKeyFrameCollection._keyFrames = new List<CharKeyFrame>(0);
					charKeyFrameCollection.Freeze();
					CharKeyFrameCollection.s_emptyCollection = charKeyFrameCollection;
				}
				return CharKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004B3F RID: 19263 RVA: 0x001814A4 File Offset: 0x0017FAA4
		public new CharKeyFrameCollection Clone()
		{
			return (CharKeyFrameCollection)base.Clone();
		}

		// Token: 0x06004B40 RID: 19264 RVA: 0x001814B1 File Offset: 0x0017FAB1
		protected override Freezable CreateInstanceCore()
		{
			return new CharKeyFrameCollection();
		}

		// Token: 0x06004B41 RID: 19265 RVA: 0x001814B8 File Offset: 0x0017FAB8
		protected override void CloneCore(Freezable sourceFreezable)
		{
			CharKeyFrameCollection charKeyFrameCollection = (CharKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = charKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<CharKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				CharKeyFrame charKeyFrame = (CharKeyFrame)charKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(charKeyFrame);
				base.OnFreezablePropertyChanged(null, charKeyFrame);
			}
		}

		// Token: 0x06004B42 RID: 19266 RVA: 0x00181524 File Offset: 0x0017FB24
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			CharKeyFrameCollection charKeyFrameCollection = (CharKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = charKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<CharKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				CharKeyFrame charKeyFrame = (CharKeyFrame)charKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(charKeyFrame);
				base.OnFreezablePropertyChanged(null, charKeyFrame);
			}
		}

		// Token: 0x06004B43 RID: 19267 RVA: 0x00181590 File Offset: 0x0017FB90
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			CharKeyFrameCollection charKeyFrameCollection = (CharKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = charKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<CharKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				CharKeyFrame charKeyFrame = (CharKeyFrame)charKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(charKeyFrame);
				base.OnFreezablePropertyChanged(null, charKeyFrame);
			}
		}

		// Token: 0x06004B44 RID: 19268 RVA: 0x001815FC File Offset: 0x0017FBFC
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			CharKeyFrameCollection charKeyFrameCollection = (CharKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = charKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<CharKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				CharKeyFrame charKeyFrame = (CharKeyFrame)charKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(charKeyFrame);
				base.OnFreezablePropertyChanged(null, charKeyFrame);
			}
		}

		// Token: 0x06004B45 RID: 19269 RVA: 0x00181668 File Offset: 0x0017FC68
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

		// Token: 0x06004B46 RID: 19270 RVA: 0x001816AD File Offset: 0x0017FCAD
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x06004B47 RID: 19271 RVA: 0x001816C5 File Offset: 0x0017FCC5
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06004B48 RID: 19272 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06004B49 RID: 19273 RVA: 0x001816D8 File Offset: 0x0017FCD8
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004B4A RID: 19274 RVA: 0x001816EB File Offset: 0x0017FCEB
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004B4B RID: 19275 RVA: 0x00181700 File Offset: 0x0017FD00
		public void CopyTo(CharKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004B4C RID: 19276 RVA: 0x00181715 File Offset: 0x0017FD15
		int IList.Add(object keyFrame)
		{
			return this.Add((CharKeyFrame)keyFrame);
		}

		// Token: 0x06004B4D RID: 19277 RVA: 0x00181723 File Offset: 0x0017FD23
		public int Add(CharKeyFrame keyFrame)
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

		// Token: 0x06004B4E RID: 19278 RVA: 0x00181760 File Offset: 0x0017FD60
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

		// Token: 0x06004B4F RID: 19279 RVA: 0x001817BB File Offset: 0x0017FDBB
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((CharKeyFrame)keyFrame);
		}

		// Token: 0x06004B50 RID: 19280 RVA: 0x001817C9 File Offset: 0x0017FDC9
		public bool Contains(CharKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004B51 RID: 19281 RVA: 0x001817DD File Offset: 0x0017FDDD
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((CharKeyFrame)keyFrame);
		}

		// Token: 0x06004B52 RID: 19282 RVA: 0x001817EB File Offset: 0x0017FDEB
		public int IndexOf(CharKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004B53 RID: 19283 RVA: 0x001817FF File Offset: 0x0017FDFF
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (CharKeyFrame)keyFrame);
		}

		// Token: 0x06004B54 RID: 19284 RVA: 0x0018180E File Offset: 0x0017FE0E
		public void Insert(int index, CharKeyFrame keyFrame)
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

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06004B55 RID: 19285 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06004B56 RID: 19286 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004B57 RID: 19287 RVA: 0x0018183F File Offset: 0x0017FE3F
		void IList.Remove(object keyFrame)
		{
			this.Remove((CharKeyFrame)keyFrame);
		}

		// Token: 0x06004B58 RID: 19288 RVA: 0x0018184D File Offset: 0x0017FE4D
		public void Remove(CharKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004B59 RID: 19289 RVA: 0x0018187E File Offset: 0x0017FE7E
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001011 RID: 4113
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (CharKeyFrame)value;
			}
		}

		// Token: 0x17001012 RID: 4114
		public CharKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "CharKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002DEA RID: 11754
		private List<CharKeyFrame> _keyFrames;

		// Token: 0x04002DEB RID: 11755
		private static CharKeyFrameCollection s_emptyCollection;
	}
}
