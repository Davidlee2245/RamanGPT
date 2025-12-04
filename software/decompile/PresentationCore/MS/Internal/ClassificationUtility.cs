using System;
using MS.Internal.Text.TextInterface;

namespace MS.Internal
{
	// Token: 0x020000CD RID: 205
	internal class ClassificationUtility : IClassification
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x000900DA File Offset: 0x0008E6DA
		internal static ClassificationUtility Instance
		{
			get
			{
				return ClassificationUtility._classificationUtilityInstance;
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000900E4 File Offset: 0x0008E6E4
		public void GetCharAttribute(int unicodeScalar, out bool isCombining, out bool needsCaretInfo, out bool isIndic, out bool isDigit, out bool isLatin, out bool isStrong)
		{
			CharacterAttribute characterAttribute = Classification.CharAttributeOf((int)Classification.GetUnicodeClass(unicodeScalar));
			byte itemClass = characterAttribute.ItemClass;
			isCombining = (itemClass == 7 || itemClass == 8 || Classification.IsIVS(unicodeScalar));
			isStrong = (itemClass == 5);
			int script = (int)characterAttribute.Script;
			needsCaretInfo = ClassificationUtility.ScriptCaretInfo[script];
			ScriptID scriptID = (ScriptID)script;
			isDigit = (scriptID == ScriptID.Digit);
			isLatin = (scriptID == ScriptID.Latin);
			if (isLatin)
			{
				isIndic = false;
				return;
			}
			isIndic = ClassificationUtility.IsScriptIndic(scriptID);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00090152 File Offset: 0x0008E752
		private static bool IsScriptIndic(ScriptID scriptId)
		{
			return scriptId == ScriptID.Bengali || scriptId == ScriptID.Devanagari || scriptId == ScriptID.Gurmukhi || scriptId == ScriptID.Gujarati || scriptId == ScriptID.Kannada || scriptId == ScriptID.Malayalam || scriptId == ScriptID.Oriya || scriptId == ScriptID.Tamil || scriptId == ScriptID.Telugu;
		}

		// Token: 0x040004CE RID: 1230
		internal static readonly bool[] ScriptCaretInfo = new bool[]
		{
			false,
			false,
			false,
			true,
			false,
			false,
			true,
			false,
			false,
			false,
			false,
			false,
			false,
			false,
			false,
			true,
			false,
			false,
			false,
			false,
			false,
			true,
			true,
			true,
			false,
			true,
			true,
			false,
			true,
			true,
			true,
			false,
			true,
			false,
			true,
			false,
			true,
			false,
			true,
			true,
			false,
			false,
			false,
			true,
			false,
			false,
			false,
			true,
			true,
			false,
			false,
			false,
			false,
			true,
			true,
			true,
			true,
			true,
			false,
			false,
			false,
			false,
			false,
			false
		};

		// Token: 0x040004CF RID: 1231
		private static ClassificationUtility _classificationUtilityInstance = new ClassificationUtility();
	}
}
