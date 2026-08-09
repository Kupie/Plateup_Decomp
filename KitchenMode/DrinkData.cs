using System;
using System.Runtime.CompilerServices;
using MessagePack;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004F1 RID: 1265
	[MessagePackObject(false)]
	[Serializable]
	public struct DrinkData
	{
		// Token: 0x06000E5A RID: 3674 RVA: 0x0003DDBC File Offset: 0x0003BFBC
		public static DrinkData Create(int a = 0, int b = 0, int c = 0)
		{
			return new DrinkData
			{
				Component1 = a,
				Component2 = b,
				Component3 = c
			};
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0003DDEC File Offset: 0x0003BFEC
		public static Color GetColour(int a)
		{
			Color color;
			switch (a)
			{
			case 0:
				color = Color.green;
				break;
			case 1:
				color = Color.blue;
				break;
			case 2:
				color = Color.cyan;
				break;
			case 3:
				color = Color.magenta;
				break;
			case 4:
				color = Color.red;
				break;
			case 5:
				color = Color.yellow;
				break;
			default:
				color = Color.black;
				break;
			}
			return color;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0003DE50 File Offset: 0x0003C050
		public int Score(DrinkData other)
		{
			DrinkData.<>c__DisplayClass5_0 CS$<>8__locals1;
			CS$<>8__locals1.other = other;
			return 0 + (DrinkData.<Score>g__is_any|5_0(this.Component1, ref CS$<>8__locals1) ? 1 : 0) + (DrinkData.<Score>g__is_any|5_0(this.Component2, ref CS$<>8__locals1) ? 1 : 0) + (DrinkData.<Score>g__is_any|5_0(this.Component3, ref CS$<>8__locals1) ? 1 : 0);
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x0003DEA2 File Offset: 0x0003C0A2
		public bool Equals(DrinkData other)
		{
			return this.Component1 == other.Component1 && this.Component2 == other.Component2 && this.Component3 == other.Component3;
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x0003DED0 File Offset: 0x0003C0D0
		public override bool Equals(object obj)
		{
			if (obj is DrinkData)
			{
				DrinkData drinkData = (DrinkData)obj;
				return this.Equals(drinkData);
			}
			return false;
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0003DEF5 File Offset: 0x0003C0F5
		public override int GetHashCode()
		{
			return (((this.Component1 * 397) ^ this.Component2) * 397) ^ this.Component3;
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0003DF17 File Offset: 0x0003C117
		public static bool operator ==(DrinkData left, DrinkData right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0003DF21 File Offset: 0x0003C121
		public static bool operator !=(DrinkData left, DrinkData right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0003DF2E File Offset: 0x0003C12E
		[CompilerGenerated]
		internal static bool <Score>g__is_any|5_0(int value, ref DrinkData.<>c__DisplayClass5_0 A_1)
		{
			return value != -1 && (value == A_1.other.Component1 || value == A_1.other.Component2 || value == A_1.other.Component3);
		}

		// Token: 0x04000DC9 RID: 3529
		[Key(0)]
		public int Component1;

		// Token: 0x04000DCA RID: 3530
		[Key(1)]
		public int Component2;

		// Token: 0x04000DCB RID: 3531
		[Key(2)]
		public int Component3;
	}
}
