using System;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Platforms;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001FC RID: 508
	public static class ItemComponentHelpers
	{
		// Token: 0x06000684 RID: 1668 RVA: 0x0001A82C File Offset: 0x00018A2C
		public static void SetDynamic<T>(EntityContext ctx, Entity e, T component) where T : IComponentData
		{
			if (component == null)
			{
				return;
			}
			if (PlatformSettings.AllowsDynamicVariables)
			{
				if (ItemComponentHelpers.<>o__0<T>.<>p__0 == null)
				{
					ItemComponentHelpers.<>o__0<T>.<>p__0 = CallSite<<>A{00000002}<CallSite, EntityContext, Entity, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Set", null, typeof(ItemComponentHelpers), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsRef, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				ItemComponentHelpers.<>o__0<T>.<>p__0.Target(ItemComponentHelpers.<>o__0<T>.<>p__0, ref ctx, e, component);
				return;
			}
			if (component is CPreventToolStorageAccess)
			{
				CPreventToolStorageAccess cpreventToolStorageAccess = component as CPreventToolStorageAccess;
				ctx.Set<CPreventToolStorageAccess>(e, cpreventToolStorageAccess);
				return;
			}
			if (component is CPreservedOvernight)
			{
				CPreservedOvernight cpreservedOvernight = component as CPreservedOvernight;
				ctx.Set<CPreservedOvernight>(e, cpreservedOvernight);
				return;
			}
			if (component is CEffectCreator)
			{
				CEffectCreator ceffectCreator = component as CEffectCreator;
				ctx.Set<CEffectCreator>(e, ceffectCreator);
				return;
			}
			if (component is CTriggerOrderReset)
			{
				CTriggerOrderReset ctriggerOrderReset = component as CTriggerOrderReset;
				ctx.Set<CTriggerOrderReset>(e, ctriggerOrderReset);
				return;
			}
			if (component is CTriggerPatienceReset)
			{
				CTriggerPatienceReset ctriggerPatienceReset = component as CTriggerPatienceReset;
				ctx.Set<CTriggerPatienceReset>(e, ctriggerPatienceReset);
				return;
			}
			if (component is CTriggerLeaveHappy)
			{
				CTriggerLeaveHappy ctriggerLeaveHappy = component as CTriggerLeaveHappy;
				ctx.Set<CTriggerLeaveHappy>(e, ctriggerLeaveHappy);
				return;
			}
			if (component is CTriggerLeftoverCurrentMeal)
			{
				CTriggerLeftoverCurrentMeal ctriggerLeftoverCurrentMeal = component as CTriggerLeftoverCurrentMeal;
				ctx.Set<CTriggerLeftoverCurrentMeal>(e, ctriggerLeftoverCurrentMeal);
				return;
			}
			if (component is CRefreshesFlowerProviders)
			{
				CRefreshesFlowerProviders crefreshesFlowerProviders = component as CRefreshesFlowerProviders;
				ctx.Set<CRefreshesFlowerProviders>(e, crefreshesFlowerProviders);
				return;
			}
			if (component is CRefreshesProviderQuantity)
			{
				CRefreshesProviderQuantity crefreshesProviderQuantity = component as CRefreshesProviderQuantity;
				ctx.Set<CRefreshesProviderQuantity>(e, crefreshesProviderQuantity);
				return;
			}
			if (component is CRefreshesSpecificProvider)
			{
				CRefreshesSpecificProvider crefreshesSpecificProvider = component as CRefreshesSpecificProvider;
				ctx.Set<CRefreshesSpecificProvider>(e, crefreshesSpecificProvider);
				return;
			}
			if (component is CApplyDecor)
			{
				CApplyDecor capplyDecor = component as CApplyDecor;
				ctx.Set<CApplyDecor>(e, capplyDecor);
				return;
			}
			if (component is CEquippableTool)
			{
				CEquippableTool cequippableTool = component as CEquippableTool;
				ctx.Set<CEquippableTool>(e, cequippableTool);
				return;
			}
			if (component is CToolClean)
			{
				CToolClean ctoolClean = component as CToolClean;
				ctx.Set<CToolClean>(e, ctoolClean);
				return;
			}
			if (component is CToolStorage)
			{
				CToolStorage ctoolStorage = component as CToolStorage;
				ctx.Set<CToolStorage>(e, ctoolStorage);
				return;
			}
			if (component is CToolStorageOnlySameItem)
			{
				CToolStorageOnlySameItem ctoolStorageOnlySameItem = component as CToolStorageOnlySameItem;
				ctx.Set<CToolStorageOnlySameItem>(e, ctoolStorageOnlySameItem);
				return;
			}
			if (component is CToolStorageNoTools)
			{
				CToolStorageNoTools ctoolStorageNoTools = component as CToolStorageNoTools;
				ctx.Set<CToolStorageNoTools>(e, ctoolStorageNoTools);
				return;
			}
			if (component is CToolInteractionMemory)
			{
				CToolInteractionMemory ctoolInteractionMemory = component as CToolInteractionMemory;
				ctx.Set<CToolInteractionMemory>(e, ctoolInteractionMemory);
				return;
			}
			if (component is CDurationTool)
			{
				CDurationTool cdurationTool = component as CDurationTool;
				ctx.Set<CDurationTool>(e, cdurationTool);
				return;
			}
			if (component is CProcessTool)
			{
				CProcessTool cprocessTool = component as CProcessTool;
				ctx.Set<CProcessTool>(e, cprocessTool);
				return;
			}
			if (component is CInstantProcessTool)
			{
				CInstantProcessTool cinstantProcessTool = component as CInstantProcessTool;
				ctx.Set<CInstantProcessTool>(e, cinstantProcessTool);
				return;
			}
			if (component is CSatisfyAnyOrder)
			{
				CSatisfyAnyOrder csatisfyAnyOrder = component as CSatisfyAnyOrder;
				ctx.Set<CSatisfyAnyOrder>(e, csatisfyAnyOrder);
				return;
			}
			if (component is CReturnItem)
			{
				CReturnItem creturnItem = component as CReturnItem;
				ctx.Set<CReturnItem>(e, creturnItem);
				return;
			}
			if (component is CPreventItemTransfer)
			{
				CPreventItemTransfer cpreventItemTransfer = component as CPreventItemTransfer;
				ctx.Set<CPreventItemTransfer>(e, cpreventItemTransfer);
				return;
			}
			if (component is CPreventItemMerge)
			{
				CPreventItemMerge cpreventItemMerge = component as CPreventItemMerge;
				ctx.Set<CPreventItemMerge>(e, cpreventItemMerge);
			}
		}
	}
}
