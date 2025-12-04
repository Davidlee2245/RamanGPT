using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x02000373 RID: 883
	public class StylusPointDescription
	{
		// Token: 0x060024C1 RID: 9409 RVA: 0x00104448 File Offset: 0x00102A48
		public StylusPointDescription()
		{
			this._stylusPointPropertyInfos = new StylusPointPropertyInfo[]
			{
				StylusPointPropertyInfoDefaults.X,
				StylusPointPropertyInfoDefaults.Y,
				StylusPointPropertyInfoDefaults.NormalPressure
			};
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x00104480 File Offset: 0x00102A80
		public StylusPointDescription(IEnumerable<StylusPointPropertyInfo> stylusPointPropertyInfos)
		{
			if (stylusPointPropertyInfos == null)
			{
				throw new ArgumentNullException("stylusPointPropertyInfos");
			}
			List<StylusPointPropertyInfo> list = new List<StylusPointPropertyInfo>(stylusPointPropertyInfos);
			if (list.Count < StylusPointDescription.RequiredCountOfProperties || list[StylusPointDescription.RequiredXIndex].Id != StylusPointPropertyIds.X || list[StylusPointDescription.RequiredYIndex].Id != StylusPointPropertyIds.Y || list[StylusPointDescription.RequiredPressureIndex].Id != StylusPointPropertyIds.NormalPressure)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointDescription"), "stylusPointPropertyInfos");
			}
			List<Guid> list2 = new List<Guid>();
			list2.Add(StylusPointPropertyIds.X);
			list2.Add(StylusPointPropertyIds.Y);
			list2.Add(StylusPointPropertyIds.NormalPressure);
			int num = 0;
			for (int i = StylusPointDescription.RequiredCountOfProperties; i < list.Count; i++)
			{
				if (list2.Contains(list[i].Id))
				{
					throw new ArgumentException(SR.Get("InvalidStylusPointDescriptionDuplicatesFound"), "stylusPointPropertyInfos");
				}
				if (list[i].IsButton)
				{
					num++;
				}
				else if (num > 0)
				{
					throw new ArgumentException(SR.Get("InvalidStylusPointDescriptionButtonsMustBeLast"), "stylusPointPropertyInfos");
				}
				list2.Add(list[i].Id);
			}
			if (num > StylusPointDescription.MaximumButtonCount)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointDescriptionTooManyButtons"), "stylusPointPropertyInfos");
			}
			this._buttonCount = num;
			this._stylusPointPropertyInfos = list.ToArray();
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x001045FF File Offset: 0x00102BFF
		internal StylusPointDescription(IEnumerable<StylusPointPropertyInfo> stylusPointPropertyInfos, int originalPressureIndex) : this(stylusPointPropertyInfos)
		{
			this._originalPressureIndex = originalPressureIndex;
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x00104610 File Offset: 0x00102C10
		public bool HasProperty(StylusPointProperty stylusPointProperty)
		{
			if (stylusPointProperty == null)
			{
				throw new ArgumentNullException("stylusPointProperty");
			}
			int num = this.IndexOf(stylusPointProperty.Id);
			return -1 != num;
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x0010463F File Offset: 0x00102C3F
		public int PropertyCount
		{
			get
			{
				return this._stylusPointPropertyInfos.Length;
			}
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x00104649 File Offset: 0x00102C49
		public StylusPointPropertyInfo GetPropertyInfo(StylusPointProperty stylusPointProperty)
		{
			if (stylusPointProperty == null)
			{
				throw new ArgumentNullException("stylusPointProperty");
			}
			return this.GetPropertyInfo(stylusPointProperty.Id);
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x00104668 File Offset: 0x00102C68
		internal StylusPointPropertyInfo GetPropertyInfo(Guid guid)
		{
			int num = this.IndexOf(guid);
			if (-1 == num)
			{
				throw new ArgumentException("stylusPointProperty");
			}
			return this._stylusPointPropertyInfos[num];
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x00104694 File Offset: 0x00102C94
		internal int GetPropertyIndex(Guid guid)
		{
			return this.IndexOf(guid);
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0010469D File Offset: 0x00102C9D
		public ReadOnlyCollection<StylusPointPropertyInfo> GetStylusPointProperties()
		{
			return new ReadOnlyCollection<StylusPointPropertyInfo>(this._stylusPointPropertyInfos);
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x001046AC File Offset: 0x00102CAC
		internal Guid[] GetStylusPointPropertyIds()
		{
			Guid[] array = new Guid[this._stylusPointPropertyInfos.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this._stylusPointPropertyInfos[i].Id;
			}
			return array;
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x001046EC File Offset: 0x00102CEC
		internal int GetInputArrayLengthPerPoint()
		{
			int num = (this._buttonCount > 0) ? 1 : 0;
			int num2 = this._stylusPointPropertyInfos.Length - this._buttonCount + num;
			if (!this.ContainsTruePressure)
			{
				num2--;
			}
			return num2;
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x00104728 File Offset: 0x00102D28
		internal int GetExpectedAdditionalDataCount()
		{
			int num = (this._buttonCount > 0) ? 1 : 0;
			return this._stylusPointPropertyInfos.Length - this._buttonCount + num - 3;
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x00104758 File Offset: 0x00102D58
		internal int GetOutputArrayLengthPerPoint()
		{
			int num = this.GetInputArrayLengthPerPoint();
			if (!this.ContainsTruePressure)
			{
				num++;
			}
			return num;
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x00104779 File Offset: 0x00102D79
		internal int ButtonCount
		{
			get
			{
				return this._buttonCount;
			}
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x00104784 File Offset: 0x00102D84
		internal int GetButtonBitPosition(StylusPointProperty buttonProperty)
		{
			if (!buttonProperty.IsButton)
			{
				throw new InvalidOperationException();
			}
			int num = 0;
			for (int i = this._stylusPointPropertyInfos.Length - this._buttonCount; i < this._stylusPointPropertyInfos.Length; i++)
			{
				if (this._stylusPointPropertyInfos[i].Id == buttonProperty.Id)
				{
					return num;
				}
				if (this._stylusPointPropertyInfos[i].IsButton)
				{
					num++;
				}
			}
			return -1;
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x001047F2 File Offset: 0x00102DF2
		internal bool ContainsTruePressure
		{
			get
			{
				return this._originalPressureIndex != -1;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x00104800 File Offset: 0x00102E00
		internal int OriginalPressureIndex
		{
			get
			{
				return this._originalPressureIndex;
			}
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x00104808 File Offset: 0x00102E08
		public static bool AreCompatible(StylusPointDescription stylusPointDescription1, StylusPointDescription stylusPointDescription2)
		{
			if (stylusPointDescription1 == null || stylusPointDescription2 == null)
			{
				throw new ArgumentNullException("stylusPointDescription");
			}
			if (stylusPointDescription1._stylusPointPropertyInfos.Length != stylusPointDescription2._stylusPointPropertyInfos.Length)
			{
				return false;
			}
			for (int i = StylusPointDescription.RequiredCountOfProperties; i < stylusPointDescription1._stylusPointPropertyInfos.Length; i++)
			{
				if (!StylusPointPropertyInfo.AreCompatible(stylusPointDescription1._stylusPointPropertyInfos[i], stylusPointDescription2._stylusPointPropertyInfos[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x0010486C File Offset: 0x00102E6C
		public static StylusPointDescription GetCommonDescription(StylusPointDescription stylusPointDescription, StylusPointDescription stylusPointDescriptionPreserveInfo)
		{
			if (stylusPointDescription == null)
			{
				throw new ArgumentNullException("stylusPointDescription");
			}
			if (stylusPointDescriptionPreserveInfo == null)
			{
				throw new ArgumentNullException("stylusPointDescriptionPreserveInfo");
			}
			List<StylusPointPropertyInfo> list = new List<StylusPointPropertyInfo>();
			list.Add(stylusPointDescriptionPreserveInfo._stylusPointPropertyInfos[0]);
			list.Add(stylusPointDescriptionPreserveInfo._stylusPointPropertyInfos[1]);
			list.Add(stylusPointDescriptionPreserveInfo._stylusPointPropertyInfos[2]);
			for (int i = StylusPointDescription.RequiredCountOfProperties; i < stylusPointDescription._stylusPointPropertyInfos.Length; i++)
			{
				for (int j = StylusPointDescription.RequiredCountOfProperties; j < stylusPointDescriptionPreserveInfo._stylusPointPropertyInfos.Length; j++)
				{
					if (StylusPointPropertyInfo.AreCompatible(stylusPointDescription._stylusPointPropertyInfos[i], stylusPointDescriptionPreserveInfo._stylusPointPropertyInfos[j]))
					{
						list.Add(stylusPointDescriptionPreserveInfo._stylusPointPropertyInfos[j]);
					}
				}
			}
			return new StylusPointDescription(list);
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x00104920 File Offset: 0x00102F20
		public bool IsSubsetOf(StylusPointDescription stylusPointDescriptionSuperset)
		{
			if (stylusPointDescriptionSuperset == null)
			{
				throw new ArgumentNullException("stylusPointDescriptionSuperset");
			}
			if (stylusPointDescriptionSuperset._stylusPointPropertyInfos.Length < this._stylusPointPropertyInfos.Length)
			{
				return false;
			}
			for (int i = 0; i < this._stylusPointPropertyInfos.Length; i++)
			{
				Guid id = this._stylusPointPropertyInfos[i].Id;
				if (-1 == stylusPointDescriptionSuperset.IndexOf(id))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x00104980 File Offset: 0x00102F80
		private int IndexOf(Guid propertyId)
		{
			for (int i = 0; i < this._stylusPointPropertyInfos.Length; i++)
			{
				if (this._stylusPointPropertyInfos[i].Id == propertyId)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0400178A RID: 6026
		internal static readonly int RequiredCountOfProperties = 3;

		// Token: 0x0400178B RID: 6027
		internal static readonly int RequiredXIndex = 0;

		// Token: 0x0400178C RID: 6028
		internal static readonly int RequiredYIndex = 1;

		// Token: 0x0400178D RID: 6029
		internal static readonly int RequiredPressureIndex = 2;

		// Token: 0x0400178E RID: 6030
		internal static readonly int MaximumButtonCount = 31;

		// Token: 0x0400178F RID: 6031
		private int _buttonCount;

		// Token: 0x04001790 RID: 6032
		private int _originalPressureIndex = StylusPointDescription.RequiredPressureIndex;

		// Token: 0x04001791 RID: 6033
		private StylusPointPropertyInfo[] _stylusPointPropertyInfos;
	}
}
