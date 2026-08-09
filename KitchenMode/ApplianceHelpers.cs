using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000048 RID: 72
	public static class ApplianceHelpers
	{
		// Token: 0x060000CE RID: 206 RVA: 0x000063E0 File Offset: 0x000045E0
		public static void AddApplianceComponents(EntityManager em, EntityCommandBuffer ecb, Entity e, Appliance prop)
		{
			EntityContext entityContext = new EntityContext(em, ecb);
			if (!prop.IsNonInteractive)
			{
				entityContext.Set<CIsInteractive>(e, new CIsInteractive
				{
					IsLowPriority = (prop.Layer != OccupancyLayer.Default && !prop.ForceHighInteractionPriority)
				});
			}
			else
			{
				entityContext.Set<CDoesNotOccupy>(e, default(CDoesNotOccupy));
			}
			if (prop.PreventSale)
			{
				entityContext.Set<CUnsellableAppliance>(e, default(CUnsellableAppliance));
			}
			foreach (IApplianceProperty applianceProperty in prop.Properties)
			{
				IAttachmentLogic attachmentLogic = applianceProperty as IAttachmentLogic;
				if (attachmentLogic != null)
				{
					attachmentLogic.Attach(em, ecb, e);
				}
				else
				{
					ApplianceComponentHelpers.SetDynamic<IApplianceProperty>(entityContext, e, applianceProperty);
				}
			}
			Plant plant = prop as Plant;
			CPlant cplant;
			if (plant != null && entityContext.Require<CPlant>(e, out cplant))
			{
				foreach (IApplianceProperty applianceProperty2 in plant.GetAppliancePlantProperties(cplant.Strength))
				{
					IAttachmentLogic attachmentLogic2 = applianceProperty2 as IAttachmentLogic;
					if (attachmentLogic2 != null)
					{
						attachmentLogic2.Attach(em, ecb, e);
					}
					else
					{
						ApplianceComponentHelpers.SetDynamic<IApplianceProperty>(entityContext, e, applianceProperty2);
					}
				}
			}
		}
	}
}
