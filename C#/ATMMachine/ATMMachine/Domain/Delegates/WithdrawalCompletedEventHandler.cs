
using ATMMachine.Domain.Events;

namespace ATMMachine.Domain.Delegates;

public delegate void WithdrawalCompletedEventHandler(
    object? sender,
    WithdrawalEventArgs e);
