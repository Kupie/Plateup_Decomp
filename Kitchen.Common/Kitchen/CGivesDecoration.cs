using System;
using System.Runtime.CompilerServices;
using System.Text;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000017 RID: 23
	public struct CGivesDecoration : IApplianceProperty, IAttachableProperty, IComponentData, IPlantProperty
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002B80 File Offset: 0x00000D80
		[return: TupleElementNames(new string[] { "value", "rep" })]
		private ValueTuple<int, PlantStrengthRepresentation> GetValues(PlantStrength strength)
		{
			if (strength.Power < 0.4f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(3, PlantStrengthRepresentation.Default);
			}
			if (strength.Power < 0.5f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(5, PlantStrengthRepresentation.Fresh);
			}
			if (strength.Power < 0.7f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(6, PlantStrengthRepresentation.Premium);
			}
			if (strength.Power < 0.9f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(8, PlantStrengthRepresentation.Gourmet);
			}
			return new ValueTuple<int, PlantStrengthRepresentation>(9, PlantStrengthRepresentation.Signature);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002BEC File Offset: 0x00000DEC
		public IApplianceProperty Create(PlantStrength strength)
		{
			int item = this.GetValues(strength).Item1;
			return new CGivesDecoration
			{
				DecorationValues = new DecorationValues
				{
					Exclusive = ((this.DecorationValues.Exclusive > 0) ? item : 0),
					Affordable = ((this.DecorationValues.Affordable > 0) ? item : 0),
					Formal = ((this.DecorationValues.Formal > 0) ? item : 0),
					Charming = ((this.DecorationValues.Charming > 0) ? item : 0)
				}
			};
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002C88 File Offset: 0x00000E88
		public string Description(PlantStrength strength, string label)
		{
			CGivesDecoration cgivesDecoration = (CGivesDecoration)this.Create(strength);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DecorationType decorationType in DecorationValues.Types)
			{
				for (int j = 0; j < cgivesDecoration.DecorationValues[decorationType]; j++)
				{
					stringBuilder.Append(GameData.Main.GlobalLocalisation.GetIcon(decorationType));
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002D08 File Offset: 0x00000F08
		public PlantStrengthRepresentation Representation(PlantStrength strength)
		{
			return this.GetValues(strength).Item2;
		}

		// Token: 0x04000021 RID: 33
		public DecorationValues DecorationValues;
	}
}
