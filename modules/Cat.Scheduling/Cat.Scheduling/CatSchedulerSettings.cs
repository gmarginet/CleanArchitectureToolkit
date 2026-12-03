namespace Cat.Scheduling;

/// <summary>
/// The settings that are not per job. They are one setting for the service, shared by every call of <c>AddCatScheduling</c>.
/// </summary>
internal sealed class CatSchedulerSettings
{
    /// <summary>
    /// Creates the settings.
    /// </summary>
    /// <param name="systemUserName">The name of the system user every job runs as.</param>
    public CatSchedulerSettings(string systemUserName)
    {
        SystemUserName = systemUserName;
    }

    /// <summary>
    /// The name of the system user every job runs as.
    /// </summary>
    public string SystemUserName { get; internal set; }

    /// <summary>
    /// Whether a call of <c>AddCatScheduling</c> set the name with <c>RunAs</c>.
    /// </summary>
    internal bool SystemUserNameSet { get; set; }
}
