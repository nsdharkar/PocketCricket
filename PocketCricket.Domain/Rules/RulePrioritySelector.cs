using System;
using System.Collections.Generic;
using System.Text;
using PocketCricket.Domain.Interfaces;

namespace PocketCricket.Domain.Rules;

/// <summary>
/// Selects rule resolution priority for PocketCricket rules.
/// </summary>
public sealed class RulePrioritySelector : IRulePrioritySelector
{
    /// <summary>
    /// Orders rules according to game priority.
    /// </summary>
    public IReadOnlyList<RuleCandidate> Order(IReadOnlyList<RuleCandidate> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        return rules
            .OrderBy(GetPriority)
            .ToList();
    }

    private static int GetPriority(RuleCandidate rule)
    {
        return rule.RuleType switch
        {
            RuleType.Kqj => 1,
            RuleType.Trio => 2,
            RuleType.ElevenPair => 3,
            _ => int.MaxValue
        };
    }
}
