using System.ComponentModel.DataAnnotations;
namespace zad5.Models;
[CustomValidation(typeof(ValidateDate), "ValidateStartDate")]
public class Reservation
{
    public int Id { get; set; }
    public int RoomId{ get; set; }
    [Required(ErrorMessage = "OrganizerName is required")]
    public string OrganizerName{ get; set; }
    [Required(ErrorMessage = "Topic is required")]
    public string Topic{ get; set; }
    public string Date{ get; set; }
    [Required]
    public string StartTime{ get; set; }
    [Required]
    public string EndTime{ get; set; }
    public string Status{ get; set; }

    public class ValidateDate
    {
        public static ValidationResult ValidateStartDate(Reservation reservation)
        {
            if (!DateTime.TryParse(reservation.StartTime, out DateTime startTime))
                return new ValidationResult("Wrong format");
            
            if (!DateTime.TryParse(reservation.EndTime, out DateTime endTime))
                return new ValidationResult("Wrong format");

            if (endTime <= startTime) return new ValidationResult("endtime must be later then startTime");
            return ValidationResult.Success;
        }
    }
    
}