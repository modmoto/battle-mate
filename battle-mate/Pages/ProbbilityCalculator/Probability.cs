namespace battle_mate.Pages.BattleResult;

public class Probability
{
    public double StartResult { get; }
    public int Target { get; }
    public RerollDto Rerolls { get; }
    public double Additional { get; }
    public double AdditionalFails { get; }

    public Probability(double startResult, int target, RerollDto rerollDto = default, double additional = default, double additionalFails = default)
    {
        StartResult = startResult;
        Target = target;
        Rerolls = rerollDto;
        Additional = additional;
        AdditionalFails = additionalFails;
    }

    public Probability Append(int nextTarget, RerollDto rerolls = default)
    {
        return new Probability(SuccessResult, nextTarget, rerolls);
    }

    public Probability NegativeAppend(int nextTarget, RerollDto rerolls = default)
    {
        return new Probability(FailedResult, nextTarget, rerolls);
    }

    private bool IsRolled => Target is >= 2 and <= 6;

    private bool Succeeds(int face) => face >= Target;

    private bool IsRerolled(int face)
    {
        if (Rerolls == null || !IsRolled) return false;
        if (Rerolls.Reroll1SChecked) return face == 1;
        if (Rerolls.RerollFailsChecked) return !Succeeds(face);
        if (Rerolls.RerollSuccessChecked) return Succeeds(face);
        return false;
    }

    private double FinalFaceProbability(int face)
    {
        var rerolledShare = 0d;
        for (var f = 1; f <= 6; f++)
        {
            if (IsRerolled(f)) rerolledShare += 1 / 6d;
        }

        var keptShare = IsRerolled(face) ? 0 : 1 / 6d;
        return keptShare + rerolledShare / 6d;
    }

    private double SuccessChanceWithoutReroll => Target <= 1 ? 1 : Target >= 7 ? 0 : (7 - Target) / 6d;

    private double SuccessChance
    {
        get
        {
            if (!IsRolled) return SuccessChanceWithoutReroll;
            var chance = 0d;
            for (var f = Target; f <= 6; f++) chance += FinalFaceProbability(f);
            return chance;
        }
    }

    public double NaturalRollsOf(int minimumFace)
    {
        if (!IsRolled) return 0;
        var chance = 0d;
        for (var f = minimumFace; f <= 6; f++) chance += FinalFaceProbability(f);
        return StartResult * chance;
    }

    public double RerollCount => StartResult * (SuccessChance - SuccessChanceWithoutReroll);

    public double SuccessResult => Additional + StartResult * SuccessChance;
    public double FailedResult => StartResult * (1 - SuccessChance) + AdditionalFails;
}
