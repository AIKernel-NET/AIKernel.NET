namespace AIKernel.Abstractions.Security;

/// <summary>Check, reserve and settle token usage across process restarts.</summary>
public interface ITokenReservationBudget
{
    /// <summary>Checks whether the requested token count fits the available budget without creating a reservation.</summary>
    bool CanReserve(int tokens = 1);
    /// <summary>Records a charge before dispatch and returns the reservation identifier needed for settlement.</summary>
    string Reserve(int tokens);
    /// <summary>Reconciles the reservation against reported input and output token counts; missing usage leaves the reservation charged.</summary>
    void Settle(string id, int? inputTokens, int? outputTokens);
}
