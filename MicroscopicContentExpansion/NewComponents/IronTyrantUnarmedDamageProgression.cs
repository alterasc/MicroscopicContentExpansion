using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Blueprints.Items.Armors;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.Enums;
using Kingmaker.PubSubSystem;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.ActivatableAbilities.Restrictions;
namespace MicroscopicContentExpansion.NewComponents;

/// <summary>
/// Scales unarmed strike damage dice when Iron Tyrant is wearing medium or heavy armor
/// at same progression as warpriest
/// </summary>
[AllowMultipleComponents]
[AllowedOn(typeof(BlueprintUnitFact))]
[TypeId("00aacacd743641678dc2885a7b898d85")]
public class IronTyrantUnarmedDamageProgression :
    UnitFactComponentDelegate,
    IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
    IRulebookHandler<RuleCalculateWeaponStats>,
    ISubscriber,
    IInitiatorRulebookSubscriber
{
    private struct LevelDiceEntry
    {
        public int MinLevel;

        public DiceFormula Dice;
    }

    public BlueprintCharacterClassReference m_Class;

    private static readonly LevelDiceEntry[] damageProgression = [
                    new LevelDiceEntry { MinLevel = 20, Dice = new DiceFormula(2, DiceType.D8) },
                    new LevelDiceEntry { MinLevel = 15, Dice = new DiceFormula(2, DiceType.D6) },
                    new LevelDiceEntry { MinLevel = 10, Dice = new DiceFormula(1, DiceType.D10) },
                    new LevelDiceEntry { MinLevel = 5, Dice = new DiceFormula(1, DiceType.D8) },
                    new LevelDiceEntry { MinLevel = 1, Dice = new DiceFormula(1, DiceType.D6) },
                ];

    public BlueprintCharacterClass Class => m_Class?.Get();

    public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
    {
        if (evt.Weapon.Blueprint.Category != WeaponCategory.UnarmedStrike)
        {
            return;
        }
        if (!CheckArmor(Owner))
        {
            return;
        }
        var dice = GetDiceForLevel();
        if (dice == null || !dice.Value.IsBetterThan(evt.WeaponDamageDice.ModifiedValue))
        {
            return;
        }

        evt.WeaponDamageDice.Modify(dice.Value, base.Fact);
    }

    public void OnEventDidTrigger(RuleCalculateWeaponStats evt)
    {
    }

    private DiceFormula? GetDiceForLevel()
    {
        var classLevel = Owner.Progression.GetClassLevel(Class);
        foreach (var entry in damageProgression)
        {
            if (classLevel >= entry.MinLevel)
            {
                return entry.Dice;
            }
        }
        return null;
    }

    public static bool CheckArmor(UnitEntityData unit)
    {
        var body = unit.Body;
        if (!RestrictionsHelper.CheckHasArmor(unit))
        {
            return false;
        }
        var type = body.Armor.Armor.ArmorType();
        return type == ArmorProficiencyGroup.Heavy || type == ArmorProficiencyGroup.Medium;
    }
}