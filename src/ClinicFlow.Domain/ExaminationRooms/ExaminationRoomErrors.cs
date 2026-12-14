using System;
using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.ExaminationRooms;

public static class ExaminationRoomErrors
{

    public static readonly Error RoomNumberRequired = Error.Validation(
        code: $"{nameof(ExaminationRoom)}.{nameof(RoomNumberRequired)}",
        description: "Room number is required.");

    public static readonly Error InvalidFloor = Error.Validation(
       code: $"{nameof(ExaminationRoom)}.{nameof(InvalidFloor)}",
       description: "Floor number cannot be negative.");

    //AlreadyAvailable
    public static readonly Error AlreadyAvailable = Error.Conflict(
       code: $"{nameof(ExaminationRoom)}.{nameof(AlreadyAvailable)}",
       description: "Room is already avaliable");

    public static readonly Error AlreadyUnavailable = Error.Conflict(
       code: $"{nameof(ExaminationRoom)}.{nameof(AlreadyUnavailable)}",
       description: "Room is already unavaliable");

    public static readonly Error NotFound = Error.NotFound(
    code: $"{nameof(ExaminationRoom)}.{nameof(NotFound)}",
    description: "The requested examination room was not found.");


}
