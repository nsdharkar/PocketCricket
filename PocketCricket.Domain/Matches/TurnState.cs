using System;
using System.Collections.Generic;
using System.Text;

namespace PocketCricket.Domain.Matches;

/// <summary>
/// Represents the lifecycle state of a turn.
/// </summary>
public enum TurnState
{
    /// <summary>
    /// WaitingForDraw
    /// </summary>
    WaitingForDraw,
    /// <summary>
    /// WaitingForPlacement
    /// </summary>
    WaitingForPlacement,
    /// <summary>
    /// WaitingForCover
    /// </summary>
    WaitingForCover,
    /// <summary>
    /// Completed
    /// </summary>  
    Completed
}
