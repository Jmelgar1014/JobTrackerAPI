using System;

namespace JobTrackerApi.Dtos;

public class GetJobDto
{
  public int Id { get; set; }
  public required string JobTitle { get; set; }

  public required string Company { get; set; }

  public required string Salary { get; set; }

  public required string UserId { get; set; }

  public required string Status { get; set; }

  public string JobDescription {get; set;} = string.Empty;

  public required string Location {get; set;}

  public required DateTime AppliedAt { get; set; }

  public string JobLink {get; set;} = string.Empty;
}
