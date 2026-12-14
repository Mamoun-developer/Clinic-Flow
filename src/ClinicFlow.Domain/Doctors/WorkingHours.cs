using ClinicFlow.Domain.Common.Primitives;
using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.Doctors;

public sealed class WorkingHours : ValueObject
{
    public TimeOnly StartTime {get; private set;}
    public TimeOnly EndTime {get; private set;}

    private WorkingHours(){ }

    private WorkingHours(TimeOnly startTime, TimeOnly endTime)
    {
        StartTime = startTime;
        EndTime = endTime;
    }

    public static Result<WorkingHours> Create(TimeOnly startTime, TimeOnly endTime)
    {
        if (endTime <= startTime)
            return DoctorErrors.InvalidWorkingHours;
        
        return new WorkingHours(startTime, endTime);
    }

    public bool IsWithinWorkingHours(TimeOnly appointmentStart, TimeOnly appointmentEnd) =>
        appointmentStart >= StartTime && appointmentEnd <= EndTime;

    
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return StartTime;
        yield return EndTime;
    }
}
