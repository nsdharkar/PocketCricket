using FluentAssertions;
using PocketCricket.Domain.Cards;
using PocketCricket.Domain.Matches;
using PocketCricket.Domain.Rules;
using System;
using System.Collections.Generic;
using System.Text;

namespace PocketCricket.Domain.Tests.Rules;

/// <summary>
/// 
/// </summary>
public sealed class RulePrioritySelectorTests
{
    /// <summary>
    /// 
    /// </summary>
    [Fact]
    public void Order_WhenMultipleRuleTypesExist_ShouldPrioritizeKqjFirst()
    {
        // Arrange
        List<RuleCandidate> rules =
        [
            new RuleCandidate(
                RuleType.ElevenPair,
                []),

            new RuleCandidate(
                RuleType.Kqj,
                []),

            new RuleCandidate(
                RuleType.Trio,
                [])
        ];

        RulePrioritySelector selector = new();

        // Act
        IReadOnlyList<RuleCandidate> ordered =
            selector.Order(rules);

        // Assert
        ordered[0].RuleType.Should().Be(RuleType.Kqj);
        ordered[1].RuleType.Should().Be(RuleType.Trio);
        ordered[2].RuleType.Should().Be(RuleType.ElevenPair);
    }
}
