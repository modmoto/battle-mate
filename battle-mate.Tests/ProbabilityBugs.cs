using System;
using battle_mate.Pages.BattleResult;
using NUnit.Framework;

namespace battle_mate.Tests;

public class ProbabilityBugs
{
    private const double Precision = 1e-9;

    private static ProbabilityChain Chain(int dice = 24, int hit = 4, int wound = 4, int armor = 4, int ward = 4) => new()
    {
        StartDice = dice,
        ToHit = hit,
        ToWound = wound,
        ToArmorSave = armor,
        ToWardSave = ward,
    };

    [Test]
    public void RerollFailedWounds_WithPoison_RerollsAllFailedWoundRolls()
    {
        var chain = Chain();
        chain.PoisonChecked = true;
        chain.RerollsWound = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(10, chain.ExpectedWounds.SuccessResult, Precision);
        Assert.AreEqual(2, chain.ExpectedWounds.RerollCount, Precision);
    }

    [Test]
    public void Reroll1s_WithBattleFocus_DoesNotRerollExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { Reroll1SChecked = true };

        Assert.AreEqual(2, chain.ExpectedHits.RerollCount, Precision);
    }

    [Test]
    public void RerollFailedHits_WithBattleFocus_DoesNotSubtractExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(6, chain.ExpectedHits.RerollCount, Precision);
    }

    [Test]
    public void AutoHit_IgnoresRerolls()
    {
        var chain = Chain(hit: 1);
        chain.RerollsHit = new RerollDto { Reroll1SChecked = true };

        Assert.AreEqual(24, chain.ExpectedHits.SuccessResult, Precision);
    }

    [Test]
    public void NoSave_IgnoresRerolls()
    {
        var chain = Chain(armor: 7, ward: 7);
        chain.RerollsArmorSaves = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(6, chain.ExpectedFailedWardSaves, Precision);
    }

    [Test]
    public void RerollFailedWardSaves()
    {
        var chain = Chain();
        chain.RerollsWardSaves = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(0.75, chain.ExpectedFailedWardSaves, Precision);
        Assert.AreEqual(0.75, chain.ExpectedWardSaves.RerollCount, Precision);
    }

    [Test]
    public void LethalStrike_CountsNaturalSixesOfWoundRolls()
    {
        var chain = Chain(wound: 2);
        chain.LethalStrikeChecked = true;

        Assert.AreEqual(10, chain.ExpectedWounds.SuccessResult, Precision);
        Assert.AreEqual(2, chain.ExpectedArmorSaves.AdditionalFails, Precision);
        Assert.AreEqual(6, chain.ExpectedArmorSaves.FailedResult, Precision);
    }

    [Test]
    public void LethalStrike_DoesNotTriggerOnAutoWounds()
    {
        var chain = Chain(wound: 1);
        chain.LethalStrikeChecked = true;

        Assert.AreEqual(0, chain.ExpectedArmorSaves.AdditionalFails, Precision);
    }

    [Test]
    public void LethalStrike_DoesNotTriggerOnPoisonWounds()
    {
        var chain = Chain();
        chain.PoisonChecked = true;
        chain.LethalStrikeChecked = true;

        Assert.AreEqual(8d / 6d, chain.ExpectedArmorSaves.AdditionalFails, Precision);
    }

    [Test]
    public void LethalStrike_RerolledSixesAreLethalToo()
    {
        var chain = Chain();
        chain.LethalStrikeChecked = true;
        chain.RerollsWound = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(9, chain.ExpectedWounds.SuccessResult, Precision);
        Assert.AreEqual(3, chain.ExpectedArmorSaves.AdditionalFails, Precision);
    }

    [Test]
    public void RerollFailedArmorSaves_DoesNotRerollLethalStrikes()
    {
        var chain = Chain();
        chain.LethalStrikeChecked = true;
        chain.RerollsArmorSaves = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(3, chain.ExpectedArmorSaves.SuccessResult, Precision);
        Assert.AreEqual(3, chain.ExpectedArmorSaves.FailedResult, Precision);
    }

    [Test]
    public void Poison5_WhenHittingOn6s_NaturalFivesWoundWithoutHitting()
    {
        var chain = Chain(hit: 6);
        chain.Poison5Checked = true;

        Assert.AreEqual(4, chain.ExpectedHits.SuccessResult, Precision);
        Assert.AreEqual(0, chain.ExpectedWounds.StartResult, Precision);
        Assert.AreEqual(8, chain.ExpectedWounds.Additional, Precision);
        Assert.AreEqual(8, chain.ExpectedWounds.SuccessResult, Precision);
    }

    [Test]
    public void Poison5_WithBattleFocus_WhenHittingOn6s_ExtraHitsWoundNormally()
    {
        var chain = Chain(hit: 6);
        chain.Poison5Checked = true;
        chain.BattleFocusChecked = true;

        Assert.AreEqual(4, chain.ExpectedWounds.StartResult, Precision);
        Assert.AreEqual(10, chain.ExpectedWounds.SuccessResult, Precision);
    }

    [Test]
    public void RerollFailedHits_WithBattleFocus_RerolledSixesGiveExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(6, chain.ExpectedHits.Additional, Precision);
        Assert.AreEqual(24, chain.ExpectedHits.SuccessResult, Precision);
    }

    [Test]
    public void Reroll1s_WithBattleFocus_RerolledSixesGiveExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { Reroll1SChecked = true };

        Assert.AreEqual(14 + 24 * 7d / 36d, chain.ExpectedHits.SuccessResult, Precision);
    }

    [Test]
    public void RerollSuccessfulHits_WithBattleFocus_OnlyFinalSixesGiveExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { RerollSuccessChecked = true };

        Assert.AreEqual(2, chain.ExpectedHits.Additional, Precision);
        Assert.AreEqual(8, chain.ExpectedHits.SuccessResult, Precision);
    }

    [Test]
    public void RerollFailedHits_WithPoison_RerolledSixesArePoisoned()
    {
        var chain = Chain();
        chain.PoisonChecked = true;
        chain.RerollsHit = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(6, chain.ExpectedWounds.Additional, Precision);
    }

    [Test]
    public void AutoHit_DoesNotTriggerBattleFocusOrPoison()
    {
        var chain = Chain(hit: 1);
        chain.BattleFocusChecked = true;
        chain.PoisonChecked = true;

        Assert.AreEqual(24, chain.ExpectedHits.SuccessResult, Precision);
        Assert.AreEqual(12, chain.ExpectedWounds.SuccessResult, Precision);
    }

    [Test]
    public void RerollDto_IsChecked_IncludesRerollSuccess()
    {
        Assert.IsTrue(new RerollDto { RerollSuccessChecked = true }.IsChecked);
        Assert.IsFalse(new RerollDto().IsChecked);
    }

    public enum Rr { None, Ones, Fails, Success }

    private static RerollDto Dto(Rr rr) => rr switch
    {
        Rr.Ones => new RerollDto { Reroll1SChecked = true },
        Rr.Fails => new RerollDto { RerollFailsChecked = true },
        Rr.Success => new RerollDto { RerollSuccessChecked = true },
        _ => null,
    };

    private static int Roll(Random random, int target, Rr rr)
    {
        var face = random.Next(1, 7);
        var reroll = rr switch
        {
            Rr.Ones => face == 1,
            Rr.Fails => face < target,
            Rr.Success => face >= target,
            _ => false,
        };
        return reroll ? random.Next(1, 7) : face;
    }

    private static double Simulate(int attacks, int hit, int wound, int armor, int ward, bool bf, bool poison, bool poison5, bool lethal, Rr rrHit, Rr rrWound, Rr rrArmor, Rr rrWard)
    {
        var random = new Random(4711);
        var unsaved = 0;
        for (var i = 0; i < attacks; i++)
        {
            var face = Roll(random, hit, rrHit);
            var autoWound = poison5 ? face >= 5 : poison && face == 6;
            if (face < hit && !autoWound) continue;

            var hitCount = bf && face == 6 ? 2 : 1;
            for (var h = 0; h < hitCount; h++)
            {
                var isLethal = false;
                if (!(h == 0 && autoWound))
                {
                    var woundFace = Roll(random, wound, rrWound);
                    if (woundFace < wound) continue;
                    isLethal = lethal && woundFace == 6;
                }

                if (!isLethal && armor <= 6 && Roll(random, armor, rrArmor) >= armor) continue;
                if (ward <= 6 && Roll(random, ward, rrWard) >= ward) continue;
                unsaved++;
            }
        }

        return unsaved / (double)attacks;
    }

    [TestCase(4, 4, 4, 4, false, false, false, false, Rr.None, Rr.None, Rr.None, Rr.None)]
    [TestCase(3, 4, 5, 5, true, true, false, true, Rr.Fails, Rr.Fails, Rr.Fails, Rr.Fails)]
    [TestCase(4, 3, 4, 6, true, false, true, true, Rr.Ones, Rr.Ones, Rr.Ones, Rr.Ones)]
    [TestCase(5, 5, 3, 7, true, true, false, true, Rr.Success, Rr.Fails, Rr.Success, Rr.None)]
    [TestCase(6, 2, 7, 4, false, false, true, false, Rr.Fails, Rr.Success, Rr.None, Rr.Fails)]
    [TestCase(6, 3, 4, 5, true, false, true, true, Rr.Ones, Rr.Fails, Rr.Ones, Rr.None)]
    [TestCase(2, 6, 2, 5, true, false, false, true, Rr.Ones, Rr.Fails, Rr.Fails, Rr.Ones)]
    public void ExpectedValueMatchesSimulation(int hit, int wound, int armor, int ward, bool bf, bool poison, bool poison5, bool lethal, Rr rrHit, Rr rrWound, Rr rrArmor, Rr rrWard)
    {
        var chain = new ProbabilityChain
        {
            StartDice = 1,
            ToHit = hit,
            ToWound = wound,
            ToArmorSave = armor,
            ToWardSave = ward,
            BattleFocusChecked = bf,
            PoisonChecked = poison,
            Poison5Checked = poison5,
            LethalStrikeChecked = lethal,
            RerollsHit = Dto(rrHit),
            RerollsWound = Dto(rrWound),
            RerollsArmorSaves = Dto(rrArmor),
            RerollsWardSaves = Dto(rrWard),
        };

        var simulated = Simulate(600_000, hit, wound, armor, ward, bf, poison, poison5, lethal, rrHit, rrWound, rrArmor, rrWard);

        Assert.AreEqual(simulated, chain.ExpectedFailedWardSaves, 0.004);
    }
}
