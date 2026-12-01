using DentalClinicAppointment.Shared.Database;

namespace DentalClinicAppointment.Features.Healthcare.DentalClinicAppointment;

public sealed class DentalClinicAppointmentShowDentalClinicAppointmentService
{
    private readonly DentalClinicAppointmentDatabase _database;

    public DentalClinicAppointmentShowDentalClinicAppointmentService(DentalClinicAppointmentDatabase database)
    {
        _database = database;
    }

    public Result<ShowDentalClinicAppointmentResponse> ShowDentalClinicAppointment(ShowDentalClinicAppointmentRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<DentalClinicAppointmentRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new DentalClinicAppointmentRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowDentalClinicAppointmentResponse>.Success(new ShowDentalClinicAppointmentResponse(records));
    }
}
