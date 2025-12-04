using System;
using System.Globalization;
using System.Reflection;
using MS.Internal.Ink.InkSerializedFormat;

namespace System.Windows.Ink
{
	// Token: 0x0200035A RID: 858
	internal static class KnownIds
	{
		// Token: 0x06002433 RID: 9267 RVA: 0x0010109C File Offset: 0x000FF69C
		internal static string ConvertToString(Guid id)
		{
			if (KnownIds.PublicMemberInfo == null)
			{
				KnownIds.PublicMemberInfo = typeof(KnownIds).FindMembers(MemberTypes.Field, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.GetField, null, null);
			}
			foreach (MemberInfo memberInfo in KnownIds.PublicMemberInfo)
			{
				if (id == (Guid)typeof(KnownIds).InvokeMember(memberInfo.Name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.GetField, null, null, new object[0], CultureInfo.InvariantCulture))
				{
					return memberInfo.Name;
				}
			}
			return id.ToString();
		}

		// Token: 0x040016F0 RID: 5872
		internal static readonly Guid X = KnownIdCache.OriginalISFIdTable[0];

		// Token: 0x040016F1 RID: 5873
		internal static readonly Guid Y = KnownIdCache.OriginalISFIdTable[1];

		// Token: 0x040016F2 RID: 5874
		internal static readonly Guid Z = KnownIdCache.OriginalISFIdTable[2];

		// Token: 0x040016F3 RID: 5875
		internal static readonly Guid PacketStatus = KnownIdCache.OriginalISFIdTable[3];

		// Token: 0x040016F4 RID: 5876
		internal static readonly Guid TimerTick = KnownIdCache.OriginalISFIdTable[4];

		// Token: 0x040016F5 RID: 5877
		internal static readonly Guid SerialNumber = KnownIdCache.OriginalISFIdTable[5];

		// Token: 0x040016F6 RID: 5878
		internal static readonly Guid NormalPressure = KnownIdCache.OriginalISFIdTable[6];

		// Token: 0x040016F7 RID: 5879
		internal static readonly Guid TangentPressure = KnownIdCache.OriginalISFIdTable[7];

		// Token: 0x040016F8 RID: 5880
		internal static readonly Guid ButtonPressure = KnownIdCache.OriginalISFIdTable[8];

		// Token: 0x040016F9 RID: 5881
		internal static readonly Guid XTiltOrientation = KnownIdCache.OriginalISFIdTable[9];

		// Token: 0x040016FA RID: 5882
		internal static readonly Guid YTiltOrientation = KnownIdCache.OriginalISFIdTable[10];

		// Token: 0x040016FB RID: 5883
		internal static readonly Guid AzimuthOrientation = KnownIdCache.OriginalISFIdTable[11];

		// Token: 0x040016FC RID: 5884
		internal static readonly Guid AltitudeOrientation = KnownIdCache.OriginalISFIdTable[12];

		// Token: 0x040016FD RID: 5885
		internal static readonly Guid TwistOrientation = KnownIdCache.OriginalISFIdTable[13];

		// Token: 0x040016FE RID: 5886
		internal static readonly Guid PitchRotation = KnownIdCache.OriginalISFIdTable[14];

		// Token: 0x040016FF RID: 5887
		internal static readonly Guid RollRotation = KnownIdCache.OriginalISFIdTable[15];

		// Token: 0x04001700 RID: 5888
		internal static readonly Guid YawRotation = KnownIdCache.OriginalISFIdTable[16];

		// Token: 0x04001701 RID: 5889
		internal static readonly Guid Color = KnownIdCache.OriginalISFIdTable[18];

		// Token: 0x04001702 RID: 5890
		internal static readonly Guid DrawingFlags = KnownIdCache.OriginalISFIdTable[22];

		// Token: 0x04001703 RID: 5891
		internal static readonly Guid CursorId = KnownIdCache.OriginalISFIdTable[23];

		// Token: 0x04001704 RID: 5892
		internal static readonly Guid WordAlternates = KnownIdCache.OriginalISFIdTable[24];

		// Token: 0x04001705 RID: 5893
		internal static readonly Guid CharacterAlternates = KnownIdCache.OriginalISFIdTable[25];

