using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x0200055D RID: 1373
	internal class OptimizerPatterns : IQilAnnotation
	{
		// Token: 0x060037E8 RID: 14312 RVA: 0x0017F218 File Offset: 0x0017DE18
		public static OptimizerPatterns Read(QilNode nd)
		{
			XmlILAnnotation xmlILAnnotation = nd.Annotation as XmlILAnnotation;
			OptimizerPatterns optimizerPatterns = (xmlILAnnotation != null) ? xmlILAnnotation.Patterns : null;
			if (optimizerPatterns == null)
			{
				if (!nd.XmlType.MaybeMany)
				{
					if (OptimizerPatterns.s_zeroOrOneDefault == null)
					{
						optimizerPatterns = new OptimizerPatterns();
						optimizerPatterns.AddPattern(OptimizerPatternName.IsDocOrderDistinct);
						optimizerPatterns.AddPattern(OptimizerPatternName.SameDepth);
						optimizerPatterns._isReadOnly = true;
						OptimizerPatterns.s_zeroOrOneDefault = optimizerPatterns;
					}
					else
					{
						optimizerPatterns = OptimizerPatterns.s_zeroOrOneDefault;
					}
				}
				else if (nd.XmlType.IsDod)
				{
					if (OptimizerPatterns.s_dodDefault == null)
					{
						optimizerPatterns = new OptimizerPatterns();
						optimizerPatterns.AddPattern(OptimizerPatternName.IsDocOrderDistinct);
						optimizerPatterns._isReadOnly = true;
						OptimizerPatterns.s_dodDefault = optimizerPatterns;
					}
					else
					{
						optimizerPatterns = OptimizerPatterns.s_dodDefault;
					}
				}
				else if (OptimizerPatterns.s_maybeManyDefault == null)
				{
					optimizerPatterns = new OptimizerPatterns();
					optimizerPatterns._isReadOnly = true;
					OptimizerPatterns.s_maybeManyDefault = optimizerPatterns;
				}
				else
				{
					optimizerPatterns = OptimizerPatterns.s_maybeManyDefault;
				}
			}
			return optimizerPatterns;
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x0017F2F4 File Offset: 0x0017DEF4
		public static OptimizerPatterns Write(QilNode nd)
		{
			XmlILAnnotation xmlILAnnotation = XmlILAnnotation.Write(nd);
			OptimizerPatterns optimizerPatterns = xmlILAnnotation.Patterns;
			if (optimizerPatterns == null || optimizerPatterns._isReadOnly)
			{
				optimizerPatterns = new OptimizerPatterns();
				xmlILAnnotation.Patterns = optimizerPatterns;
				if (!nd.XmlType.MaybeMany)
				{
					optimizerPatterns.AddPattern(OptimizerPatternName.IsDocOrderDistinct);
					optimizerPatterns.AddPattern(OptimizerPatternName.SameDepth);
				}
				else if (nd.XmlType.IsDod)
				{
					optimizerPatterns.AddPattern(OptimizerPatternName.IsDocOrderDistinct);
				}
			}
			return optimizerPatterns;
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x0017F35C File Offset: 0x0017DF5C
		public static void Inherit(QilNode ndSrc, QilNode ndDst, OptimizerPatternName pattern)
		{
			OptimizerPatterns optimizerPatterns = OptimizerPatterns.Read(ndSrc);
			if (optimizerPatterns.MatchesPattern(pattern))
			{
				OptimizerPatterns optimizerPatterns2 = OptimizerPatterns.Write(ndDst);
				optimizerPatterns2.AddPattern(pattern);
				switch (pattern)
				{
				case OptimizerPatternName.DodReverse:
				case OptimizerPatternName.JoinAndDod:
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.ElementQName, optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName));
					return;
				case OptimizerPatternName.EqualityIndex:
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.StepNode, optimizerPatterns.GetArgument(OptimizerPatternArgument.StepNode));
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.StepInput, optimizerPatterns.GetArgument(OptimizerPatternArgument.StepInput));
					return;
				case OptimizerPatternName.FilterAttributeKind:
				case OptimizerPatternName.IsDocOrderDistinct:
				case OptimizerPatternName.IsPositional:
				case OptimizerPatternName.SameDepth:
					break;
				case OptimizerPatternName.FilterContentKind:
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.ElementQName, optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName));
					return;
				case OptimizerPatternName.FilterElements:
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.ElementQName, optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName));
					return;
				case OptimizerPatternName.MaxPosition:
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.ElementQName, optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName));
					return;
				case OptimizerPatternName.Step:
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.StepNode, optimizerPatterns.GetArgument(OptimizerPatternArgument.StepNode));
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.StepInput, optimizerPatterns.GetArgument(OptimizerPatternArgument.StepInput));
					return;
				case OptimizerPatternName.SingleTextRtf:
					optimizerPatterns2.AddArgument(OptimizerPatternArgument.ElementQName, optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName));
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x0017F448 File Offset: 0x0017E048
		public void AddArgument(OptimizerPatternArgument argId, object arg)
		{
			switch (argId)
			{
			case OptimizerPatternArgument.StepNode:
				this._arg0 = arg;
				return;
			case OptimizerPatternArgument.StepInput:
				this._arg1 = arg;
				return;
			case OptimizerPatternArgument.ElementQName:
				this._arg2 = arg;
				return;
			default:
				return;
			}
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x0017F484 File Offset: 0x0017E084
		public object GetArgument(OptimizerPatternArgument argNum)
		{
			object result = null;
			switch (argNum)
			{
			case OptimizerPatternArgument.StepNode:
				result = this._arg0;
				break;
			case OptimizerPatternArgument.StepInput:
				result = this._arg1;
				break;
			case OptimizerPatternArgument.ElementQName:
				result = this._arg2;
				break;
			}
			return result;
		}

		// Token: 0x060037ED RID: 14317 RVA: 0x0017F4C3 File Offset: 0x0017E0C3
		public void AddPattern(OptimizerPatternName pattern)
		{
			this._patterns |= 1 << (int)pattern;
		}

		// Token: 0x060037EE RID: 14318 RVA: 0x0017F4D8 File Offset: 0x0017E0D8
		public bool MatchesPattern(OptimizerPatternName pattern)
		{
			return (this._patterns & 1 << (int)pattern) != 0;
		}

		// Token: 0x060037EF RID: 14319 RVA: 0x0017F4EC File Offset: 0x0017E0EC
		public override string ToString()
		{
			string text = "";
			for (int i = 0; i < OptimizerPatterns.s_patternCount; i++)
			{
				if (this.MatchesPattern((OptimizerPatternName)i))
				{
					if (text.Length != 0)
					{
						text += ", ";
					}
					string str = text;
					OptimizerPatternName optimizerPatternName = (OptimizerPatternName)i;
					text = str + optimizerPatternName.ToString();
				}
			}
			return text;
		}

		// Token: 0x04001F45 RID: 8005
		private static readonly int s_patternCount = Enum.GetValues(typeof(OptimizerPatternName)).Length;

		// Token: 0x04001F46 RID: 8006
		private int _patterns;

		// Token: 0x04001F47 RID: 8007
		private bool _isReadOnly;

		// Token: 0x04001F48 RID: 8008
		private object _arg0;

		// Token: 0x04001F49 RID: 8009
		private object _arg1;

		// Token: 0x04001F4A RID: 8010
		private object _arg2;

		// Token: 0x04001F4B RID: 8011
		private static volatile OptimizerPatterns s_zeroOrOneDefault;

		// Token: 0x04001F4C RID: 8012
		private static volatile OptimizerPatterns s_maybeManyDefault;

		// Token: 0x04001F4D RID: 8013
		private static volatile OptimizerPatterns s_dodDefault;
	}
}
