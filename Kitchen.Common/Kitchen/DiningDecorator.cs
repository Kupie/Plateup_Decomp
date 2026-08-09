using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002DF RID: 735
	public class DiningDecorator : Decorator
	{
		// Token: 0x06000905 RID: 2309 RVA: 0x00025E30 File Offset: 0x00024030
		public override bool Decorate(Room room)
		{
			List<CLayoutAppliancePlacement> list = new List<CLayoutAppliancePlacement>();
			List<Vector2> list2 = new List<Vector2>();
			List<LayoutPosition> list3 = (from r in this.Blueprint.TilesOfRoom(room)
				orderby global::UnityEngine.Random.value
				select r).ToList<LayoutPosition>();
			int num = 0;
			foreach (LayoutPosition layoutPosition in list3)
			{
				if (this.Blueprint.IsTileOpenSpace(layoutPosition))
				{
					bool flag = true;
					foreach (LayoutPosition layoutPosition2 in LayoutHelpers.Directions)
					{
						LayoutPosition layoutPosition3 = layoutPosition2 + layoutPosition;
						if (list2.Contains(layoutPosition3) || this.Blueprint.HasFeature(layoutPosition3, FeatureType.Generic))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list.Add(new CLayoutAppliancePlacement
						{
							Position = layoutPosition,
							Appliance = this.Profile.Table.ID,
							Rotation = Quaternion.identity
						});
						num++;
						if (num >= this.Profile.MaximumTables)
						{
							break;
						}
						foreach (LayoutPosition layoutPosition4 in LayoutHelpers.AllNearby)
						{
							LayoutPosition layoutPosition5 = layoutPosition4 + layoutPosition;
							list2.Add(layoutPosition5);
						}
					}
				}
			}
			if (num == this.Profile.MaximumTables)
			{
				list.ForEach(delegate(CLayoutAppliancePlacement p)
				{
					this.Decorations.Add(p);
				});
				return true;
			}
			return false;
		}
	}
}
