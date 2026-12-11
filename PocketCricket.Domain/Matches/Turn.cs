using PocketCricket.Domain.Cards;
using PocketCricket.Domain.Matrices;
using PocketCricket.Domain.Rules;
using System;
using System.Collections.Generic;
using System.Text;
using PocketCricket.Domain.Interfaces;

namespace PocketCricket.Domain.Matches;

/// <summary>
/// Represents a segment of an innings in a Pocket Cricket match.
/// </summary>
public sealed class Turn
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    /// <param name="ruleEngine"></param>
    /// <param name="rulePrioritySelector"></param>
    public Turn(TurnType type, IRuleEngine ruleEngine, IRulePrioritySelector rulePrioritySelector)
    {
        ArgumentNullException.ThrowIfNull(ruleEngine);
        ArgumentNullException.ThrowIfNull(rulePrioritySelector);
        
        Type = type;
        State = TurnState.WaitingForDraw;
        Matrix = new Matrix();
        _ruleEngine = ruleEngine;
        _rulePrioritySelector = rulePrioritySelector;
        PendingRules = new PendingRuleCollection();
        _ruleResolver = new RuleResolver(PendingRules);
    }

    /// <summary>
    /// 
    /// </summary>
    public TurnType Type { get; }

    /// <summary>
    /// Gets the lifecycle state of the turn.
    /// </summary>
    public TurnState State { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    public Matrix Matrix { get; }

    /// <summary>
    /// Gets the card that was drawn for this turn.
    /// </summary>
    public Card? CurrentCard { get; private set; }

    /// <summary>
    /// Gets the pending rules for the current turn.
    /// </summary>
    public PendingRuleCollection PendingRules { get; }

    /// <summary>
    /// Gets the rule currently being resolved.
    /// </summary>
    public RuleResolution? CurrentResolution =>
        _ruleResolver.CurrentResolution;

    private readonly IRuleEngine _ruleEngine;

    private readonly IRulePrioritySelector _rulePrioritySelector;

    private readonly RuleResolver _ruleResolver;

    /// <summary>
    /// Sets the card that was drawn for this turn.
    /// </summary>
    /// <param name="card"></param>
    public void SetDrawnCard(Card card)
    {
        ArgumentNullException.ThrowIfNull(card);

        if (State != TurnState.WaitingForDraw && State != TurnState.WaitingForCover)
        {
            throw new InvalidOperationException(
                "The turn is not waiting for a card to be drawn.");
        }

        CurrentCard = card;

        if (State == TurnState.WaitingForDraw)
        {
            State = TurnState.WaitingForPlacement;
        }
    }

    /// <summary>
    /// Places the currently drawn card into the matrix.
    /// </summary>
    public void PlaceDrawnCard()
    {
        if (State != TurnState.WaitingForPlacement)
        {
            throw new InvalidOperationException(
                "The turn is not waiting for a card to be placed.");
        }

        if (CurrentCard is null)
        {
            throw new InvalidOperationException(
                "No drawn card is available to place.");
        }

        Matrix.PlaceCard(CurrentCard);

        IReadOnlyList<RuleCandidate> rules = _ruleEngine.FindRules(Matrix);

        IReadOnlyList<RuleCandidate> orderedRules = _rulePrioritySelector.Order(rules);

        PendingRules.Clear();

        foreach (RuleCandidate rule in orderedRules)
        {
            PendingRules.Add(rule);
        }

        if (PendingRules.Count > 0)
        {
            _ruleResolver.BeginNextResolution();
        }

        State = PendingRules.Count > 0
            ? TurnState.WaitingForCover
            : TurnState.WaitingForDraw;

        CurrentCard = null;
    }

    /// <summary>
    /// Covers a matrix cell using the currently drawn card.
    /// </summary>
    /// <param name="cellIndex">The matrix cell to cover.</param>
    /// <returns>The result of the cover attempt.</returns>
    public RuleCoverResult CoverDrawnCard(int cellIndex)
    {
        if (State != TurnState.WaitingForCover)
        {
            throw new InvalidOperationException(
                "The turn is not waiting for a card to be covered.");
        }

        if (CurrentCard is null)
        {
            throw new InvalidOperationException(
                "No drawn card is available to cover.");
        }

        MatrixCell cell = Matrix.Cells[cellIndex];

        RuleCell ruleCell = new(
            cellIndex,
            cell.Card!);

        RuleCoverResult result =
            _ruleResolver.Cover(ruleCell);

        if (result == RuleCoverResult.Miss)
        {
            return result;
        }

        Matrix.CoverCard(cellIndex, CurrentCard);

        if (result == RuleCoverResult.Completed)
        {
            _ruleResolver.EndCurrentResolution();

            if (PendingRules.Count > 0)
            {
                _ruleResolver.BeginNextResolution();

                State = TurnState.WaitingForCover;
            }
            else
            {
                State = TurnState.WaitingForDraw;
            }
        }
        else
        {
            State = TurnState.WaitingForCover;
        }

        CurrentCard = null;

        return result;
    }
}
