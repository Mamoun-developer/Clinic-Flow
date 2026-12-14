
using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.Appointments;

public static class AppointmentErrors
{
    public static readonly Error NotFound = Error.NotFound(
        code:$"{nameof(Appointment)}.{nameof(NotFound)}",
        description: "The requested appointment was not found.");

    public static readonly Error PatientIdRequired = Error.Validation(
        code:$"{nameof(Appointment)}.{nameof(PatientIdRequired)}",
        description: "Patient ID is required.");

    public static readonly Error DoctorIdRequired = Error.Validation(
        code:$"{nameof(Appointment)}.{nameof(DoctorIdRequired)}",
        description: "Doctor ID is required.");

    public static readonly Error ExaminationRoomIdRequired = Error.Validation(
        code:$"{nameof(Appointment)}.{nameof(ExaminationRoomIdRequired)}",
        description: "Examination room ID is required.");

    public static readonly Error MedicalServiceIdRequired = Error.Validation(
        code:$"{nameof(Appointment)}.{nameof(MedicalServiceIdRequired)}",
        description: "Medical service ID is required.");

    public static readonly Error AppointmentDateInPast = Error.Validation(
        code:$"{nameof(Appointment)}.{nameof(AppointmentDateInPast)}",
        description: "Appointment date cannot be in the past.");

    public static readonly Error InvalidDuration = Error.Validation(
        code:$"{nameof(Appointment)}.{nameof(InvalidDuration)}",
        description: "Appointment duration must be greater than zero.");

    public static readonly Error InvalidPrice = Error.Validation(
        code:$"{nameof(Appointment)}.{nameof(InvalidPrice)}",
        description: "Appointment fee cannot be negative.");

    public static readonly Error CancellationReasonRequired = Error.Validation(
        code:$"{nameof(Appointment)}.{nameof(CancellationReasonRequired)}",
        description: "Cancellation reason is required when cancelling an appointment.");

     public static readonly Error CannotConfirm = Error.Conflict(
        code:$"{nameof(Appointment)}.{nameof(CannotConfirm)}",
        description: "Only scheduled appointments can be confirmed.");

    public static readonly Error CannotComplete = Error.Conflict(
        code:$"{nameof(Appointment)}.{nameof(CannotComplete)}",
        description: "Only scheduled or confirmed appointments can be completed.");

    public static readonly Error CannotCancel = Error.Conflict(
        code:$"{nameof(Appointment)}.{nameof(CannotCancel)}",
        description: "Completed, cancelled, or no-show appointments cannot be cancelled.");

    public static readonly Error CannotMarkAsNoShow = Error.Conflict(
        code:$"{nameof(Appointment)}.{nameof(CannotMarkAsNoShow)}",
        description: "Only scheduled or confirmed appointments can be marked as no-show.");

    public static readonly Error CannotReschedule = Error.Conflict(
        code:$"{nameof(Appointment)}.{nameof(CannotReschedule)}",
        description: "Only scheduled or confirmed appointments can be rescheduled.");

    public static readonly Error OutsideDoctorWorkingHours = Error.Conflict(
        code:$"{nameof(Appointment)}.{nameof(OutsideDoctorWorkingHours)}",
        description: "The requested appointment time falls outside the doctor's working hours.");

        public static readonly Error DoctorNotAvailable = Error.Conflict(
        code:$"{nameof(Appointment)}.{nameof(DoctorNotAvailable)}",
        description: "The doctor is not active or already has another appointment during this time slot.");

    public static readonly Error RoomNotAvailable = Error.Conflict(
        code:$"{nameof(Appointment)}.{nameof(RoomNotAvailable)}",
        description: "The examination room is unavailable or already booked during this time slot.");

    public static readonly Error AtLeastOneServiceRequired = Error.Validation(
        code: $"{nameof(Appointment)}.{nameof(AtLeastOneServiceRequired)}",
        description: "An appointment must include at least one medical service.");

    public static readonly Error DuplicateService = Error.Conflict(
        code: $"{nameof(Appointment)}.{nameof(DuplicateService)}",
        description: "This medical service is already added to the appointment.");

    public static readonly Error ServiceNotFound = Error.NotFound(
        code: $"{nameof(Appointment)}.{nameof(ServiceNotFound)}",
        description: "The specified medical service was not found in this appointment.");

    public static readonly Error CannotRemoveLastService = Error.Conflict(
        code: $"{nameof(Appointment)}.{nameof(CannotRemoveLastService)}",
        description: "Cannot remove the only remaining service from the appointment.");

    public static readonly Error CannotModifyServices = Error.Conflict(
        code: $"{nameof(Appointment)}.{nameof(CannotModifyServices)}",
        description: "Services can only be modified for scheduled or confirmed appointments.");

}
