namespace Cat.Scheduling.Abstractions;

/// <summary>
/// What a job does when due times passed while it could not run: at startup, or after a pause such as a suspended VM
/// or a clock that jumps forward. At startup it needs a claim store that survives a restart.
/// </summary>
public enum CatMissedRunBehavior
{
    /// <summary>
    /// Run the job once for the latest missed due time. Not once for every missed time.
    /// </summary>
    RunOnce = 0,

    /// <summary>
    /// Do not run the missed due times. The job waits for the next one. The skipped due times are logged in one warning.
    /// </summary>
    Skip = 1
}
