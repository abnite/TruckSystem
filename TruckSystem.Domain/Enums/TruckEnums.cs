namespace TruckSystem.Domain.Enums;

public enum TruckStatus
{
    InTerminal = 1,
    Processing = 2,
    Completed = 3,
    Cancelled = 4
}

public enum LoadingType
{
    FullLoad = 1,
    HalfLoad = 2
}

public enum ActivityType
{
    GateIn = 1,
    ContainerLoading = 2,
    ExitTerminalGate = 3,
    Transfer = 4,
    Interchange = 5,
    WaitingArea = 6
}

public enum ActivityStatus
{
    InProgress = 1,
    Completed = 2,
    Cancelled = 3,
    OnHold = 4
}

public enum AppointmentStatus
{
    Scheduled = 1,
    CheckedIn = 2,
    Completed = 3,
    Cancelled = 4,
    NoShow = 5
}

public enum TransferType
{
    Internal = 1,
    External = 2
}

public enum ContainerLoadingStatus
{
    Pending = 1,
    Loaded = 2,
    Unloaded = 3
}
