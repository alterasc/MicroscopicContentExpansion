using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Enums;
using Kingmaker.PubSubSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.UnitLogic;

namespace MicroscopicContentExpansion.NewComponents;

/// <summary>
/// Grants extra unarmed attacks at full attack bonus while wearing medium or heavy armor
/// </summary>
[AllowMultipleComponents]
[AllowedOn(typeof(BlueprintUnitFact))]
[TypeId("2dbbbb369ea54bb4825b4c2423fe5f3c")]
public class FlurryOfSpikesExtraAttack :
    UnitFactComponentDelegate,
    IInitiatorRulebookHandler<RuleCalculateAttacksCount>,
    IRulebookHandler<RuleCalculateAttacksCount>,
    ISubscriber,
    IInitiatorRulebookSubscriber
{

    public void OnEventAboutToTrigger(RuleCalculateAttacksCount evt)
    {
        var mainHandWeapon = Owner.Body.PrimaryHand.MaybeWeapon;
        if (mainHandWeapon == null || mainHandWeapon.Blueprint.Category != WeaponCategory.UnarmedStrike)
        {
            return;
        }
        if (!IronTyrantUnarmedDamageProgression.CheckArmor(Owner))
        {
            return;
        }
        evt.AddExtraAttacks(1, haste: false, penalized: false);
    }

    public void OnEventDidTrigger(RuleCalculateAttacksCount evt)
    {
    }
}