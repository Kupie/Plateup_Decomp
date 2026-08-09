using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200004A RID: 74
	public struct CGrantsCardSkip : IApplianceProperty, IAttachableProperty, IComponentData, IPlantProperty
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00002FB0 File Offset: 0x000011B0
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

		// Token: 0x0600004F RID: 79 RVA: 0x00003018 File Offset: 0x00001218
		public IApplianceProperty Create(PlantStrength strength)
		{
			int item = this.GetValues(strength).Item1;
			return new CGrantsCardSkip
			{
				TotalIncrease = this.TotalIncrease * item,
				DailyIncrease = this.DailyIncrease * item
			};
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003060 File Offset: 0x00001260
		public string Description(PlantStrength strength, string label)
		{
			CGrantsCardSkip cgrantsCardSkip = (CGrantsCardSkip)this.Create(strength);
			string[] array = label.Split(new char[] { '\n' });
			bool flag = cgrantsCardSkip.DailyIncrease > 0 && cgrantsCardSkip.TotalIncrease > 0;
			return ((cgrantsCardSkip.DailyIncrease > 0) ? string.Format(array[0], cgrantsCardSkip.DailyIncrease) : "") + (flag ? "\n" : "") + ((cgrantsCardSkip.TotalIncrease > 0) ? string.Format(array[1], cgrantsCardSkip.TotalIncrease) : "");
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000030FC File Offset: 0x000012FC
		public PlantStrengthRepresentation Representation(PlantStrength strength)
		{
			return this.GetValues(strength).Item2;
		}

		// Token: 0x0400005D RID: 93
		public int TotalIncrease;

		// Token: 0x0400005E RID: 94
		public int DailyIncrease;
	}
}
