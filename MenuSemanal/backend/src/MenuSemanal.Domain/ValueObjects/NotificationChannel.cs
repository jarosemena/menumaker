// Domain/ValueObjects/NotificationChannel.cs
[Flags]
public enum NotificationChannel
{
    None  = 0,
    Email = 1,
    Push  = 2,
    All   = Email | Push
}