		// Token: 0x04001706 RID: 5894
		internal static readonly Guid InkMetrics = KnownIdCache.OriginalISFIdTable[26];

		// Token: 0x04001707 RID: 5895
		internal static readonly Guid GuideStructure = KnownIdCache.OriginalISFIdTable[27];

		// Token: 0x04001708 RID: 5896
		internal static readonly Guid Timestamp = KnownIdCache.OriginalISFIdTable[28];

		// Token: 0x04001709 RID: 5897
		internal static readonly Guid Language = KnownIdCache.OriginalISFIdTable[29];

		// Token: 0x0400170A RID: 5898
		internal static readonly Guid Transparency = KnownIdCache.OriginalISFIdTable[30];

		// Token: 0x0400170B RID: 5899
		internal static readonly Guid CurveFittingError = KnownIdCache.OriginalISFIdTable[31];

		// Token: 0x0400170C RID: 5900
		internal static readonly Guid RecognizedLattice = KnownIdCache.OriginalISFIdTable[32];

		// Token: 0x0400170D RID: 5901
		internal static readonly Guid CursorDown = KnownIdCache.OriginalISFIdTable[33];

		// Token: 0x0400170E RID: 5902
		internal static readonly Guid SecondaryTipSwitch = KnownIdCache.OriginalISFIdTable[34];

		// Token: 0x0400170F RID: 5903
		internal static readonly Guid TabletPick = KnownIdCache.OriginalISFIdTable[36];

		// Token: 0x04001710 RID: 5904
		internal static readonly Guid BarrelDown = KnownIdCache.OriginalISFIdTable[35];

		// Token: 0x04001711 RID: 5905
		internal static readonly Guid RasterOperation = KnownIdCache.OriginalISFIdTable[37];

		// Token: 0x04001712 RID: 5906
		internal static readonly Guid StylusHeight = KnownIdCache.OriginalISFIdTable[20];

		// Token: 0x04001713 RID: 5907
		internal static readonly Guid StylusWidth = KnownIdCache.OriginalISFIdTable[19];

		// Token: 0x04001714 RID: 5908
		internal static readonly Guid Highlighter = KnownIdCache.TabletInternalIdTable[0];

		// Token: 0x04001715 RID: 5909
		internal static readonly Guid InkProperties = KnownIdCache.TabletInternalIdTable[1];

		// Token: 0x04001716 RID: 5910
		internal static readonly Guid InkStyleBold = KnownIdCache.TabletInternalIdTable[2];

		// Token: 0x04001717 RID: 5911
		internal static readonly Guid InkStyleItalics = KnownIdCache.TabletInternalIdTable[3];

		// Token: 0x04001718 RID: 5912
		internal static readonly Guid StrokeTimestamp = KnownIdCache.TabletInternalIdTable[4];

		// Token: 0x04001719 RID: 5913
		internal static readonly Guid StrokeTimeId = KnownIdCache.TabletInternalIdTable[5];

		// Token: 0x0400171A RID: 5914
		internal static readonly Guid StylusTip = new Guid(891733809U, 61049, 18824, 185, 62, 112, 217, 47, 137, 7, 237);

		// Token: 0x0400171B RID: 5915
		internal static readonly Guid StylusTipTransform = new Guid(1264827414, 31684, 20434, 149, 218, 172, byte.MaxValue, 71, 117, 115, 45);

		// Token: 0x0400171C RID: 5916
		internal static readonly Guid IsHighlighter = new Guid(3459276314U, 3592, 17891, 140, 220, 228, 11, 180, 80, 111, 33);

		// Token: 0x0400171D RID: 5917
		internal static readonly Guid PenStyle = KnownIdCache.OriginalISFIdTable[17];

		// Token: 0x0400171E RID: 5918
		internal static readonly Guid PenTip = KnownIdCache.OriginalISFIdTable[21];

		// Token: 0x0400171F RID: 5919
		internal static readonly Guid InkCustomStrokes = KnownIdCache.TabletInternalIdTable[7];

		// Token: 0x04001720 RID: 5920
		internal static readonly Guid InkStrokeLattice = KnownIdCache.TabletInternalIdTable[6];

		// Token: 0x04001721 RID: 5921
		private static MemberInfo[] PublicMemberInfo = null;
	}
}
