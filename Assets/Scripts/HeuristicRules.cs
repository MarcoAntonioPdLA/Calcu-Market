using System.Collections.Generic;

public enum AdaptiveRule { R1, R2, R3 }

public readonly struct AdaptiveDecision
{
    public AdaptiveDecision(AdaptiveRule rule, int previousLevel, int newLevel, int completed, int correct, int consecutiveErrors, double averageRelativeTime)
    {
        Rule = rule;
        PreviousLevel = previousLevel;
        NewLevel = newLevel;
        Completed = completed;
        Correct = correct;
        ConsecutiveErrors = consecutiveErrors;
        AverageRelativeTime = averageRelativeTime;
    }

    public AdaptiveRule Rule { get; }
    public int PreviousLevel { get; }
    public int NewLevel { get; }
    public int Completed { get; }
    public int Correct { get; }
    public int ConsecutiveErrors { get; }
    public double AverageRelativeTime { get; }
}

public readonly struct AdaptiveResult
{
    public readonly bool correct;
    public readonly double relativeTime;

    public AdaptiveResult(bool correct, double relativeTime)
    {
        this.correct = correct;
        this.relativeTime = relativeTime;
    }
}

public sealed class HeuristicRules
{
    public readonly List<AdaptiveResult> Window = new List<AdaptiveResult>(5);
    public int ConsecutiveErrors { get; private set; }

    public void Reset()
    {
        Window.Clear();
        ConsecutiveErrors = 0;
    }

    public void Record(bool correct, double relativeTime)
    {
        if (Window.Count == 5) Window.RemoveAt(0);
        Window.Add(new AdaptiveResult(correct, relativeTime));

        if (correct) ConsecutiveErrors = 0;
        else ConsecutiveErrors++;
    }

    public AdaptiveDecision Decide(int currentLevel)
    {
        int completed = Window.Count;
        int correctCount = 0;
        double timeSum = 0.0;

        foreach (AdaptiveResult result in Window)
        {
            if (result.correct) correctCount++;
            timeSum += result.relativeTime;
        }

        double averageTime = completed == 0 ? 0.0 : timeSum / completed;
        int newLevel = currentLevel;
        AdaptiveRule rule = AdaptiveRule.R3;

        if (ConsecutiveErrors >= 2)
        {
            rule = AdaptiveRule.R2;
            newLevel = currentLevel > 1 ? currentLevel - 1 : 1;
        }
        else if (completed >= 5 && correctCount <= 2)
        {
            rule = AdaptiveRule.R2;
            newLevel = currentLevel > 1 ? currentLevel - 1 : 1;
        }
        else if (completed >= 5 && correctCount >= 4 && averageTime <= 0.5)
        {
            rule = AdaptiveRule.R1;
            newLevel = currentLevel < 5 ? currentLevel + 1 : 5;
        }

        int consecutiveErrorsUsed = ConsecutiveErrors;
        if (newLevel != currentLevel)
        {
            Window.Clear();
            ConsecutiveErrors = 0;
        }

        return new AdaptiveDecision(rule, currentLevel, newLevel, completed, correctCount, consecutiveErrorsUsed, averageTime);
    }
}
