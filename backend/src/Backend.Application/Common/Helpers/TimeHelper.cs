namespace Backend.Application.Common.Helpers;

public static class TimeHelper
{
    public static DateTime Now(TimeProvider clock) => clock.GetUtcNow().UtcDateTime;
}