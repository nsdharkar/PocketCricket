using PocketCricket.Domain.Rules;
using System;
using System.Collections.Generic;
using System.Text;

namespace PocketCricket.Domain.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IRulePrioritySelector
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="rules"></param>
    /// <returns></returns>
    public IReadOnlyList<RuleCandidate> Order(IReadOnlyList<RuleCandidate> rules);
}
