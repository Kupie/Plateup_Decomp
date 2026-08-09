using System;

namespace KitchenData
{
	// Token: 0x0200006B RID: 107
	public static class DecorationTypeExtensions
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00006B9C File Offset: 0x00004D9C
		public static string Icon(this DecorationType type)
		{
			string text;
			switch (type)
			{
			case DecorationType.Null:
				text = "";
				goto IL_0067;
			case DecorationType.Exclusive:
				text = "exclusive";
				goto IL_0067;
			case DecorationType.Affordable:
				text = "affordable";
				goto IL_0067;
			case DecorationType.Exclusive | DecorationType.Affordable:
			case DecorationType.Exclusive | DecorationType.Charming:
			case DecorationType.Affordable | DecorationType.Charming:
			case DecorationType.Exclusive | DecorationType.Affordable | DecorationType.Charming:
				break;
			case DecorationType.Charming:
				text = "cosy";
				goto IL_0067;
			case DecorationType.Formal:
				text = "formal";
				goto IL_0067;
			default:
				if (type == DecorationType.Kitchen)
				{
					text = "baddecoration";
					goto IL_0067;
				}
				break;
			}
			text = "";
			IL_0067:
			return "<sprite name=\"" + text + "\" tint=1>";
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006C20 File Offset: 0x00004E20
		public static bool HasFlagFast(this DecorationType value, DecorationType flag)
		{
			return (value & flag) > DecorationType.Null;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006C28 File Offset: 0x00004E28
		public static bool Contains(this DecorationType value, DecorationType flag)
		{
			return (~value & flag) == DecorationType.Null;
		}
	}
}
