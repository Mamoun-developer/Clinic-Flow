using System;
using System.Runtime.CompilerServices;
using ClinicFlow.Domain.Common.Primitives;
using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.ExaminationRooms;

public sealed class ExaminationRoom : AuditableEntity
{
    public string RoomNumber { get; private set; } = string.Empty;
    public int Floor { get; private set; }
    public bool IsAvailable { get; private set; }

    private ExaminationRoom() { }

    private ExaminationRoom(Guid id, string roomNumber, int floor)
        : base(id)
    {
        RoomNumber = roomNumber;
        Floor = floor;
        IsAvailable = true;
    }

    public static Result<ExaminationRoom> Create(
        string roomNumber,
        int floor
    )
    {
        var errors = Validate(roomNumber, floor);
        if (errors.Count > 0)
            return errors;

        return new ExaminationRoom(
            Guid.NewGuid(),
            roomNumber.Trim(),
            floor
        );

    }


    public Result Update(
       string roomNumber,
       int floor
   )
    {
        var errors = Validate(roomNumber, floor);
        if (errors.Count > 0)
            return errors;

        RoomNumber = roomNumber.Trim();
        Floor = floor;

        return Result.Success();
    }

    public Result MarkAsAvailable()
    {
        if (IsAvailable)
            return ExaminationRoomErrors.AlreadyAvailable;

        IsAvailable = true;
        return Result.Success();
    }

    public Result MarkAsUnavailable()
    {
        if (!IsAvailable)
            return ExaminationRoomErrors.AlreadyUnavailable;

        IsAvailable = false;
        return Result.Success();
    }

    private static List<Error> Validate(
        string roomNumber,
        int floor)
    {
        List<Error> errors = [];

        if (string.IsNullOrWhiteSpace(roomNumber))
            errors.Add(ExaminationRoomErrors.RoomNumberRequired);

        if (floor < 0)
            errors.Add(ExaminationRoomErrors.InvalidFloor);

        return errors;
    }


}
