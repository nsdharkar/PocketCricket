using FluentAssertions;
using PocketCricket.Domain.Cards;
using PocketCricket.Domain.Interfaces;
using PocketCricket.Domain.Matches;
using PocketCricket.Domain.Rules;
using PocketCricket.Domain.Tests.Rules;
using System;
using System.Collections.Generic;
using System.Text;

namespace PocketCricket.Domain.Tests.Matches;

/// <summary>
/// 
/// </summary>
public sealed class TurnTests
{
    /// <summary>
    /// Tests that a new turn creates an empty matrix.
    /// </summary>
    [Fact]
    public void Constructor_WhenTurnCreated_ShouldCreateEmptyMatrix()
    {
        // Arrange
        Turn turn = new(TurnType.Bowling, new FakeRuleEngine(), new RulePrioritySelector());

        // Assert
        turn.Matrix.Should().NotBeNull();

        turn.Matrix.Cells
            .Count(cell => !cell.IsEmpty)
            .Should()
            .Be(0);
    }

    /// <summary>
    /// Tests that a drawn card can be placed into the turn matrix.
    /// </summary>
    [Fact]
    public void PlaceDrawnCard_WhenCardIsAvailable_ShouldAddCardToMatrix()
    {
        // Arrange
        Turn turn = new(TurnType.Bowling, new FakeRuleEngine(), new RulePrioritySelector());

        Card card = new(
            CardSuit.Spades,
            CardRank.Five);

        // Act
        turn.SetDrawnCard(card);
        turn.PlaceDrawnCard();

        // Assert
        turn.Matrix.Cells
            .Count(cell => !cell.IsEmpty)
            .Should()
            .Be(1);

        turn.CurrentCard.Should()
            .BeNull();
    }

    /// <summary>
    /// Tests that a turn cannot place a card when no card has been drawn.
    /// </summary>
    [Fact]
    public void PlaceDrawnCard_WhenNoCardIsDrawn_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Turn turn = new(TurnType.Bowling, new FakeRuleEngine(), new RulePrioritySelector());

        // Act
        Action action = () => turn.PlaceDrawnCard();

