using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000049 RID: 73
	public struct CGrantsCardReroll : IApplianceProperty, IAttachableProperty, IComponentData, IPlantProperty
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00002E54 File Offset: 0x00001054
		[return: TupleElementNames(new string[] { "value", "rep" })]
		private ValueTuple<int, PlantStrengthRepresentation> GetValues(PlantStrength strength)
		{
			if (strength.Power < 0.2f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(1, PlantStrengthRepresentation.Default);
			}
			if (strength.Power < 0.5f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(2, PlantStrengthRepresentation.Fresh);
			}
			if (strength.Power < 0.7f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(3, PlantStrengthRepresentation.Premium);
			}
			if (strength.Power < 0.9f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(4, PlantStrengthRepresentation.Gourmet);
			}
			return new ValueTuple<int, PlantStrengthRepresentation>(5, PlantStrengthRepresentation.Signature);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002EBC File Offset: 0x000010BC
		public IApplianceProperty Create(PlantStrength strength)
		{
			int item = this.GetValues(strength).Item1;
			return new CGrantsCardReroll
			{
				TotalIncrease = this.TotalIncrease * item,
				DailyIncrease = this.DailyIncrease * item
			};
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002F04 File Offset: 0x00001104
		public string Description(PlantStrength strength, string label)
		{
			CGrantsCardReroll cgrantsCardReroll = (CGrantsCardReroll)this.Create(strength);
			string[] array = label.Split(new char[] { '\n' });
			bool flag = cgrantsCardReroll.DailyIncrease > 0 && cgrantsCardReroll.TotalIncrease > 0;
			return ((cgrantsCardReroll.DailyIncrease > 0) ? string.Format(array[0], cgrantsCardReroll.DailyIncrease) : "") + (flag ? "\n" : "") + ((cgrantsCardReroll.TotalIncrease > 0) ? string.Format(array[1], cgrantsCardReroll.TotalIncrease) : "");
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002FA0 File Offset: 0x000011A0
		public PlantStrengthRepresentation Representation(PlantStrength strength)
		{
			return this.GetValues(strength).Item2;
		}

		// Token: 0x0400005B RID: 91
		public int TotalIncrease;

		// Token: 0x0400005C RID: 92
		public int DailyIncrease;
	}
}
