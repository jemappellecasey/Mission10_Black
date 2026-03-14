namespace BowlingAPI.Models;

public record BowlerResponse(
    string BowlerName,
    string TeamName,
    string Address,
    string City,
    string State,
    string Zip,
    string PhoneNumber
);