        // Assert
        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("No drawn card is available to place.");
    }

    /// <summary>
    /// Tests that a turn starts with no pending rules.
    /// </summary>
    [Fact]
    public void Constructor_ShouldCreateEmptyPendingRuleCollection()
    {
        // Arrange
        Turn turn = CreateTurn();

        // Assert
        turn.PendingRules.Count.Should().Be(0);
    }

    private static Turn CreateTurn()
    {
        return new Turn(
            TurnType.Bowling,
            new FakeRuleEngine(),
            new RulePrioritySelector());
    }

    /// <summary>
    /// Tests that placing a card evaluates the matrix for rules.
    /// </summary>
    [Fact]
    public void PlaceDrawnCard_ShouldEvaluateRules()
    {
        // Arrange
        FakeRuleEngine ruleEngine = new();
        RulePrioritySelector rulePrioritySelector = new();

        Turn turn = new(
            TurnType.Bowling,
            ruleEngine,
            rulePrioritySelector);

        Card card = new(
            CardSuit.Spades,
            CardRank.Five);

        turn.SetDrawnCard(card);

        // Act
        turn.PlaceDrawnCard();

        // Assert
        ruleEngine.FindRulesCalled.Should().BeTrue();
    }

    /// <summary>
    /// Tests that detected rules are stored as pending rules.
    /// </summary>
    [Fact]
    public void PlaceDrawnCard_WhenRulesAreDetected_ShouldPopulatePendingRules()
    {
        // Arrange
        RuleCandidate candidate = new(
            RuleType.Kqj,
            []);

        FakeRuleEngine ruleEngine = new()
        {
            RulesToReturn = [candidate]
        };

        Turn turn = new(
            TurnType.Bowling,
            ruleEngine,
            new RulePrioritySelector());

        Card card = new(
            CardSuit.Spades,
            CardRank.Five);

        turn.SetDrawnCard(card);

        // Act
        turn.PlaceDrawnCard();

        // Assert
        turn.PendingRules.Count.Should().Be(1);

        turn.PendingRules.Peek().Should().Be(candidate);
    }

    /// <summary>
    /// Tests that placing a card evaluates the matrix for rules.
    /// </summary>
    [Fact]
    public void PlaceDrawnCard_WhenCardCreatesRule_ShouldPopulatePendingRules()
    {
        // Arrange
        IRuleEngine ruleEngine = new RuleEngine();
        IRulePrioritySelector rulePrioritySelector = new RulePrioritySelector();

        Turn turn = new(
            TurnType.Batting,
            ruleEngine,
            rulePrioritySelector);

        turn.SetDrawnCard(
            new Card(CardSuit.Spades, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Queen));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Diamonds, CardRank.Jack));

        // Act
        turn.PlaceDrawnCard();

        // Assert
        turn.PendingRules.Count.Should().Be(1);

        turn.PendingRules
            .Peek()
            .RuleType
            .Should()
            .Be(RuleType.Kqj);
    }

    /// <summary>
    /// 
    /// </summary>
    [Fact]
    public void PlaceDrawnCard_WhenMultipleRulesExist_ShouldStoreRulesInPriorityOrder()
    {
        // Arrange
        Turn turn = new(
            TurnType.Batting,
            new RuleEngine(),
            new RulePrioritySelector());

        // Create a matrix where multiple rules exist.
        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Queen));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Diamonds, CardRank.Jack));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Clubs, CardRank.Five));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.Six));

        turn.SetDrawnCard(
            new Card(CardSuit.Hearts, CardRank.Two));

        // Act
        turn.PlaceDrawnCard();

        // Assert
        turn.PendingRules.Peek()
            .RuleType
            .Should()
            .Be(RuleType.Kqj);
    }

    /// <summary>
    /// Tests that placing a card begins rule resolution when a rule exists.
    /// </summary>
    [Fact]
    public void PlaceDrawnCard_WhenRuleExists_ShouldBeginRuleResolution()
    {
        // Arrange
        IRuleEngine ruleEngine = new RuleEngine();
        IRulePrioritySelector prioritySelector = new RulePrioritySelector();

        Turn turn = new(
            TurnType.Batting,
            ruleEngine,
            prioritySelector);

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Queen));

        turn.SetDrawnCard(
            new Card(CardSuit.Diamonds, CardRank.Jack));

        // Act
        turn.PlaceDrawnCard();

        // Assert
        turn.CurrentResolution.Should().NotBeNull();

        turn.CurrentResolution!
            .Rule
            .RuleType
            .Should()
            .Be(RuleType.Kqj);
    }

    /// <summary>
    /// Tests that covering a drawn card successfully covers a matrix cell.
    /// </summary>
    [Fact]
    public void CoverDrawnCard_WhenCoverIsValid_ShouldCoverMatrixCell()
    {
        // Arrange
        IRuleEngine ruleEngine = new RuleEngine();
        IRulePrioritySelector prioritySelector = new RulePrioritySelector();

        Turn turn = new(
            TurnType.Batting,
            ruleEngine,
            prioritySelector);

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Queen));

        turn.SetDrawnCard(
            new Card(CardSuit.Diamonds, CardRank.Jack));

        turn.PlaceDrawnCard();

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Two));

        // Act
        int expectedCell =
    turn.CurrentResolution!
        .ExpectedCell!
        .CellIndex;

        RuleCoverResult result =
            turn.CoverDrawnCard(expectedCell);

        // Assert
        result.Should()
            .Be(RuleCoverResult.Success);

        turn.Matrix.Cells[0]
            .Card!
            .Rank
            .Should()
            .Be(CardRank.Two);
    }

    /// <summary>
    /// Tests that covering a drawn card unsuccessfully covers a matrix cell.
    /// </summary>
    [Fact]
    public void CoverDrawnCard_WhenCoverIsInvalid_ShouldReturnMiss()
    {
        // Arrange
        IRuleEngine ruleEngine = new RuleEngine();
        IRulePrioritySelector prioritySelector = new RulePrioritySelector();

        Turn turn = new(
            TurnType.Batting,
            ruleEngine,
            prioritySelector);

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Queen));

        turn.SetDrawnCard(
            new Card(CardSuit.Diamonds, CardRank.Jack));

        turn.PlaceDrawnCard();

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Two));

        // Act
        int expectedCell =
    turn.CurrentResolution!
        .ExpectedCell!
        .CellIndex;

        int invalidCell =
            expectedCell == 1 ? 0 : 1;

        RuleCoverResult result =
            turn.CoverDrawnCard(invalidCell);

        // Assert
        result.Should().Be(RuleCoverResult.Miss);

        turn.Matrix.Cells[1]
            .Card!
            .Rank
            .Should()
            .Be(CardRank.Queen);
    }

    /// <summary>
    /// Tests that covering the last rule cell completes rule resolution.
    /// </summary>
    [Fact]
    public void CoverDrawnCard_WhenLastRuleCellIsCovered_ShouldCompleteRuleResolution()
    {
        // Arrange
        IRuleEngine ruleEngine = new RuleEngine();
        IRulePrioritySelector prioritySelector = new RulePrioritySelector();

        Turn turn = new(
            TurnType.Batting,
            ruleEngine,
            prioritySelector);

        // Create KQJ on matrix
        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Queen));

        turn.SetDrawnCard(
            new Card(CardSuit.Diamonds, CardRank.Jack));

        // J placement creates KQJ resolution
        turn.PlaceDrawnCard();

        // Cover King
        int firstCell = turn.CurrentResolution!
        .ExpectedCell!
        .CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Two));

        RuleCoverResult firstResult =
            turn.CoverDrawnCard(firstCell);

        firstResult.Should()
            .Be(RuleCoverResult.Success);

        // Cover Queen
        int secondCell =
    turn.CurrentResolution!
        .ExpectedCell!
        .CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Three));

        RuleCoverResult secondResult =
            turn.CoverDrawnCard(secondCell);

        secondResult.Should()
            .Be(RuleCoverResult.Success);

        // Cover Jack
        int thirdCell =
    turn.CurrentResolution!
        .ExpectedCell!
        .CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Four));

        // Act
        RuleCoverResult result =
    turn.CoverDrawnCard(thirdCell);

        // Assert
        result.Should()
            .Be(RuleCoverResult.Completed);
    }

    /// <summary>
    /// Tests that covering the last rule cell completes rule resolution.
    /// </summary>
    [Fact]
    public void CoverDrawnCard_WhenRuleIsCompleted_ShouldEndCurrentResolution()
    {
        // Arrange
        IRuleEngine ruleEngine = new RuleEngine();
        IRulePrioritySelector prioritySelector = new RulePrioritySelector();

        Turn turn = new(
            TurnType.Batting,
            ruleEngine,
            prioritySelector);

        // Create KQJ on matrix
        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Queen));

        turn.SetDrawnCard(
            new Card(CardSuit.Diamonds, CardRank.Jack));

        // J placement creates KQJ resolution
        turn.PlaceDrawnCard();

        // Cover King
        int firstCell = turn.CurrentResolution!
        .ExpectedCell!
        .CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Two));

        RuleCoverResult firstResult =
            turn.CoverDrawnCard(firstCell);

        firstResult.Should()
            .Be(RuleCoverResult.Success);

        // Cover Queen
        int secondCell =
    turn.CurrentResolution!
        .ExpectedCell!
        .CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Three));

        RuleCoverResult secondResult =
            turn.CoverDrawnCard(secondCell);

        secondResult.Should()
            .Be(RuleCoverResult.Success);

        // Cover Jack
        int thirdCell =
    turn.CurrentResolution!
        .ExpectedCell!
        .CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Four));

        // Act
        RuleCoverResult result =
            turn.CoverDrawnCard(thirdCell);

        // Assert
        result.Should()
            .Be(RuleCoverResult.Completed);

        turn.CurrentResolution
            .Should()
            .BeNull();
    }

    /// <summary>
    /// Tests that covering the last rule cell begins the next pending rule.
    /// </summary>
    [Fact]
    public void CoverDrawnCard_WhenCurrentRuleCompletes_ShouldBeginNextPendingRule()
    {
        // Arrange
        IRuleEngine ruleEngine = new RuleEngine();
        IRulePrioritySelector prioritySelector = new RulePrioritySelector();

        Turn turn = new(
            TurnType.Batting,
            ruleEngine,
            prioritySelector);

        // Create KQJ + Trio + ElevenPair
        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Clubs, CardRank.Queen));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.Jack));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Five));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Clubs, CardRank.Five));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Diamonds, CardRank.Five));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.Seven));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Clubs, CardRank.Four));

        turn.SetDrawnCard(new Card(CardSuit.Diamonds, CardRank.Two));
        
        // Act
        turn.PlaceDrawnCard();

        turn.PendingRules.Count.Should().Be(3);

        turn.CurrentResolution.Should().NotBeNull();

        turn.CurrentResolution!.Rule.RuleType.Should().Be(RuleType.Kqj);

        // Cover King
        int firstCell = turn.CurrentResolution!.ExpectedCell!.CellIndex;

        turn.SetDrawnCard(new Card(CardSuit.Clubs, CardRank.Two));

        RuleCoverResult firstResult = turn.CoverDrawnCard(firstCell);

        firstResult.Should().Be(RuleCoverResult.Success);

        // Cover Queen
        int secondCell = turn.CurrentResolution!.ExpectedCell!.CellIndex;

        turn.SetDrawnCard(new Card(CardSuit.Clubs, CardRank.Three));

        RuleCoverResult secondResult = turn.CoverDrawnCard(secondCell);

        secondResult.Should().Be(RuleCoverResult.Success);

        // Cover Jack
        int thirdCell = turn.CurrentResolution!.ExpectedCell!.CellIndex;

        turn.SetDrawnCard(new Card(CardSuit.Clubs, CardRank.Four));

        // Act
        RuleCoverResult result = turn.CoverDrawnCard(thirdCell);

        // Assert
        result.Should()
            .Be(RuleCoverResult.Completed);

        turn.PendingRules.Count.Should().Be(2);

        turn.CurrentResolution.Should().NotBeNull();

        turn.CurrentResolution!
            .Rule
            .RuleType
            .Should()
            .Be(RuleType.Trio);
    }


    /// <summary>
    /// Tests that completing the final pending rule ends the current resolution.
    /// </summary>
    [Fact]
    public void CoverDrawnCard_WhenFinalRuleCompletes_ShouldEndResolution()
    {
        // Arrange
        IRuleEngine ruleEngine = new RuleEngine();
        IRulePrioritySelector prioritySelector = new RulePrioritySelector();

        Turn turn = new(
            TurnType.Batting,
            ruleEngine,
            prioritySelector);

        // Create only KQJ
        turn.Matrix.PlaceCard(
            new Card(CardSuit.Hearts, CardRank.King));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Clubs, CardRank.Queen));

        turn.Matrix.PlaceCard(
            new Card(CardSuit.Spades, CardRank.Jack));

        // Place a non-rule card to trigger rule detection
        turn.SetDrawnCard(
            new Card(CardSuit.Diamonds, CardRank.Two));

        turn.PlaceDrawnCard();

        // Verify initial state
        turn.PendingRules.Count.Should().Be(1);

        turn.CurrentResolution.Should().NotBeNull();

        turn.CurrentResolution!
            .Rule
            .RuleType
            .Should()
            .Be(RuleType.Kqj);

        // Cover King
        int firstCell =
            turn.CurrentResolution.ExpectedCell!.CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Three));

        RuleCoverResult firstResult =
            turn.CoverDrawnCard(firstCell);

        firstResult.Should()
            .Be(RuleCoverResult.Success);

        // Cover Queen
        int secondCell =
            turn.CurrentResolution!.ExpectedCell!.CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Four));

        RuleCoverResult secondResult =
            turn.CoverDrawnCard(secondCell);

        secondResult.Should()
            .Be(RuleCoverResult.Success);

        // Cover Jack
        int thirdCell =
            turn.CurrentResolution!.ExpectedCell!.CellIndex;

        turn.SetDrawnCard(
            new Card(CardSuit.Clubs, CardRank.Five));

        // Act
        RuleCoverResult result =
            turn.CoverDrawnCard(thirdCell);

        // Assert
        result.Should()
            .Be(RuleCoverResult.Completed);

        turn.PendingRules.Count.Should()
            .Be(0);

        turn.CurrentResolution.Should()
            .BeNull();
    }
}
